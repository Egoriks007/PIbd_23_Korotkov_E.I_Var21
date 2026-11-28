
using LabWork1.Data;
using LabWork1.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LabWork1.Repositories.Implementations
{
    internal class ApartmentRepository : BaseRepository<Apartment>, IApartmentRepository
    {
        public ApartmentRepository(
            AppDbContext context,
            ILogger<ApartmentRepository> logger)
            : base(context, logger)
        {
        }

        public IEnumerable<Apartment> ReadApartments()
        {
            _logger.LogInformation("Получение списка квартир");

            try
            {
                var result = _context.Apartments
                    .Include(a => a.Deals)
                    .AsNoTracking()
                    .ToList();

                _logger.LogInformation(
                    "Получено квартир: {Count}",
                    result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении квартир");
                throw;
            }
        }

        public Apartment ReadApartmentById(int id) => ReadById(id)!;

        public void CreateApartment(Apartment apartment) => Create(apartment);

        public void UpdateApartment(Apartment apartment) => Update(apartment);

        public void DeleteApartment(int id) => Delete(id);
    }
}
