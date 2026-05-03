namespace EventEase.Services
{
    public class UserSession
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public List<string> RegisteredEvents { get; set; } = new();

        public void RegisterEvent(string eventName)
        {
            if (!string.IsNullOrWhiteSpace(eventName) && !RegisteredEvents.Contains(eventName))
            {
                RegisteredEvents.Add(eventName);
            }
        }

        public bool IsRegistered(string eventName) => RegisteredEvents.Contains(eventName);
    }
}

