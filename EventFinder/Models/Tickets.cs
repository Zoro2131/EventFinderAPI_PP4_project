using System.Text.Json.Serialization;

namespace EventFinder.Models
{

    public class Ticket
    {
        [JsonPropertyName("ticket_class")]
        public TicketClass TicketClass { get; set; }
    }

    public class TicketClass
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("quantity_total")]
        public int QuantityTotal { get; set; }

        [JsonPropertyName("free")]
        public bool Free { get; set; }
    }

}

