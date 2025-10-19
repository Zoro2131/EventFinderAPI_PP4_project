
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EventFinder.Models
{
    public class EventResponse
    {
        public Pagination Pagination { get; set; }
        public List<EventRead> Events { get; set; }
    }

    public class Pagination
    {
        public int Object_Count { get; set; }
        public int Page_Number { get; set; }
        public int Page_Size { get; set; }
        public int Page_Count { get; set; }
        public string Continuation { get; set; }
        public bool Has_More_Items { get; set; }
    }

    // For reading events
    public class EventRead
    {
        public string Id { get; set; }
        public EventText Name { get; set; }
        public EventText Description { get; set; }
        public EventDate Start { get; set; }
        public EventDate End { get; set; }
        public string Url { get; set; }
        public string Vanity_Url { get; set; }
        public DateTime Created { get; set; }
        public DateTime Changed { get; set; }
        public DateTime Published { get; set; }
        public string Status { get; set; }
        public string Currency { get; set; }
    }

    public class EventText
    {
        public string Text { get; set; }
        public string Html { get; set; }
    }

    public class EventDate
    {
        public string Timezone { get; set; }
        public string Utc { get; set; }
        public string? Local { get; set; }
    }


}
