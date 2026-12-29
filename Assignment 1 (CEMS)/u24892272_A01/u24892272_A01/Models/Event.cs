namespace u24892272_A01.Models
{
    // This is my Event model (I added required tags for the properties so they can't be null when exiting the contructor method)
    public class Event
    {
        public int EventId { get; set; }
        public required string EventTitle { get; set; }
        public required string EventType { get; set; }
        public required string EventLocation { get; set; }
        public DateTime EventDate { get; set; }

    }
}
