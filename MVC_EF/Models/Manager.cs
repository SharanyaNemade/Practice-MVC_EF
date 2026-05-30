using System.ComponentModel.DataAnnotations;

namespace MVC_EF.Models
{
    public class Manager
    {
        [Key]
        public int Managerid { get; set; }

        public string? Mname { get; set; }

        // Navigation Property
        public ICollection<Employee> Employees { get; set; }
            = new List<Employee>();
    }
}
