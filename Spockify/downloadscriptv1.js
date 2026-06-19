const query = process.argv[2];
import { execFile } from "node:child_process";

import path from 'node:path';

const ytDlpPath = path.join(
    path.dirname(process.execPath),
    'yt-dlp.exe');


const url = query;

//console.time("yt-dlp-request");

execFile(
  ytDlpPath,
  ["-f", "bestaudio", "-g", url],
  (err, stdout, stderr) => {
    //console.timeEnd("yt-dlp-request");

    if (err) {
      console.error(stderr);
      return;
    }

    const directLink = stdout.trim();

    const result = {
      [url]: directLink
    };

    console.log(directLink);
  }
);