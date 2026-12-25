using ZiGi.CMS.Models;
using ZiGi.CMS.Services;

namespace ZiGi.CMS.CleanerWorker;

public class CleanerWorker(IConfiguration config,
    IServiceScopeFactory scopeFactory,
    ILogger<CleanerWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Start CleanerWorker job...");
            IList<Media> erasables = [];
            using (var scope = scopeFactory.CreateScope())
            {
                var mediaService = scope.ServiceProvider.GetService<IMediaDeletionService>()!;
                erasables = await mediaService.GetErasableMedia();
            }
            int cleanedItems = 0;
            foreach (Media media in erasables)
            {
                try
                {
                    using (var scope = scopeFactory.CreateScope())
                    {
                        var deletionService = scope.ServiceProvider.GetService<IMediaDeletionService>()!;
                        await deletionService.EraseMedia(media.Id);
                        logger.LogInformation("Cleaned item with id {mediaId}", media.Id);
                        cleanedItems++;
                    }
                }
                catch (Exception e)
                {
                    logger.LogError(e, "A critical error has occured during cleanup.");
                }
            }
            if (cleanedItems == erasables.Count)
            {
                logger.LogInformation("CleanerWorker job successfully ran, cleaned {cleanedItems} items", cleanedItems);
            }
            else
            {
                logger.LogWarning("CleanerWorker job ran with some errors, cleaned {cleanedItems} items", cleanedItems);
            }
            await Task.Delay(config.GetValue<int>("CleanerWorker:Interval"), stoppingToken);
        }
    }
}