using EventFinder.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestSharp;
using static System.Net.WebRequestMethods;
using Newtonsoft;

namespace EventFinder.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EventbriteController : ControllerBase
    {
       

        [HttpGet("events/test")]
        public async Task<ActionResult<EventResponse>> Test()
        {
            EventResponse events = new EventResponse();
            var client = new RestClient("https://www.eventbriteapi.com/v3/events/search/");
            var request = new RestRequest("", Method.Get);
            request.AddParameter("location.address", "Tuscaloosa");
            request.AddParameter("location.within", "100mi");
            request.AddParameter("expand", "venue");
            request.AddHeader("Authorization", "Bearer IJUQPLEQVD2WC5GR6J");
            var response = client.Execute(request);
            if (response.IsSuccessful)
            {
                events = Newtonsoft.Json.JsonConvert.DeserializeObject<EventResponse>(response.Content);
                
                //return response.Content ?? events;
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode} - {response.ErrorMessage}");
            }
            return events;

        }
    }

}
