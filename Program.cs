using Twitch.Shared.Configurations;
using Twitch.Shared.Services;
using TwitchClipOrganizer.Configurations;
using TwitchClipOrganizer.Services;

namespace TwitchClipOrganizer
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.Configure<DirectoryConfig>(builder.Configuration.GetSection("DirectoryConfig"));
            builder.Services.Configure<InternalApiConfig>(builder.Configuration.GetSection("InternalApiConfig"));

            builder.Services.AddHttpClient();

            builder.Services.AddScoped<ClipOrganizerService>();
            builder.Services.AddScoped<TwitchDtoRetriever>();
            builder.Services.AddScoped<TwitchVodCreatedAtRetriever>();

            builder.Services.AddControllers();

            var app = builder.Build();

            app.UseHttpsRedirection();
            app.MapControllers();

            await app.RunAsync();
        }
    }
}
