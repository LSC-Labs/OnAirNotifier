using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnAirNotifier.Controls
{
    /// <summary>
    /// Watcher for the Web cams active...
    /// </summary>
    internal class CWebCamWatcher : CMediaNodeWatcher
    {
        public CWebCamWatcher() 
            : base(@"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\webcam")
        {
        }
    }
}
