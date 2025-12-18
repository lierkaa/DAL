using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitoring.DAL.Entities
{
    public class MonthlySummary
    {
        public int MonthlySummaryId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }

        public int StationNodeId { get; set; }
        public StationNode StationNode { get; set; }
    }
}

