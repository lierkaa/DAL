using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Monitoring.DAL.Repositories.Interfaces;

namespace Monitoring.DAL.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IStationNodeRepository StationNodes { get; }
        ISamplePackageRepository SamplePackages { get; }
        IMonthlySummaryRepository MonthlySummaries { get; }
        void Save();
    }
}
