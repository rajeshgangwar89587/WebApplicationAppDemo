using Microsoft.EntityFrameworkCore;
using WebApplicationAppDemo.Models;

namespace WebApplicationAppDemo.Data
{
    public class DBContextApp : DbContext
    {
        public DBContextApp(DbContextOptions<DBContextApp> options): base(options)
        {
        
        }
       
        public DbSet<Department> Departments { get; set; }


    }
}
