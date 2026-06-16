const query = process.argv[2];

async function main() {
    const res = await fetch(
        "https://music.youtube.com/youtubei/v1/search?prettyPrint=false",
        {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "User-Agent": "Mozilla/5.0"
            },
            body: JSON.stringify({
                query,
                params: "EgWKAQIIAWoKEAkQBRAKEAMQBA%3D%3D",
                context: {
                    client: {
                        clientName: "WEB_REMIX",
                        clientVersion: "1.20250521.01.00"
                    }
                }
            })
        }
    );

    const json = await res.json();

    const sections =
        json.contents
            ?.tabbedSearchResultsRenderer
            ?.tabs?.[0]
            ?.tabRenderer
            ?.content
            ?.sectionListRenderer
            ?.contents || [];

    const songs = [];

    for (const section of sections) {
        const items =
            section.musicShelfRenderer?.contents || [];

        for (const item of items) {
            const renderer =
                item.musicResponsiveListItemRenderer;

            if (!renderer) continue;

            const videoId =
                renderer.playlistItemData?.videoId ||
                renderer.navigationEndpoint
                    ?.watchEndpoint
                    ?.videoId;

            const title =
                renderer.flexColumns?.[0]
                    ?.musicResponsiveListItemFlexColumnRenderer
                    ?.text?.runs?.[0]?.text;

            const addition =
                renderer.flexColumns?.[1]
                    ?.musicResponsiveListItemFlexColumnRenderer
                    ?.text?.runs
                    ?.map(x => x.text)
                    .filter(x => x !== " • ")
                    .slice(0, -1)
                    .join("");

            const playtime =
                renderer.flexColumns?.[1]
                    ?.musicResponsiveListItemFlexColumnRenderer
                    ?.text?.runs
                    ?.map(x => x.text)
                    .filter(x => x !== " • ")
                    .at(-1);  

            const thumbnail =
                renderer.thumbnail
                    ?.musicThumbnailRenderer
                    ?.thumbnail
                    ?.thumbnails?.pop()?.url;

            songs.push({
                playtime,
                addition,
                title,
                videoId,
                url: videoId
                    ? `https://music.youtube.com/watch?v=${videoId}`
                    : null,
                thumbnail
            });
        }
    }

    console.log(JSON.stringify(songs, null, 2));
}

main();