using EventFinder.Models;
using System.Text.Json.Serialization;

public class EventInjection
{
    [JsonPropertyName("event")]
    public EventWrite events { get; set; }
    public Ticket ticket { get; set; }
}
