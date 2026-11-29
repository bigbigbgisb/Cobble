using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;

namespace Cobble.Abstractions
{
    public interface ICobbleTimer
    {
        TimeSpan Interval { get; set; }
        void Start();
        void Stop();
        void Sleep(TimeSpan time);
    }
}
