using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitoring.DAL.Entities
{
    public class NormLimit
    {
        public int NormLimitId { get; set; }
        public string Metric { get; set; }
        public double MaxValue { get; set; }
    }
}

