using System.Data.Entity;
using Monitoring.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;


namespace Monitoring.DAL.EF
{
    public class MonitoringContext : DbContext
    {
        public MonitoringContext() : base("name=MonitoringDB")
        {
        }

        public DbSet<StationNode> StationNodes { get; set; }
        public DbSet<SensorUnit> SensorUnits { get; set; }
        public DbSet<TelemetryRecord> TelemetryRecords { get; set; }
        public DbSet<SamplePackage> SamplePackages { get; set; }
        public DbSet<SampleAnalysis> SampleAnalyses { get; set; }
        public DbSet<MonthlySummary> MonthlySummaries { get; set; }
        public DbSet<GroundQualityIndex> GroundQualityIndices { get; set; }
        public DbSet<NormLimit> NormLimits { get; set; }
        public DbSet<Notification> Notifications { get; set; }
    }
}

