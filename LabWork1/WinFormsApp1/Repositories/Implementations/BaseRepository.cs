using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using LabWork1.Data;

namespace LabWork1.Repositories.Implementations
{
    internal class BaseRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly ILogger _logger;

        public BaseRepository(
            AppDbContext context,
            ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        protected List<T> ReadAll()
        {
            _logger.LogInformation("Получение всех записей");

            try
            {
                var result = _context.Set<T>()
                    .AsNoTracking()
                    .ToList();

                _logger.LogDebug( "Получено записей: {Count}",result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении записей");
                throw;
            }
        }


        protected T? ReadById(int id)
        {
            _logger.LogInformation("Получение записи по ID {Id}", id);

            try
            {
                var result = _context.Set<T>()
                    .AsNoTracking()
                    .FirstOrDefault(x =>
                        EF.Property<int>(x, "Id") == id);

                if (result == null)
                    _logger.LogWarning("Запись с ID {Id} не найдена", id);
                else
                    _logger.LogDebug("Запись с ID {Id} найдена", id);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении записи");
                throw;
            }
        }


        protected void Create(T entity)
        {
            _logger.LogInformation("Добавление записи");

            try
            {
                _context.Set<T>().Add(entity);
                _context.SaveChanges();

                _logger.LogInformation("Запись успешно добавлена");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении записи");
                throw;
            }
        }

        protected void Update(T entity)
        {
            _logger.LogInformation("Изменение записи");

            try
            {
                // Получаем ID изменяемого объекта
                var entityId = _context.Entry(entity)
                    .Property("Id").CurrentValue;

                // Ищем объект с таким же ID,
                // который уже отслеживается контекстом
                var localEntity = _context.Set<T>().Local
                    .FirstOrDefault(x =>
                        _context.Entry(x)
                            .Property("Id").CurrentValue
                            ?.Equals(entityId) == true);

                // Если найден другой экземпляр,
                // прекращаем его отслеживание
                if (localEntity != null &&
                    !ReferenceEquals(localEntity, entity))
                {
                    _context.Entry(localEntity).State =
                        EntityState.Detached;
                }

                // Начинаем отслеживать новый объект
                _context.Set<T>().Update(entity);

                // Сохраняем изменения
                _context.SaveChanges();

                _logger.LogInformation("Запись успешно изменена");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при изменении записи");
                throw;
            }
        }

        protected void Delete(int id)
        {
            _logger.LogInformation(
                "Удаление записи с ID {Id}",
                id);

            try
            {
                var entity = _context.Set<T>().Find(id);

                if (entity == null)
                    throw new InvalidOperationException(
                        "Запись не найдена");

                _context.Set<T>().Remove(entity);
                _context.SaveChanges();

                _logger.LogInformation("Запись успешно удалена");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении записи");
                throw;
            }
        }
    }
}
