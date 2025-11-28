using System.ComponentModel.DataAnnotations;

namespace WebApplicationAppDemo.Models
{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }

        [Required(ErrorMessage ="Required Name")]
        public string DeptName { get; set; }=string.Empty;
    }
}
