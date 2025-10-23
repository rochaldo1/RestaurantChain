using Microsoft.EntityFrameworkCore;
using RestaurantChain.Domain.Models;
using RestaurantChain.Infrastructure.Converters;
using RestaurantChain.Repository.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantChain.Infrastructure.EFCore.Repositories
{
    internal class EFStreetsRepository : IStreetsRepository
    {
        private readonly SvcDbContext _svcDbContext;

        public EFStreetsRepository(SvcDbContext svcDbContext)
        {
            _svcDbContext = svcDbContext;
        }

        public int Create(Streets entity)
        {
            throw new NotImplementedException();
        }

        public async Task<int> CreateAsync(Streets entity, CancellationToken cancellationToken)
        {
            var efStreet = entity.ToEFStorage();
            _svcDbContext.Streets.Add(efStreet);
            await _svcDbContext.SaveChangesAsync(cancellationToken);
            return efStreet.Id;
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var efStreet = await _svcDbContext.Streets.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            _svcDbContext.Streets.Remove(efStreet);
            await _svcDbContext.SaveChangesAsync(cancellationToken);
        }

        public Streets Get(string streetName)
        {
            throw new NotImplementedException();
        }

        public Streets Get(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Streets> GetAsync(string streetName, CancellationToken cancellationToken)
        {
            var efStreet = await _svcDbContext.Streets.FirstOrDefaultAsync(x => x.StreetName == streetName, cancellationToken);
            if (efStreet == null)
                return null;
            return efStreet.ToDomain();
        }

        public async Task<Streets> GetAsync(int id, CancellationToken cancellationToken)
        {
            var efStreet = await _svcDbContext.Streets.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (efStreet == null)
                return null;
            return efStreet.ToDomain();
        }

        public IReadOnlyCollection<Streets> List()
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyCollection<Streets>> ListAsync(CancellationToken cancellationToken)
        {
            var efStreets = await _svcDbContext.Streets.ToListAsync(cancellationToken);
            return efStreets.Select(x => x.ToDomain()).ToList();
        }

        public void Update(Streets entity)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateAsync(Streets entity, CancellationToken cancellationToken)
        {
            var efStreet = await _svcDbContext.Streets.FirstOrDefaultAsync(x => x.Id == entity.Id, cancellationToken);
            efStreet.StreetName = entity.StreetName;
            await _svcDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
