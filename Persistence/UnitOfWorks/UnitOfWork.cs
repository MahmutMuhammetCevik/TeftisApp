using Core.Entities;
using Core.Interfaces;
using Persistence.Database.Context;
using Persistence.Repositories;

namespace Persistence.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IGenericRepository<Department> Departments { get; }
        public IGenericRepository<Inspector> Inspectors { get; }
        public IGenericRepository<Assignment> Assignments { get; }
        public IGenericRepository<AssignmentTrack> AssignmentTracks { get; }
        public IGenericRepository<Attachment> Attachments { get; }
        public IGenericRepository<InformationRequest> InformationRequests { get; }
        
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Departments = new GenericRepository<Department>(_context);
            Inspectors = new GenericRepository<Inspector>(_context);
            Assignments = new GenericRepository<Assignment>(_context);
            AssignmentTracks = new GenericRepository<AssignmentTrack>(_context);
            Attachments = new GenericRepository<Attachment>(_context);
            InformationRequests = new GenericRepository<InformationRequest>(_context);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
