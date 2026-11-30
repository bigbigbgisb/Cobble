using Cobble.Messages;
using Cobble.Models;
using Cobble.Shared.Models;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace Cobble.Services
{
    public class ApiService(ApiClient apiClient, ILogger<ApiService> logger, ApplicationData applicationData)
    {
        private ApplicationData _applicationData = applicationData;
        private readonly ILogger<ApiService> _logger = logger;
        private readonly ApiClient _apiClient = apiClient;
        public async Task GetNewMachineCode()
        {
            var codeResponse = await _apiClient.HttpClient.PostAsync("/api/commands/machinecode/new", null);
            _logger.LogInformation("Web response from {Url} : {Content}", "api/commands/machinecode/new", await codeResponse.Content.ReadAsStringAsync());
            var code = await codeResponse.Content.ReadFromJsonAsync<MachineCode>();
            if (code is not null)
            {
                _applicationData.MachineCode = code;
            }
        }
        public async Task HandlePendingCommand()
        {
            var commandResponse = await _apiClient.HttpClient.PostAsJsonAsync("/api/commands/pending/pending", _applicationData.MachineCode);
            _logger.LogInformation("Web response from {Url} : {Content}", "/api/commands/pending/pending", await commandResponse.Content.ReadAsStringAsync());
            var commands = await commandResponse.Content.ReadFromJsonAsync<Command[]>() ?? [];
            foreach (var command in commands)
            {
                if (command is ShowTimetableCommand) WeakReferenceMessenger.Default.Send<ShowTimetablePopupMessage>();
                else if (command is HideTimetableCommand) WeakReferenceMessenger.Default.Send<HideTimetablePopupMessage>();
                else if (command is ShowDashboardCommand) WeakReferenceMessenger.Default.Send<ShowDashboardPopupMessage>();
                else if (command is HideDashboardCommand) { WeakReferenceMessenger.Default.Send<PauseAutoShowTimerMessage>(); WeakReferenceMessenger.Default.Send<HideDashboardPopupMessage>(); }
                else if (command is EnableAutoShowCommand) WeakReferenceMessenger.Default.Send<StartAutoShowTimerMessage>();
                else if (command is DisableAutoShowCommand) WeakReferenceMessenger.Default.Send<StopAutoShowTimerMessage>();
                else if (command is AddMemoCommand addMemoCommand) WeakReferenceMessenger.Default.Send(new AddMemoMessage(addMemoCommand.MemoInfo));
                else if (command is RemoveMemoCommand removeMemoCommand) WeakReferenceMessenger.Default.Send(new RemoveMemoMessage(removeMemoCommand.MemoInfo));
                else if (command is SendRemoteMessageCommand remoteMessageCommand) WeakReferenceMessenger.Default.Send(new ShowRemoteMessagePopupWindowMessage(remoteMessageCommand.RemoteMessage));
            }
        }
    }
}
