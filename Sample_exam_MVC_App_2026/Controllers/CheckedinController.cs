using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sample_exam_DataModel_2026;
using Tracker.WebAPIClient;

namespace Sample_exam_MVC_App_2026.Controllers
{
    [Authorize(Roles="FlightDesk")]
    public class CheckedinController : Controller
    {
        private readonly FlightContext _context;


        public CheckedinController(FlightContext context)
        {
            ActivityAPIClient.Track(StudentID: "S00000095", StudentName: "Paul Powell",
            activityName: "Rad301 Mock Exam 2026", Task: "Creating CheckIn Controller");

            _context = context;
        }

        // For sample code see week 09  AjaxClubPickerController amended for the sample exam
        public IActionResult Index()
        {
            // Week 09 Select List
            ViewBag.FlightList = new SelectList(_context.Flights.ToList(), "FlightID", "Destination");

            return View();
        }
        // Partial View Action Based on Week 09 Ajax example and amended for the sample exam
        public async Task<PartialViewResult> _FlightPassengers(int id)
        {
            
            var passengers = _context.Passengers.Include(f => f.Flight)
                .Where(p => p.FlightNumber == id).ToList();
            return PartialView(passengers);
        }
    }
}
