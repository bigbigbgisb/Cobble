using Cobble.Abstractions;
using Cobble.Messages;
using Cobble.Models;
using Cobble.Shared.Models;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Threading;

namespace Cobble.Services
{
    public class RollingTimer : ICobbleTimer
    {
        public TimeSpan Interval { get; set; } = TimeSpan.FromSeconds(1);
        private readonly DispatcherTimer _dispatcherTimer = new();
        private readonly ILogger<RollingTimer> _logger;

        public async void Sleep(TimeSpan time)
        {
            _dispatcherTimer.Stop();
            await Task.Delay(time);
            _dispatcherTimer.Start();
        }

        public void Start()
        {
            _dispatcherTimer.Start();
        }

        public void Stop()
        {
            _dispatcherTimer.Stop();
        }
        public RollingTimer(ApiService apiService,ApplicationData applicationData, ILogger<RollingTimer> logger)
        {
            _logger = logger;
            _dispatcherTimer.Interval = Interval;
            _dispatcherTimer.Tick += async (s, e) =>
            {
                if (applicationData.MachineCode is null)
                {
                    try
                    {
                        await apiService.GetNewMachineCode();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Cannot get machine code. Machine code : {MachineCode}", applicationData.MachineCode);
                    }
                }
                try
                {
                    await apiService.HandlePendingCommand();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Cannot get required commands. Machine code : {MachineCode}", applicationData.MachineCode);
                }

            };
        }
    }
}
