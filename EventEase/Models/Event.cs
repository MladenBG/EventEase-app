namespace EventEase.Models
{
    public class Event
    {
        public string Name { get; set; } = string.Empty;   // Default value avoids CS8618
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty; // Default value avoids CS8618
    }
}
