
using Microsoft.Extensions.Logging;
using LabWork1.Data;
using LabWork1.Entities;

namespace LabWork1.Repositories.Implementations
{
    internal class ServiceRepository : BaseRepository<Service>, IServiceRepository
    {
        public ServiceRepository(
            AppDbContext context, ILogger<ServiceRepository> logger): base(context, logger)
        {
        }

        public IEnumerable<Service> ReadServices() => ReadAll();

        public Service ReadServiceById(int id) => ReadById(id)!;

        public void CreateService(Service service) => Create(service);

        public void UpdateService(Service service) => Update(service);

        public void DeleteService(int id) => Delete(id);
    }
}
