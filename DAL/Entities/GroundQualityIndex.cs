using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitoring.DAL.Entities
{
    public class GroundQualityIndex
    {
        public int GroundQualityIndexId { get; set; }
        public double IndexValue { get; set; }
        public string Category { get; set; }
    }
}

