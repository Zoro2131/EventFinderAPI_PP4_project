using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EventFinder.Models
{
    public class EventWrite
    {
        public EventText Name { get; set; }
        public EventText Description { get; set; }
        public EventTime Start { get; set; }
        public EventTime End { get; set; }
        public string Currency { get; set; }
    }

  

    public class EventTime
    {
        [JsonConverter(typeof(NoMillisecondsUtcConverter))]
        public DateTime Utc { get; set; }

        public string Timezone { get; set; }
    }

   

    public class NoMillisecondsUtcConverter : JsonConverter<DateTime>
    {
        private const string Format = "yyyy-MM-ddTHH:mm:ssZ"; // NO milliseconds

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return DateTime.Parse(reader.GetString());
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToUniversalTime().ToString(Format));
        }
    }
}

