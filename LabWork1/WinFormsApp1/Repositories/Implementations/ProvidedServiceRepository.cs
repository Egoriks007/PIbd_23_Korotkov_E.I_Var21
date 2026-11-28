
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using LabWork1.Data;
using LabWork1.Entities;

namespace LabWork1.Repositories.Implementations
{
    internal class ProvidedServiceRepository
        : BaseRepository<ProvidedService>, IProvidedServiceRepository
    {
        public ProvidedServiceRepository(
            AppDbContext context,ILogger<ProvidedServiceRepository> logger): base(context, logger)
        {
        }

        // Получение всех оказанных услуг
        public IEnumerable<ProvidedService> ReadProvidedServices()
        {
            _logger.LogInformation("Получение всех оказанных услуг");

            try
            {
                var result = _context.ProvidedServices
                    .Include(ps => ps.Deal)
                    .Include(ps => ps.Service)
                    .AsNoTracking()
                    .ToList();

                _logger.LogInformation("Получено оказанных услуг: {Count}",result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении оказанных услуг");

                throw;
            }
        }

        public ProvidedService ReadProvidedServiceById(int id) => ReadById(id)!;

        // Добавление связи через транзакцию
        public void CreateProvidedService(
            ProvidedService providedService)
        {
            ExecuteInTransaction(() => Create(providedService),"Добавление оказанной услуги");
        }

        // Изменение связи через транзакцию
        public void UpdateProvidedService(
            ProvidedService providedService)
        {
            ExecuteInTransaction(() => Update(providedService),"Изменение оказанной услуги");
        }

        // Удаление связи через транзакцию
        public void DeleteProvidedService(int id)
        {
            ExecuteInTransaction(() => Delete(id), "Удаление оказанной услуги");
        }

        // Общий метод выполнения операции в транзакции
        private void ExecuteInTransaction(
            Action action,
            string operation)
        {
            _logger.LogInformation( "Начало транзакции: {Operation}",operation);

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                action();

                transaction.Commit();

                _logger.LogInformation( "Транзакция успешно завершена: {Operation}",operation);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                _logger.LogError(ex,"Ошибка транзакции: {Operation}",operation);

                throw;
            }
        }
    }
}