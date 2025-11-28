using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebApplicationAppDemo.Data;

namespace WebApplicationAppDemo.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly DBContextApp dB;
        public DepartmentController(DBContextApp dBContext)
        {
         this.dB = dBContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var Departments = await this.dB.Departments.ToListAsync();
            return View(Departments);
        }
    }
}
