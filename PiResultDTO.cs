using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PI_Calculator2
{
    public enum MissionStatus { Pending, Running, Complete, Canceled }

    public class PiResultDTO
    {
        public long Sample { get; set; }
        public long Time { get; set; }
        public double Value { get; set; }
        public MissionStatus Status { get; set; }
    }
}
