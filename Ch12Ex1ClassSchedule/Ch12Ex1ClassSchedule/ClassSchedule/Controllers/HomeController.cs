using Microsoft.AspNetCore.Mvc;
using ClassSchedule.Models;

namespace ClassSchedule.Controllers
{
    public class HomeController : Controller
    {
        private IClassScheduleUnitOfWork data { get; set; }

        public HomeController(IClassScheduleUnitOfWork unit)
        {
            data = unit;
        }

        public ViewResult Index(int id)
        {
            var dayOptions = new QueryOptions<Day>
            {
                OrderBy = d => d.DayId
            };

            var classOptions = new QueryOptions<Class>
            {
                Includes = "Teacher, Day"
            };

       
            if (id == 0)
            {
                classOptions.OrderBy = c => c.DayId;
                classOptions.ThenOrderBy = c => c.MilitaryTime;
            }
            else
            {
                classOptions.Where = c => c.DayId == id;
                classOptions.OrderBy = c => c.MilitaryTime;
            }

            var dayList = data.Days.List(dayOptions);
            var classList = data.Classes.List(classOptions);

            ViewBag.Id = id;
            ViewBag.Days = dayList;
            return View(classList);
        }
    }
}