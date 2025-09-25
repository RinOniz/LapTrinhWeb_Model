using Example_Model.Models;
using Microsoft.AspNetCore.Mvc;

namespace Example_Model.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            var em = new List<Employee>();
            var em1 = new Employee();
            em1.Id = 2005;
            em1.fullName = "Do Son";
            em1.gender = "Male";
            em1.phone = "0984918569";
            em1.email = "doson070805@gmail.com";
            em1.salary = 15.5;
            em1.status = "Single";

            var em2 = new Employee();
            em2.Id = 1994;
            em2.fullName = "SonTungMTP";
            em2.gender = "Male";
            em2.phone = "0987944";
            em2.email = "tungson@gmail.com";
            em2.salary = 20.7;
            em2.status = "Single";

            em.Add(em1);
            em.Add(em2);
           
            return View(em);
        }

        public IActionResult Details()
        {
            return View();
        }
    }
}
