namespace TwitchClipOrganizer.Configurations
{
    public class DirectoryConfig
    {
        public string VideoDirectory { get; set; } = string.Empty;
        public string MergeVideoBaseDirectory { get; set; } = string.Empty;
        public string OrganizedVideoBaseDirectory { get; set; } = string.Empty;
        public string NormalizedVideoBaseDirectory { get; set; } = string.Empty;
        public string VideosWithNoVodDirectory { get; set; } = string.Empty;


        public DirectoryConfig() { }
    }
}
