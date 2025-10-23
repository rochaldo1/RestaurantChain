using RestaurantChain.Domain.Models;

namespace RestaurantChain.Repository.Repositories;

/// <summary>
/// Справочник улицы
/// </summary>
public interface IStreetsRepository : IRepositoryBase<Streets>
{
    /// <summary>
    /// Улица по имени
    /// </summary>
    /// <param name="streetName"></param>
    /// <returns></returns>
    Streets Get(string streetName);
    
    /// <summary>
    /// Список всех улиц
    /// </summary>
    /// <returns></returns>
    IReadOnlyCollection<Streets> List();

    Task<int> CreateAsync(Streets entity, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
    Task<Streets> GetAsync(string streetName, CancellationToken cancellationToken);
    Task<Streets> GetAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Streets>> ListAsync(CancellationToken cancellationToken);
    Task UpdateAsync(Streets entity, CancellationToken cancellationToken);
}