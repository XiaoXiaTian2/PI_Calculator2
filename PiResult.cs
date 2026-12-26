using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PI_Calculator2
{
    [AddINotifyPropertyChangedInterface]
    public class PiResult
    {
        public string? Sample { get; set; }
        public string? Time { get; set; }
        public string? Value { get; set; }
        public CancellationTokenSource? Cts { get; set; }
        public MissionStatus Status { get; set; } = MissionStatus.Pending;
        public string ButtonText => Status == MissionStatus.Pending || Status == MissionStatus.Running ? "取消" : "刪除";
    }
}
