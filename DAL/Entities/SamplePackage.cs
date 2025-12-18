using Monitoring.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitoring.DAL.Entities
{
    public class SamplePackage
    {
        public int SamplePackageId { get; set; }
        public DateTime CollectedAt { get; set; }

        public int StationNodeId { get; set; }
        public StationNode StationNode { get; set; }

        public ICollection<SampleAnalysis> Analyses { get; set; }
    }
}

