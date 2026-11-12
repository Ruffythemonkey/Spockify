import json
import os
import sys
import time
import traceback
import urllib.error
import urllib.request
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import urlparse, parse_qs

# ---------------------------------------------------------------
# Konfiguration
# ---------------------------------------------------------------
HOST = "127.0.0.1"   # nur lokal erreichbar, nie 0.0.0.0
PORT = 29128

# "auto" = Node nutzen, wenn node.exe existiert
# "node" = Node erzwingen
# "none" = Node nie nutzen
DEFAULT_JS = "auto"

# Validierung der Stream-URL (Range-Request bis 2xx)
DEFAULT_VALIDATE = True
DEFAULT_WAIT = 20.0        # max. Sekunden, die auf eine funktionierende URL gewartet wird
VALIDATE_TIMEOUT = 8.0     # Timeout pro einzelnem Pruef-Request
RETRY_DELAYS = [1, 2, 3, 4, 5]  # Wartezeiten zwischen Versuchen (letzter Wert wiederholt sich)

# Optionaler Schutz: Wenn die Umgebungsvariable YTDLP_TOKEN gesetzt ist,
# muss jeder Request den Header "X-Token" mit diesem Wert mitschicken.
API_TOKEN = os.environ.get("YTDLP_TOKEN", "")

BASE = os.path.dirname(os.path.abspath(__file__))
NODE = os.path.join(BASE, "node.exe")  # node.exe liegt neben python.exe

# yt-dlp-Zipapp zusaetzlich zum Suchpfad hinzufuegen (falls nicht in ._pth)
YTDLP_ZIPAPP = os.path.join(BASE, "yt-dlp", "yt-dlp")
if os.path.exists(YTDLP_ZIPAPP) and YTDLP_ZIPAPP not in sys.path:
    sys.path.insert(0, YTDLP_ZIPAPP)

from yt_dlp import YoutubeDL  # noqa: E402

# Fehler in Datei loggen, damit man sie auch mit pythonw.exe sieht
LOGFILE = os.path.join(BASE, "server.log")


def log(msg):
    try:
        with open(LOGFILE, "a", encoding="utf-8") as f:
            f.write(msg + "\n")
    except Exception:
        pass


# ---------------------------------------------------------------
# yt-dlp Optionen
# ---------------------------------------------------------------
def build_opts(fmt, cookies_browser, cookies_file, user_agent, js=DEFAULT_JS):
    opts = {
        "quiet": True,
        "no_warnings": True,
        "skip_download": True,
        "noplaylist": True,
        "format": fmt,
    }

    # JS-Runtime: "node" erzwingt, "auto" nur wenn die Datei existiert, "none" nie
    use_node = js == "node" or (js == "auto" and os.path.exists(NODE))
    if use_node:
        opts["js_runtimes"] = {"node": {"path": NODE}}

    if user_agent:
        opts["http_headers"] = {"User-Agent": user_agent}

    if cookies_file:
        opts["cookiefile"] = cookies_file
    elif cookies_browser:
        # Format wie bei der CLI: BROWSER[+KEYRING][:PROFIL][::CONTAINER]
        # Beispiel: "firefox" oder "firefox:lwktpwxq.Trash"
        container = None
        if "::" in cookies_browser:
            cookies_browser, container = cookies_browser.split("::", 1)

        profile = None
        if ":" in cookies_browser:
            cookies_browser, profile = cookies_browser.split(":", 1)

        keyring = None
        if "+" in cookies_browser:
            cookies_browser, keyring = cookies_browser.split("+", 1)

        opts["cookiesfrombrowser"] = (
            cookies_browser.lower(),
            profile,
            keyring.upper() if keyring else None,
            container,
        )

    return opts


# ---------------------------------------------------------------
# Stream-URL-Validierung
# ---------------------------------------------------------------
class _NoRedirect(urllib.request.HTTPRedirectHandler):
    """Redirects nicht automatisch folgen, damit wir den Status sehen."""
    def redirect_request(self, *args, **kwargs):
        return None


def check_url(url, headers):
    """Prueft per Range-Request (1 Byte), ob die URL mit 2xx antwortet.

    Gibt (ok, status, fehlertext) zurueck.
    """
    req_headers = dict(headers or {})
    req_headers["Range"] = "bytes=0-0"
    req = urllib.request.Request(url, headers=req_headers, method="GET")
    opener = urllib.request.build_opener(_NoRedirect)
    try:
        with opener.open(req, timeout=VALIDATE_TIMEOUT) as resp:
            status = resp.status
            resp.read(1)  # nur ein Byte lesen, dann Verbindung schliessen
            return 200 <= status < 300, status, None
    except urllib.error.HTTPError as e:
        # 3xx (Redirect) zaehlt als erreichbar, 4xx/5xx als Fehler
        if 300 <= e.code < 400:
            return True, e.code, None
        return False, e.code, str(e)
    except Exception as e:
        return False, None, str(e)


def wait_until_ok(url, headers, max_wait):
    """Wiederholt check_url mit Backoff, bis 2xx oder max_wait ueberschritten.

    Gibt (ok, letzter_status, letzter_fehler, versuche) zurueck.
    """
    deadline = time.monotonic() + max_wait
    attempt = 0
    status, err = None, None
    while True:
        attempt += 1
        ok, status, err = check_url(url, headers)
        if ok:
            return True, status, None, attempt

        delay = RETRY_DELAYS[min(attempt - 1, len(RETRY_DELAYS) - 1)]
        if time.monotonic() + delay >= deadline:
            return False, status, err, attempt
        time.sleep(delay)


