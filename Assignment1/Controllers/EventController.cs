
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assignment1.Data;
using Assignment1.Models;

namespace Assignment1.Controllers
{
    [Route("events")]
    public class EventController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all events from Azure SQL
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Event Manager";

            var events = await _context.Events.ToListAsync();

            return View(events);
        }

        // Display the Create Event form
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

        // Display details of a selected event
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var selectedEvent = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            return View(selectedEvent);
        }

        // Display the Edit Event form
        [HttpGet("{id:int}/edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var selectedEvent = await _context.Events.FindAsync(id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            return View(selectedEvent);
        }

        // Save changes to an existing event
        [HttpPost("{id:int}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event updatedEvent)
        {
            var selectedEvent = await _context.Events.FindAsync(id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                selectedEvent.Title = updatedEvent.Title;
                selectedEvent.Description = updatedEvent.Description;
                selectedEvent.Date = updatedEvent.Date;
                selectedEvent.Location = updatedEvent.Location;

                await _context.SaveChangesAsync();

                return RedirectToAction("Details", new { id });
            }

            return View(updatedEvent);
        }

        // Display the delete confirmation page
        [HttpGet("{id:int}/delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var selectedEvent = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            return View(selectedEvent);
        }

        // Delete the selected event
        [HttpPost("{id:int}/delete")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var selectedEvent = await _context.Events.FindAsync(id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            _context.Events.Remove(selectedEvent);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Display the Edit Attendee form
        [HttpGet("attendees/{id}/edit")]
        public async Task<IActionResult> EditAttendee(string id)
        {
            var attendee = await _context.Attendees.FindAsync(id);

            if (attendee == null)
            {
                return NotFound();
            }

            return View(attendee);
        }

        // Save updated attendee information
        [HttpPost("attendees/{id}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAttendee(
    string id, Attendee updatedAttendee)
        {
            var attendee = await _context.Attendees.FindAsync(id);

            if (attendee == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                attendee.Name = updatedAttendee.Name;
                attendee.Email = updatedAttendee.Email;

                await _context.SaveChangesAsync();

                return RedirectToAction("ViewAttendees",
                    new { id = attendee.EventId });
            }

            updatedAttendee.EventId = attendee.EventId;
            return View(updatedAttendee);
        }

        // Remove an attendee from an event
        [HttpPost("attendees/{id}/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAttendee(string id)
        {
            var attendee = await _context.Attendees.FindAsync(id);

            if (attendee == null)
            {
                return NotFound();
            }

            int eventId = attendee.EventId;

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();

            return RedirectToAction("ViewAttendees",
                new { id = eventId });
        }


        // Save a new event to the database
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event newEvent)
        {
            if (ModelState.IsValid)
            {
                _context.Events.Add(newEvent);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(newEvent);
        }

        // Display attendees for a selected event
        [HttpGet("{id:int}/attendees", Name = "ViewAttendees")]
        public async Task<IActionResult> ManageAttendees(int id)
        {
            var selectedEvent = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            ViewData["Title"] = "Manage Attendees";

            return View(selectedEvent);
        }

        // Save a new attendee to Azure SQL
        [HttpPost("{id:int}/attendees/create", Name = "RegisterAttendee")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageAttendees(
    int id, string name, string email)
        {
            var selectedEvent = await _context.Events
                .FirstOrDefaultAsync(e => e.Id == id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            var attendee = new Attendee
            {
                Name = name,
                Email = email,
                EventId = id
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            return RedirectToRoute("ViewAttendees", new { id });
        }
    }
}
