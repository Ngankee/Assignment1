
namespace Assignment1.Models
{
    public class Attendee
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public int EventId { get; set; }
    }
}
