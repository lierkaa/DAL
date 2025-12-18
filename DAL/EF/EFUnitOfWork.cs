using Monitoring.DAL.Repositories.Interfaces;
using Monitoring.DAL.Repositories.Impl;
using Monitoring.DAL.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Monitoring.DAL.EF
{
    public class EFUnitOfWork : IUnitOfWork
    {
        private readonly MonitoringContext db;

        public IStationNodeRepository StationNodes { get; }
        public ISamplePackageRepository SamplePackages { get; }
        public IMonthlySummaryRepository MonthlySummaries { get; }

        public EFUnitOfWork()
        {
            db = new MonitoringContext();
            StationNodes = new StationNodeRepository(db);
            SamplePackages = new SamplePackageRepository(db);
            MonthlySummaries = new MonthlySummaryRepository(db);
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Dispose()
        {
            db.Dispose();
        }
    }
}

