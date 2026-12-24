using IMCAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace IMCAPI.DB.Repositories
{

    public interface IRepository<T> where T : Base
    {
        Task<List<T>> GetAll();
        Task<T?> GetById(int id);
        Task<List<T>> GetAllByCondition(Expression<Func<T, bool>> condition);

        Task Add(T entity);
        Task AddRange(IEnumerable<T> entities);

        Task<bool> Delete(int id);
        Task DeleteRange(IEnumerable<int> ids);

        void Update(T entity);
        Task<bool> UpdateAsync(int id, T entity);
        Task UpdateRangeAsync(IEnumerable<int> ids, IEnumerable<T> entities);
    }

    public class BaseRepository<T> : IRepository<T> where T : Base
    {
        protected readonly ApplicationContext _context;
        protected readonly DbSet<T> _entities;
        public BaseRepository(ApplicationContext context)
        {
            _context = context;
            _entities = context.Set<T>();
        }

        public virtual async Task<List<T>> GetAll()
        {
            var result = await _entities.ToListAsync();
            return result;
        }
        public virtual async Task<T?> GetById(int id)
        {
            var result = await _entities.FirstOrDefaultAsync(x => x.Id == id);
            if (result is null) return null;

            var entry = _context.Entry(result);
            foreach (var collection in entry.Collections)
            {
                await collection.LoadAsync();
            }

            return result;
        }
        public virtual async Task<List<T>> GetAllByCondition(Expression<Func<T, bool>> condition)
        {
            return await _entities.Where(condition).ToListAsync();
        }

        public virtual async Task Add(T entity)
        {
            entity.Id = 0;
            AssignTenant(entity);
            entity.UpdatedAt = DateTime.UtcNow;
            await _entities.AddAsync(entity);
            await _context.SaveChangesAsync();
        }
        public virtual async Task AddRange(IEnumerable<T> entities)
        {
            var entityList = entities.ToList();
            foreach (var item in entityList)
            {
                item.Id = 0;
                AssignTenant(item);
                item.UpdatedAt = DateTime.UtcNow;
            }
            await _entities.AddRangeAsync(entityList);
            await _context.SaveChangesAsync();
        }

        public virtual async Task<bool> Delete(int id)
        {
            T? entity = await FindDeletableRow(id);
            if (entity == null) return false;
            if( entity.IsActive)
            {
                entity.UpdatedAt = DateTime.UtcNow;
                entity.IsActive = false;
                Update(entity);
            }
            else
            {
                _entities.Remove(entity);
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    _context.Entry(entity).State = EntityState.Unchanged;
                }
            }
            return true;
        }
        public virtual async Task DeleteRange(IEnumerable<int> ids)
        {
            var deleteEntities = new List<T>();
            foreach (var item in ids)
            {
                T? result = await FindDeletableRow(item);
                if (result == null) continue;
                if (result.IsActive)
                {
                    result.UpdatedAt = DateTime.UtcNow;
                    result.IsActive = false;
                }
                else
                {
                    deleteEntities.Add(result);
                }
            }
            _entities.RemoveRange(deleteEntities);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                foreach (var entity in deleteEntities) _context.Entry(entity).State = EntityState.Unchanged;
            }
        }

        public virtual void Update(T entity)
        {
            var persisted = _entities.FirstOrDefault(current => current.Id == entity.Id);
            if (persisted is null) return;
            CopyClientValues(entity, persisted);
            _context.SaveChanges();
        }
        public virtual async Task<bool> UpdateAsync(int id, T entity)
        {
            var persisted = await _entities.FirstOrDefaultAsync(current => current.Id == id);
            if (persisted is null) return false;
            CopyClientValues(entity, persisted);
            await _context.SaveChangesAsync();
            return true;
        }
        public virtual async Task UpdateRangeAsync(IEnumerable<int> ids, IEnumerable<T> entities)
        {
            var byId = entities.GroupBy(entity => entity.Id).ToDictionary(group => group.Key, group => group.First());
            foreach (var id in ids.Distinct())
            {
                if (!byId.TryGetValue(id, out var source)) continue;
                var persisted = await _entities.FirstOrDefaultAsync(current => current.Id == id);
                if (persisted is not null) CopyClientValues(source, persisted);
            }
            await _context.SaveChangesAsync();
        }

        private async Task<T?> FindDeletableRow(int id)
        {
            var query = _entities.AcrossOrganizations().Where(row => row.Id == id);
            query = _context.IsSuperadmin
                ? query.Where(row => row.TenantId == _context.CurrentTenantId || row.TenantId == 0)
                : query.Where(row => row.TenantId == _context.CurrentTenantId);
            return await query.FirstOrDefaultAsync();
        }

        private static readonly HashSet<string> ServerControlledProperties = new(StringComparer.Ordinal)
        {
            nameof(Base.Id), nameof(Base.IsActive), nameof(Base.CreatedAt), nameof(Base.CreatedBy),
            nameof(Base.UpdatedAt), nameof(Base.UpdatedBy), nameof(Base.TenantId)
        };

        private void CopyClientValues(T source, T persisted)
        {
            var sourceValues = _context.Entry(source).CurrentValues;
            var persistedValues = _context.Entry(persisted).CurrentValues;
            foreach (var property in persistedValues.Properties)
            {
                if (!ServerControlledProperties.Contains(property.Name))
                    persistedValues[property.Name] = sourceValues[property.Name];
            }
        }
        private void AssignTenant(T entity)
        {
            entity.TenantId = entity is Constants constant && Services.TenantScope.IsShared(constant)
                ? 0 : _context.CurrentTenantId;
            if (entity is Item item)
                foreach (var attachment in item.Attachments) attachment.TenantId = entity.TenantId;
        }
    }
}
