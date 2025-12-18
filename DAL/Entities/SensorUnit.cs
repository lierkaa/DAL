using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitoring.DAL.Entities
{
    public class SensorUnit
    {
        public int SensorUnitId { get; set; }
        public string SensorType { get; set; }
        public string Unit { get; set; }

        public int StationNodeId { get; set; }
        public StationNode StationNode { get; set; }
    }
}
 