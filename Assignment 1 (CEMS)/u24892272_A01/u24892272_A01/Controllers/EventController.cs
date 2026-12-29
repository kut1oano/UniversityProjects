using Microsoft.AspNetCore.Mvc;
using u24892272_A01.Models;
using System.Collections.Generic;
using System.Linq; // Makes finding the max EventId easier

namespace u24892272_A01.Controllers
{
    public class EventController : Controller
    {
        // Declare an in-memory list cache shared across all controller interactions
        private static List<Event> eventList = new List<Event>()
        {
            // Sample data for layout testing
            new Event
            {
                EventId = 1,
                EventTitle = "C# Web Programming Bootcamp",
                EventType = "Workshop",
                EventLocation = "Main Campus",
                EventDate = new DateTime(2026, 05, 18)
            },
            new Event
            {
                EventId = 2,
                EventTitle = "Informatics Awards Ceremony",
                EventType = "Other",
                EventLocation = "IT Building",
                EventDate = new DateTime(2026, 05, 25)
            }
        };

        public IActionResult Index()
        {
            return View(eventList);
        }

        public IActionResult Create()
        {
            return View();
        }

        // Handles the data when the user clicks the green "Save" button.
        [HttpPost]
        public IActionResult Create(Event newEvent)
        {
            // If there are items in the list, find the highest ID and add 1.
            if (eventList.Count > 0)
            {
                newEvent.EventId = eventList.Max(e => e.EventId) + 1;
            }
            else { newEvent.EventId = 1; } // If the list is completely empty, start the IDs at 1.

            // Add the populated object from our form directly into our static list.
            eventList.Add(newEvent);

            // This reloads the Event List page so they can immediately see their new event in the table.
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int eventId)
        {
            return View();
        }

        // POST: Event/Delete
        [HttpPost]
        public JsonResult Delete(int id)
        {
            // 1. Find the specific event in our static list using the ID passed from jQuery
            var eventToDelete = eventList.FirstOrDefault(e => e.EventId == id);

            // 2. If we found it, remove it from the list
            if (eventToDelete != null)
            {
                eventList.Remove(eventToDelete);

                // Return a JSON success message back to our jQuery script.
                return Json(new { success = true });
            }

            // If something goes wrong, tell jQuery it failed
            return Json(new { success = false });
        }
    }
}
