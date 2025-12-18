using Monitoring.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Monitoring.DAL.Entities
{
    public class StationNode
    {
        public int StationNodeId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }

        public ICollection<SensorUnit> Sensors { get; set; }
        public ICollection<SamplePackage> SamplePackages { get; set; }
        public ICollection<MonthlySummary> MonthlySummaries { get; set; }
    }
}