# ---------------------------------------------------------------
# Extraktion
# ---------------------------------------------------------------
def pick_stream(info):
    """Waehlt Stream-URL und passende Header aus dem info-dict."""
    stream_url = info.get("url")
    headers = info.get("http_headers")
    if not stream_url:
        # Bei kombinierten Formaten steckt sie in requested_formats
        rf = info.get("requested_formats") or []
        if rf:
            stream_url = rf[0].get("url")
            headers = rf[0].get("http_headers") or headers
    return stream_url, headers


def extract(video_id, fmt, cookies_browser, cookies_file, user_agent, js,
            validate=DEFAULT_VALIDATE, wait=DEFAULT_WAIT):
    url = f"https://music.youtube.com/watch?v={video_id}"
    opts = build_opts(fmt, cookies_browser, cookies_file, user_agent, js)

    with YoutubeDL(opts) as ydl:
        info = ydl.extract_info(url, download=False)

    stream_url, headers = pick_stream(info)

    result = {
        "id": info.get("id"),
        "title": info.get("title"),
        "duration": info.get("duration"),
        "ext": info.get("ext"),
        "url": stream_url,
        "http_headers": headers,
    }

    if stream_url and validate:
        ok, status, err, attempts = wait_until_ok(stream_url, headers, wait)
        result["validated"] = ok
        result["validate_status"] = status
        result["validate_attempts"] = attempts
        if not ok:
            # Keine nicht funktionierende URL ausliefern
            result["url"] = None
            result["validate_error"] = err

    return result


# ---------------------------------------------------------------
# HTTP-Handler
# ---------------------------------------------------------------
def _parse_bool(value, default):
    if value is None:
        return default
    return value.strip().lower() not in ("0", "false", "no", "off")


class Handler(BaseHTTPRequestHandler):
    def _send(self, status, payload):
        body = json.dumps(payload, ensure_ascii=False).encode("utf-8")
        self.send_response(status)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        # Token pruefen (nur wenn einer konfiguriert ist)
        if API_TOKEN and self.headers.get("X-Token") != API_TOKEN:
            self._send(401, {"error": "unauthorized"})
            return

        parsed = urlparse(self.path)

        if parsed.path == "/health":
            self._send(200, {
                "status": "ok",
                "node": os.path.exists(NODE),
                "default_js": DEFAULT_JS,
                "default_validate": DEFAULT_VALIDATE,
                "default_wait": DEFAULT_WAIT,
            })
            return

        q = parse_qs(parsed.query)

        def p(name):
            v = q.get(name, [None])[0]
            return v if v else None

        video_id = p("id")
        if not video_id:
            self._send(400, {"error": "Parameter 'id' fehlt"})
            return

        fmt = p("format") or "bestaudio/best"
        cookies_browser = p("cookies")        # z.B. ?cookies=firefox
        cookies_file = p("cookiefile")        # z.B. ?cookiefile=C:\pfad\cookies.txt
        user_agent = p("ua")                  # z.B. ?ua=Mozilla/5.0...
        js = (p("js") or DEFAULT_JS).lower()  # auto | node | none
        validate = _parse_bool(p("validate"), DEFAULT_VALIDATE)  # ?validate=0 schaltet ab

        try:
            wait = float(p("wait")) if p("wait") else DEFAULT_WAIT  # ?wait=30
        except ValueError:
            self._send(400, {"error": "Parameter 'wait' muss eine Zahl sein"})
            return
        wait = max(0.0, min(wait, 120.0))  # sinnvoll begrenzen

        if js not in ("auto", "node", "none"):
            self._send(400, {"error": "Parameter 'js' muss auto, node oder none sein"})
            return

        try:
            result = extract(video_id, fmt, cookies_browser, cookies_file,
                             user_agent, js, validate, wait)

            if not result.get("url"):
                if validate and result.get("validated") is False:
                    # URL wurde gefunden, wurde aber innerhalb der Wartezeit nie 2xx
                    self._send(504, {
                        "error": "Stream-URL antwortet nicht mit 2xx",
                        "id": video_id,
                        "status": result.get("validate_status"),
                        "attempts": result.get("validate_attempts"),
                        "detail": result.get("validate_error"),
                    })
                else:
                    self._send(502, {"error": "Keine Stream-URL gefunden", "id": video_id})
                return

            self._send(200, result)
        except Exception as e:
            log(f"[{video_id}] {e}\n{traceback.format_exc()}")
            self._send(500, {"error": str(e), "id": video_id})

    def log_message(self, fmt, *args):
        # Konsolenspam unterdruecken, bei Bedarf einkommentieren:
        # log(fmt % args)
        pass


# ---------------------------------------------------------------
# Start
# ---------------------------------------------------------------
if __name__ == "__main__":
    server = ThreadingHTTPServer((HOST, PORT), Handler)
    print(f"yt-dlp Server laeuft auf http://{HOST}:{PORT}")
    print(f"Node gefunden: {os.path.exists(NODE)} ({NODE})")
    print(f"JS-Modus (Default): {DEFAULT_JS}")
    print(f"Validierung (Default): {'an' if DEFAULT_VALIDATE else 'aus'}, Wartezeit {DEFAULT_WAIT}s")
    print(f"Token-Schutz: {'an' if API_TOKEN else 'aus'}")
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        server.server_close()