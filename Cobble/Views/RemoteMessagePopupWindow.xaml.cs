using Cobble.Messages;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Cobble.Views
{
    /// <summary>
    /// RemoteMessagePopupWindow.xaml 的交互逻辑
    /// </summary>
    public partial class RemoteMessagePopupWindow : Window
    {
        public RemoteMessagePopupWindow()
        {
            InitializeComponent();
            Loaded += RemoteMessagePopupWindow_Loaded;
            WeakReferenceMessenger.Default.Register<StartRemoteMessagePopupWindowCloseTimer>(this, async (r, m) =>
            {
                await Task.Delay(m.Time);
                Close();
            });
            WindowState = WindowState.Minimized;
        }

        private async void RemoteMessagePopupWindow_Loaded(object sender, RoutedEventArgs e)
        {
            //To make sure the bounds at the real size.
            await Task.Delay(100);
            WindowState = WindowState.Normal;
            var workArea = SystemParameters.WorkArea;
            this.Left = (workArea.Width / 2.0) - (this.Width / 2.0);
            this.Top = (workArea.Height / 2.0) - (this.Height / 2.0);
        }
    }
}
