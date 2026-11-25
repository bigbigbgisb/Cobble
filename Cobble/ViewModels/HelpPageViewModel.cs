using Cobble.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cobble.ViewModels
{
    public partial class HelpPageViewModel(ThemeViewModel themeViewModel, IWindowService windowService) : PageViewModelBase(themeViewModel, windowService)
    {
    }
}
