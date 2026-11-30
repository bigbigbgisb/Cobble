using Cobble.Messages;
using CobbleShared.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Media;
using System.Windows.Threading;

namespace Cobble.ViewModels
{
    public partial class RemoteMessagePopupWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        RemoteMessage _remoteMessage;
        private readonly MediaPlayer _mediaPlayer = new();

        public RemoteMessagePopupWindowViewModel(ThemeViewModel themeViewModel, RemoteMessage remoteMessage) : base(themeViewModel)
        {
            _remoteMessage = remoteMessage;
            WeakReferenceMessenger.Default.Send(new StartRemoteMessagePopupWindowCloseTimer(remoteMessage.Time));
            _mediaPlayer.Open(new Uri(Path.Combine(AppContext.BaseDirectory, "Assets", "tip.mp3")));
            _mediaPlayer.Volume = 1;
            _mediaPlayer.Play();
            
        }
    }
}
