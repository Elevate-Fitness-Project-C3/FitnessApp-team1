using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using PaymentService.Domain.Common;
using PaymentService.Domain.IRepositories;
using PaymentService.Infrastructure.Persistence.Configurations;

namespace PaymentService.Infrastructure.Persistence.DataAccess
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly PaymentDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(PaymentDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public IQueryable<T> GetAll() => _dbSet;

        public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => await _dbSet.FindAsync(new object[] { id }, cancellationToken);

        public void Add(T entity) => _dbSet.Add(entity);

        public void Update(T entity) => _dbSet.Update(entity);

        public void Delete(T entity) => _dbSet.Remove(entity);

        public void SaveInclude(T entity, params string[] includedProperties)
        {
            if (includedProperties.Contains(nameof(BaseEntity.Id)))
                throw new ArgumentException("The key cannot be included in a targeted update.", nameof(includedProperties));

            var localEntity = _dbSet.Local.FirstOrDefault(e => e.Id == entity.Id);

            // Not tracked yet: attach the stub and mark ONLY the selected properties as modified
            if (localEntity is null)
            {
                _dbSet.Attach(entity);
                var stubEntry = _context.Entry(entity);
                foreach (var name in includedProperties)
                    stubEntry.Property(name).IsModified = true;
                return;
            }

            // Already tracked: copy ONLY the selected properties (when a different instance is given),
            // mark them modified, and never touch the other properties or their pending flags
            var entry = _context.Entry(localEntity);
            foreach (var name in includedProperties)
            {
                if (!ReferenceEquals(localEntity, entity))
                    entry.Property(name).CurrentValue = _context.Entry(entity).Property(name).CurrentValue;

                entry.Property(name).IsModified = true;
            }
        }
    }
}
