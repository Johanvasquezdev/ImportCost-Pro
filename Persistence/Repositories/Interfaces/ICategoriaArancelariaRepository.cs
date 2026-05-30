using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

// Define consultas y persistencia para categorias arancelarias.
public interface ICategoriaArancelariaRepository
{
    Task<CategoriaArancelaria?> GetByIdAsync(int id);
    Task<IReadOnlyList<CategoriaArancelaria>> GetAllAsync();
    Task<IReadOnlyList<CategoriaArancelaria>> GetActiveAsync();
    Task<bool> ExistsCodigoAsync(string codigo, int? excludeId = null);
    Task<bool> HasProductsAsync(int id);
    Task AddAsync(CategoriaArancelaria entity);
    void Update(CategoriaArancelaria entity);
    void Remove(CategoriaArancelaria entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
