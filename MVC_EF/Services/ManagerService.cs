using Microsoft.EntityFrameworkCore;
using MVC_EF.Data;
using MVC_EF.Interface;
using MVC_EF.Models;

namespace MVC_EF.Services
{
    public class ManagerService : IManagerService
    {

        ApplicationDbContext db;

        public ManagerService(ApplicationDbContext db)
        {
            this.db = db;
        }
        public void AddManager(Manager manager)
        {
            db.Managers.Add(manager);
            db.SaveChanges();
        }

        public void DeleteManager(int id)
        {
            var manager = db.Managers.Find(id);

            if(manager != null)
            {
                db.Managers.Remove(manager);
                db.SaveChanges();
            }
        }

        public List<Manager> GetAllManagers()
        {
            return db.Managers.ToList();
        }

        public Manager GetManagerById(int id)
        {
            return db.Managers.Find(id);
        }

        public void UpdateManager(Manager manager)
        {
            db.Managers.Update(manager);
            db.SaveChanges();
        }
    }
}
