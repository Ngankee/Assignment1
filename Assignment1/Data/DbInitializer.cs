
using Assignment1.Models;

namespace Assignment1.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Don't add duplicates when restarting the app
            if (context.Events.Any())
            {
                return;
            }

            var events = new List<Event>
            {
                new Event
                {
                    Title = "Career Fair",
                    Description = "Meet employers and explore career opportunities.",
                    Date = new DateTime(2026, 12, 1),
                    Location = "College Gym",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Alex Chen", Email = "alex@example.com" },
                        new Attendee { Name = "Sarah Lee", Email = "sarah@example.com" }
                    }
                },
                new Event
                {
                    Title = "Tech Talk",
                    Description = "A discussion about new technology.",
                    Date = new DateTime(2026, 12, 8),
                    Location = "Auditorium",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "James Wong", Email = "james@example.com" },
                        new Attendee { Name = "Emily Brown", Email = "emily@example.com" }
                    }
                },
                new Event
                {
                    Title = "Hack Night",
                    Description = "An evening of programming and teamwork.",
                    Date = new DateTime(2026, 12, 15),
                    Location = "Library",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Daniel Kim", Email = "daniel@example.com" },
                        new Attendee { Name = "Olivia Smith", Email = "olivia@example.com" }
                    }
                }
            };

            context.Events.AddRange(events);
            context.SaveChanges();
        }
    }
}
