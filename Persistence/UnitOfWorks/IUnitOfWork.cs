using Core.Entities;
using Core.Interfaces;

namespace Persistence.UnitOfWorks
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Department> Departments { get; }
        IGenericRepository<Inspector> Inspectors { get; }
        IGenericRepository<Assignment> Assignments { get; }
        IGenericRepository<AssignmentTrack> AssignmentTracks { get; }
        IGenericRepository<Attachment> Attachments { get; }
        IGenericRepository<InformationRequest> InformationRequests { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
