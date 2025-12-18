using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitoring.DAL.Entities
{
    public class TelemetryRecord
    {
        public int TelemetryRecordId { get; set; }
        public DateTime Timestamp { get; set; }
        public string Metric { get; set; }
        public double Value { get; set; }

        public int SensorUnitId { get; set; }
        public SensorUnit SensorUnit { get; set; }
    }
}
 