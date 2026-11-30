using Cobble.Abstractions;
using Cobble.Messages;
using Cobble.Models;
using Cobble.Services;
using Cobble.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
namespace Cobble.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private ILogger<MainWindowViewModel> _logger;
        private readonly RollingTimer _rollingTimer;
        [ObservableProperty]
        INavigationService _navigationService;
        IWindowService _windowService;
        bool _isDashboardVisible = false;
        [RelayCommand]
        private void ToTimetablePage()
        {
            NavigationService.NavigateTo<TimetablePageViewModel>();
        }
        [RelayCommand]
        private void ToMemoPage()
        {
            NavigationService.NavigateTo<MemoPageViewModel>();
        }
        [RelayCommand]
        private void ToLuckyDrawPage()
        {
            NavigationService.NavigateTo<LuckyDrawPageViewModel>();
        }
        [RelayCommand]
        private void ToSettingsPage()
        {
            NavigationService.NavigateTo<SettingsPageViewModel>();
        }
        [RelayCommand]
        private void ToEasterEggPage()
        {
            NavigationService.NavigateTo<EasterEggPageViewModel>();
            WeakReferenceMessenger.Default.Send(new AddAchievementMessage("发现了彩蛋欸"));
            WeakReferenceMessenger.Default.Send(new ShowTipMessage("你发现了??", true));
        }
        [RelayCommand]
        private void ToHelpPage()
        {
            NavigationService.NavigateTo<HelpPageViewModel>();
        }
        [RelayCommand]
        private void ToAchievementPage()
        {
            NavigationService.NavigateTo<AchievementPageViewModel>();  
        }
        public MainWindowViewModel(ThemeViewModel themeViewModel, INavigationService navigationService, IWindowService windowService, ILogger<MainWindowViewModel> logger,ApplicationData applicationData, RollingTimer rollingTimer) : base(themeViewModel)
        {
            ThemeViewModel.ChangeTheme(applicationData.GlobalSettingsData.CobbleTheme);
            NavigationService = navigationService;
            _logger = logger;
            _rollingTimer = rollingTimer;
            _rollingTimer.Start();
            _windowService = windowService;
            ToTimetablePage();
            WeakReferenceMessenger.Default.Register<ShowRemoteMessagePopupWindowMessage>(this, (r, m) =>  new RemoteMessagePopupWindow() { DataContext = new RemoteMessagePopupWindowViewModel(ThemeViewModel, m.RemoteMessage)}.Show() );
            WeakReferenceMessenger.Default.Register<ToggleDashboardPopupMessage>(this, (r, m) =>
            {
                if (!_isDashboardVisible)
                {
                    _windowService.ShowWindow<DashboardPopupWindowViewModel>();
                    _isDashboardVisible = true;
                }   
                else
                    _windowService.CloseWindow<DashboardPopupWindowViewModel>();
            });
            WeakReferenceMessenger.Default.Register<ShowDashboardPopupMessage>(this, (r, m) =>
            {
                if (!_isDashboardVisible)
                {
                    _windowService.ShowWindow<DashboardPopupWindowViewModel>();
                    _isDashboardVisible = true;
                }
                  
            });
            WeakReferenceMessenger.Default.Register<HideDashboardPopupMessage>(this, (r, m) =>
            {
                if (_isDashboardVisible)
                    _windowService.CloseWindow<DashboardPopupWindowViewModel>();
            });
            WeakReferenceMessenger.Default.Register<DashboardPopupClosedMessage>(this, (r, m) =>
            {
                _isDashboardVisible = false;
            });
        }
    }
}
