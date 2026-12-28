using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class GenericRepository<T>(PosDbContext db) : IGenericRepository<T> where T : class
    {
        protected readonly PosDbContext _db = db;
        protected readonly DbSet<T> set = db.Set<T>();

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default) =>
            await set.FindAsync([id], ct);

        public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default) =>
            await set.AsNoTracking().ToListAsync(ct);

        public void Add(T entity) => set.Add(entity);
        public void Update(T entity) => set.Update(entity);
        public void Delete(T entity) => set.Remove(entity);
    }
}
