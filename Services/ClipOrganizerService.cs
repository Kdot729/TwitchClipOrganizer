using Microsoft.Extensions.Options;
using Twitch.Shared.Configurations;
using Twitch.Shared.Dtos;
using Twitch.Shared.Services;
using TwitchClipOrganizer.Configurations;

namespace TwitchClipOrganizer.Services
{
    public class ClipOrganizerService(IOptions<DirectoryConfig> directoryConfig,
    IOptions<InternalApiConfig> internalApiConfig, TwitchDtoRetriever twitchDtoRetriever, TwitchVodCreatedAtRetriever twitchVodCreatedAtRetriever)
    {
        private readonly DirectoryConfig _directoryConfig = directoryConfig.Value;
        private readonly InternalApiConfig _internalApiConfig = internalApiConfig.Value;
        private readonly TwitchDtoRetriever _twitchDtoRetriever = twitchDtoRetriever;
        private readonly TwitchVodCreatedAtRetriever _twitchVodCreatedAtRetriever = twitchVodCreatedAtRetriever;

        public async Task<string> OrganizeAllAsync()
        {
            string videoDirectory = _directoryConfig.VideoDirectory;

            if (!Directory.Exists(videoDirectory))
                throw new DirectoryNotFoundException($"Video directory not found: {videoDirectory}");

            string[] videos = Directory.GetFiles(videoDirectory, "*.mp4");

            if (videos.Length == 0)
                return "No clips to organize.";

            foreach (string video in videos)
            {
                string filename = Path.GetFileName(video)!;
                string clipId = Path.GetFileNameWithoutExtension(filename)!;

                string clipUrl = $"{_internalApiConfig.ClipServiceBaseUrl}/api/twitch/vod-segment/clip-id/{clipId}";
                VodSegmentDto vodSegmentDto = await _twitchDtoRetriever.GetDtoAsync<VodSegmentDto>(clipUrl);

                string targetDirectory = vodSegmentDto?.VideoId != null
                    ? await GetDatedDirectoryAsync(vodSegmentDto.VideoId.Value)
                    : _directoryConfig.VideosWithNoVodDirectory;

                Directory.CreateDirectory(targetDirectory);

                string destinationPath = Path.Combine(targetDirectory, filename);

                if (File.Exists(destinationPath))
                    File.Delete(video);
                else
                    File.Move(video, destinationPath);
            }

            return "Clips organized successfully.";
        }

        private async Task<string> GetDatedDirectoryAsync(long videoId)
        {
            VodCreatedAtDto created = await _twitchVodCreatedAtRetriever.GetVodCreatedAtAsync(videoId);

            if (created?.CreatedAt == null)
                throw new InvalidOperationException($"Creation date not found for VOD {videoId}");

            DateTime utc = created.CreatedAt.Value.ToUniversalTime();
            string groupDirectory = utc.ToString("yyyy/MM/dd");

            return Path.Combine(_directoryConfig.OrganizedVideoBaseDirectory, groupDirectory);
        }
    }
}
