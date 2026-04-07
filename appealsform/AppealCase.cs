// Eli Sjokvist T00692047
// April 7 2026
// COMP 2210-01 Final Project
// Serializable appeal case with handling for AppealCase objects and nullable dates

using System;
using Newtonsoft.Json;

namespace appealsform
{
    // custom JSON converter for nullable DateTime values
    public class NullableDateTimeConverter : JsonConverter<DateTime?>
    {
        public override void WriteJson(JsonWriter writer, DateTime? value, JsonSerializer serializer)
        {
            if (value.HasValue)
                writer.WriteValue(value.Value.ToString("yyyy-MM-dd"));
            else
                writer.WriteNull();
        }

        public override DateTime? ReadJson(JsonReader reader, Type objectType, DateTime? existingValue,
                                           bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null || reader.Value == null)
                return null;

            if (DateTime.TryParseExact(reader.Value.ToString(), "yyyy-MM-dd",
                                       System.Globalization.CultureInfo.InvariantCulture,
                                       System.Globalization.DateTimeStyles.None,
                                       out DateTime dt))
            {
                return dt;
            }

            if (DateTime.TryParse(reader.Value.ToString(), out dt))
                return dt;

            return null;
        }
    }

    [Serializable]
    public class AppealCase
    {
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public string StudentPhone { get; set; }
        public string StudentID { get; set; }
        public string CourseNum { get; set; }
        public string CourseTitle { get; set; }
        public string InstructorName { get; set; }
        public string AppealSummary { get; set; }
        public string Step1Outcome { get; set; }
        public string Step2Name { get; set; }
        public string Step2Outcome { get; set; }
        public string Step3Name { get; set; }     
        public string Step3Outcome { get; set; }  
        public string ResolutionSought { get; set; }
        public string Signature { get; set; }

        public string Semester { get; set; }     
        public string Year { get; set; }         
        public string OLDate { get; set; }     

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        public DateTime? SubmissionDate { get; set; }
        public int Stage { get; set; }

        [JsonIgnore]
        public string FileName { get; set; }
    }
}