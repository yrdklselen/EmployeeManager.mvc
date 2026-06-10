
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManager.mvc.Models
{
    [Table("Countries")]//modifier
    public class Country
    {
        public int CountryID { get; set; }
        public string Name { get; set; }
    }
}
