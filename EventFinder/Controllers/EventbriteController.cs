using EventFinder.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestSharp;
using static System.Net.WebRequestMethods;
using Newtonsoft;
using System.Text.Json;

namespace EventFinder.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EventbriteController : ControllerBase
    {


        //[HttpGet("events/test")]
        //public async Task<ActionResult<EventResponse>> Test()
        //{
        //    EventResponse events = new EventResponse();
        //    var client = new RestClient("https://www.eventbriteapi.com/v3/events/search/");
        //    var request = new RestRequest("", Method.Get);
        //    request.AddParameter("location.address", "Tuscaloosa");
        //    request.AddParameter("location.within", "100mi");
        //    request.AddParameter("expand", "venue");
        //    request.AddHeader("Authorization", "Bearer IJUQPLEQVD2WC5GR6J");
        //    var response = client.Execute(request);
        //    if (response.IsSuccessful)
        //    {
        //        events = Newtonsoft.Json.JsonConvert.DeserializeObject<EventResponse>(response.Content);

        //        //return response.Content ?? events;
        //    }
        //    else
        //    {
        //        Console.WriteLine($"Error: {response.StatusCode} - {response.ErrorMessage}");
        //    }
        //    return events;

        //}

        private readonly string _token = "SXWTVZ6D3B6FCUBLBEMP";
        private readonly string _orgId = "2915903592071"; //my organization ID

        // ✅ GET events (search)
        [HttpGet("events/myorg")]
        public async Task<ActionResult> GetMyOrgEvents()
        {
            var client = new RestClient($"https://www.eventbriteapi.com/v3/organizations/{_orgId}/events/");
            var request = new RestRequest("", Method.Get);

            request.AddHeader("Authorization", $"Bearer {_token}");
            request.AddParameter("expand", "venue"); // Optional: include venue details

            var response = await client.ExecuteAsync(request);

            if (response.IsSuccessful)
                return Ok(response.Content);

            return StatusCode((int)response.StatusCode, response.ErrorMessage ?? response.Content);
        }

        // ✅ POST (create event)
        [HttpPost("events/create")]
        public async Task<ActionResult> CreateEvent([FromBody] EventWrite newEvent)
        {
            // Validate required fields
            if (newEvent == null ||
                newEvent.Name == null || string.IsNullOrWhiteSpace(newEvent.Name.Html) ||
                newEvent.Description == null || string.IsNullOrWhiteSpace(newEvent.Description.Html) ||
                newEvent.Start == null || newEvent.End == null ||
                string.IsNullOrWhiteSpace(newEvent.Start.Timezone) ||
                string.IsNullOrWhiteSpace(newEvent.End.Timezone) ||
                string.IsNullOrWhiteSpace(newEvent.Currency))
            {
                return BadRequest("Missing required event fields.");
            }

            // Build payload with correctly formatted UTC strings
            var payload = new
            {
                @event = new
                {
                    name = new { html = newEvent.Name.Html },
                    description = new { html = newEvent.Description.Html },
                    start = new
                    {
                        timezone = newEvent.Start.Timezone,
                        utc = DateTime.SpecifyKind(newEvent.Start.Utc, DateTimeKind.Utc)
                           .ToString("yyyy-MM-ddTHH:mm:ssZ")
                    },
                    end = new
                    {
                        timezone = newEvent.End.Timezone,
                        utc = DateTime.SpecifyKind(newEvent.End.Utc, DateTimeKind.Utc)
                           .ToString("yyyy-MM-ddTHH:mm:ssZ")
                    },
                    currency = newEvent.Currency.ToUpper()
                }
            };

            // 🔹 Serialize to JSON and print for debugging
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(payload, Newtonsoft.Json.Formatting.Indented);
            Console.WriteLine(json);


            var client = new RestClient($"https://www.eventbriteapi.com/v3/organizations/{_orgId}/events/");
            var request = new RestRequest("", Method.Post);

            request.AddHeader("Authorization", $"Bearer {_token}");
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(payload);

            var response = await client.ExecuteAsync(request);

            //this log checks for pass or fail from eventbrite
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Response: {response.Content}");

            if (response.IsSuccessful)
                return Ok(response.Content);

            return StatusCode((int)response.StatusCode, response.ErrorMessage ?? response.Content);
        }



        // ✅ PUT (update existing event)
        [HttpPut("events/{eventId}")]
        public async Task<ActionResult> UpdateEvent(string eventId, [FromBody] EventWrite updatedEvent)
        {
            var client = new RestClient($"https://www.eventbriteapi.com/v3/events/{eventId}/");
            var request = new RestRequest("", Method.Post); // Eventbrite uses POST for updates

            request.AddHeader("Authorization", $"Bearer {_token}");
            request.AddHeader("Content-Type", "application/json");

            var payload = new
            {
                @event = new
                {
                    name = new { html = updatedEvent.Name.Html },
                    description = new { html = updatedEvent.Description.Html },
                    start = new { timezone = updatedEvent.Start.Timezone, utc = updatedEvent.Start.Utc },
                    end = new { timezone = updatedEvent.End.Timezone, utc = updatedEvent.End.Utc },
                    currency = updatedEvent.Currency
                }
            };

            request.AddJsonBody(payload);

            var response = await client.ExecuteAsync(request);

            if (response.IsSuccessful)
                return Ok(response.Content);

            return StatusCode((int)response.StatusCode, response.ErrorMessage ?? response.Content);
        }

        // ✅ DELETE (cancel event)
        [HttpDelete("events/{eventId}")]
        public async Task<ActionResult> DeleteEvent(string eventId)
        {
            var client = new RestClient($"https://www.eventbriteapi.com/v3/events/{eventId}/cancel/");
            var request = new RestRequest("", Method.Post); // Cancel is POST, not DELETE

            request.AddHeader("Authorization", $"Bearer {_token}");
            request.AddHeader("Content-Type", "application/json");

            var response = await client.ExecuteAsync(request);

            if (response.IsSuccessful)
                return Ok("Event cancelled successfully.");

            return StatusCode((int)response.StatusCode, response.ErrorMessage ?? response.Content);
        }

    }

}
