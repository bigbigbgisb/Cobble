using Cobble.Abstractions;
using Cobble.Messages;
using Cobble.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cobble.ViewModels
{
    public partial class AchievementPageViewModel : PageViewModelBase
    {
        private ApplicationData _applicationData;
        [ObservableProperty]
        Dictionary<string, DateTime> _achievements;

        public AchievementPageViewModel(ThemeViewModel themeViewModel, IWindowService windowService, ApplicationData applicationData) : base(themeViewModel, windowService)
        {
            _applicationData = applicationData;
            _achievements = applicationData.AchievementsData.Achievements;
            WeakReferenceMessenger.Default.Register<AddAchievementMessage>(this, (r, m) =>
            {
                Achievements[m.Name] = DateTime.Now;
            });
        }

        partial void OnAchievementsChanged(Dictionary<string, DateTime> value)
        {
            _applicationData.AchievementsData.Achievements = Achievements;
        }

    }
}
