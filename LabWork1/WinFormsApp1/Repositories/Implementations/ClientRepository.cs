
using LabWork1.Data;
using LabWork1.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LabWork1.Repositories.Implementations
{
    internal class ClientRepository : BaseRepository<Client>, IClientRepository
    {
        public ClientRepository(
            AppDbContext context,
            ILogger<ClientRepository> logger)
            : base(context, logger)
        {
        }

        public IEnumerable<Client> ReadClients()
        {
            _logger.LogInformation("Получение списка клиентов");

            try
            {
                var result = _context.Clients
                    .Include(c => c.Deals)
                    .AsNoTracking()
                    .ToList();

                _logger.LogInformation(
                    "Получено клиентов: {Count}",
                    result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении клиентов");
                throw;
            }
        }

        public Client ReadClientById(int id) => ReadById(id)!;

        public void CreateClient(Client client) => Create(client);

        public void UpdateClient(Client client) => Update(client);

        public void DeleteClient(int id) => Delete(id);
    }
}
