using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);

    }
}
