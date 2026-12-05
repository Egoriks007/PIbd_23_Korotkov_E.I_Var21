
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using LabWork1.Data;
using LabWork1.Entities;

namespace LabWork1.Repositories.Implementations
{
    internal class DealRepository : BaseRepository<Deal>, IDealRepository
    {
        public DealRepository(AppDbContext context,ILogger<DealRepository> logger)  : base(context, logger)
        {
        }

        public IEnumerable<Deal> ReadDeals()
        {
            _logger.LogInformation("Получение списка сделок");

            try
            {
                var result = _context.Deals
                    .Include(d => d.Client)
                    .Include(d => d.Apartment)
                    .Include(d => d.ProvidedServices)
                        .ThenInclude(ps => ps.Service)
                    .AsNoTracking()
                    .ToList();

                _logger.LogInformation("Получено сделок: {Count}",result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении сделок");
                throw;
            }
        }

        public Deal ReadDealById(int id)
        {
            return _context.Deals
                .Include(d => d.Client)
                .Include(d => d.Apartment)
                .Include(d => d.ProvidedServices)
                    .ThenInclude(ps => ps.Service)
                .AsNoTracking()
                .FirstOrDefault(d => d.Id == id)!;
        }

        public void CreateDeal(Deal deal) => Create(deal);

        public void UpdateDeal(Deal deal) => Update(deal);

        public void DeleteDeal(int id) => Delete(id);

        public void SaveDealWithServices(
            Deal deal, IEnumerable<ProvidedService> services)
        {
            _logger.LogInformation("Сохранение сделки вместе с оказанными услугами");

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                if (deal.Id == 0)
                {
                    _context.Deals.Add(deal);
                    _context.SaveChanges();
                }
                else
                {
                    var oldServices = _context.ProvidedServices
                        .Where(ps => ps.DealId == deal.Id)
                        .ToList();

                    _context.ProvidedServices.RemoveRange(oldServices);

                    _context.Deals.Update(deal);
                    _context.SaveChanges();
                }

                foreach (var service in services)
                {
                    service.DealId = deal.Id;
                    _context.ProvidedServices.Add(service);
                }

                _context.SaveChanges();

                transaction.Commit();

                _logger.LogInformation(
                    "Сделка и связанные услуги успешно сохранены");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                _logger.LogError(ex,  "Ошибка при сохранении сделки и услуг");

                throw;
            }
        }
    }
}
