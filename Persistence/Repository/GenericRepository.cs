using Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class, new()
    {
        protected readonly ApplicationDbContext _db;

        public GenericRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _db.FindAsync<T>(id);
        }

        public async Task<List<T>> GetAll()
        {
            return await _db.Set<T>().ToListAsync();
        }

        public async Task<List<T>> GetAllNoTracking()
        {
            return await _db.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task<T> AddAsync(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException("AddAsync(): entity parameters is null.");

            try
            {
                await _db.AddAsync(entity);
                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"AddAsync(): cannot insert data : {ex.Message}");
            }
        }

        public async Task<T> UpdateAsync(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException("UpdateAsync(): entity parameters is null.");

            try
            {
                _db.Update(entity);
                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"UpdateAsync(): cannot update data : {ex.Message}");
            }
        }

        public async Task<T> DeleteAsync(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException("DeleteAsync(): entity parameters is null.");

            try
            {
                _db.Remove(entity);
                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"DeleteAsync(): cannot delete data : {ex.Message}");
            }
        }
    }

}
