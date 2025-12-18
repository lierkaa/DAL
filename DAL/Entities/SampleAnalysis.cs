using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitoring.DAL.Entities
{
    public class SampleAnalysis
    {
        public int SampleAnalysisId { get; set; }
        public string Metric { get; set; }
        public double Result { get; set; }

        public int SamplePackageId { get; set; }
        public SamplePackage SamplePackage { get; set; }
    }
}
 