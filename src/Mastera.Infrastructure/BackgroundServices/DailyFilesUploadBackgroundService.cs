using Mastera.Application.Common.Mediator;
using Mastera.Application.CQRS.Command;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Mastera.Infrastructure.BackgroundServices
{
    internal class DailyFilesUploadBackgroundService : BackgroundService
    {
        private readonly ILogger<DailyFilesUploadBackgroundService> _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public DailyFilesUploadBackgroundService(
            ILogger<DailyFilesUploadBackgroundService> logger,
            IServiceScopeFactory serviceScopeFactory)
        {
            _logger = logger;
            _serviceScopeFactory = serviceScopeFactory;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("DailyFilesUploadBackgroundServiceBegins");

            while(!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var nextRun = now.Date.AddHours(16); 

                if (now > nextRun)
                {
                    nextRun = nextRun.AddDays(1);
                }

               var delay = nextRun - now;

               var scope = _serviceScopeFactory.CreateScope();

               var _mediator = scope
                    .ServiceProvider
                    .GetRequiredService<IMediator>();

               var result = await _mediator.SendCommandAsync<UploadAllFilesCommands, bool>
                   (new UploadAllFilesCommands(), stoppingToken);

                await Task.Delay(delay, stoppingToken);
            }
        }
    }
}
