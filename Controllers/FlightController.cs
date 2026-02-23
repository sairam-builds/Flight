using Flight.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Flight.Controllers
{
    public class FlightController : Controller
    {
        private readonly FlightContext _context;

        public FlightController(FlightContext context) => _context = context;

        // Predefined city list (dropdown requirement)
        private static readonly List<string> Cities = new()
        {
            "All",
            "Chicago",
            "New York",
            "Dubai",
            "London",
            "Hong Kong",
            "San Francisco",
            "Boston",
            "Atlanta",
            "Miami"
        };

        private void LoadCityLists()
        {
            // "All" is in list; for Add/Edit we usually don’t want "All", but it’s fine.
            ViewBag.Cities = new SelectList(Cities.Where(c => c != "All").ToList());
        }

        // GET: /flight
        public IActionResult Index()
        {
            var flights = _context.Flights
                .AsNoTracking()
                .OrderBy(f => f.FlightNumber)
                .ToList();

            return View(flights);
        }

        // GET: /flight/add
        [HttpGet]
        public IActionResult Add()
        {
            LoadCityLists();
            ViewBag.IsEdit = false;
            return View("Edit", new Flight.Models.Flight { Date = DateTime.Today });
        }

        // POST: /flight/add
        [HttpPost]
        public IActionResult Add(Flight.Models.Flight flight)
        {
            LoadCityLists();
            ViewBag.IsEdit = false;

            if (!ModelState.IsValid)
                return View("Edit", flight);

            // Prevent duplicate PK
            bool exists = _context.Flights.Any(f => f.FlightNumber == flight.FlightNumber);
            if (exists)
            {
                ModelState.AddModelError(nameof(Flight.Models.Flight.FlightNumber),
                    "That flight number already exists.");
                return View("Edit", flight);
            }

            _context.Flights.Add(flight);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        
        [HttpGet]
        public IActionResult Edit(string id)
        {
            LoadCityLists();
            ViewBag.IsEdit = true;

                var flight = _context.Flights
                .FirstOrDefault(f => f.FlightNumber.ToLower() == id.ToLower());
            if (flight == null) return NotFound();

            return View(flight);
        }

        // POST: /flight/edit
        [HttpPost]
        public IActionResult Edit(Flight.Models.Flight flight)
        {
            LoadCityLists();
            ViewBag.IsEdit = true;

            if (!ModelState.IsValid)
                return View(flight);

            _context.Flights.Update(flight);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // GET: /flight/delete/{id}
        [HttpGet]
        public IActionResult Delete(string id)
        {
            var flight = _context.Flights
                .AsNoTracking()
                .FirstOrDefault(f => f.FlightNumber.ToLower() == id.ToLower());

            if (flight == null) return NotFound();

            return View(flight); // confirmation page
        }

        // POST: /flight/deleteconfirmed
        [HttpPost]
        public IActionResult DeleteConfirmed(string flightNumber)
        {
            var flight = _context.Flights
                .FirstOrDefault(f => f.FlightNumber.ToLower() == flightNumber.ToLower());

            if (flight != null)
            {
                _context.Flights.Remove(flight);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}