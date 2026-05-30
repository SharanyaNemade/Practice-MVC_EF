using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using MVC_EF.Models;

namespace MVC_EF.Interface
{
    public interface IManagerService
    {
        List<Manager> GetAllManagers();

        Manager GetManagerById(int id);

        void AddManager(Manager manager);

        void UpdateManager(Manager manager);

        void DeleteManager(int id);
    }
}
