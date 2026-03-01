using ClassSchedule.Models;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ClassSchedule.Controllers
{
    public class HomeController : Controller
    {

        // Update the Home and Class controllers to use the unit of work class


        private IClassScheduleUnitOfWork unitOfWork { get; set; }

        // Update constructor
          
        public HomeController(ClassScheduleContext ctx)
        {
            unitOfWork = new ClassScheduleUnitOfWork(ctx);
        }


        public ViewResult Index(int id)
        {
            // options for Days query
            var dayOptions = new QueryOptions<Day> {
                OrderBy = d => d.DayId
            };

            // options for Classes query
            var classOptions = new QueryOptions<Class> {
                Includes = "Teacher, Day"
            };


            // #35. Update the Index() action method to use the new property to sort by time as well as day on first load.

            // order classes by Day if no filter. Otherwise, filter by day and order by time.

            if (id == 0) {
                classOptions.OrderBy = c => c.DayId;
                classOptions.ThenOrderBy = c => c.MilitaryTime;
            }
            else {
                classOptions.Where = c => c.DayId == id;
                classOptions.OrderBy = c => c.MilitaryTime;
            }

            // execute queries
            var dayList = unitOfWork.Days.List(dayOptions);
            var classList = unitOfWork.Classes.List(classOptions);

            // send data to view
            ViewBag.Id = id;
            ViewBag.Days = dayList;
            return View(classList);
        }
    }
}