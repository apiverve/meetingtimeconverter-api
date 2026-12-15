using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.MeetingTimeConverter
{
    /// <summary>
    /// Query options for the Meeting Time Converter API
    /// </summary>
    public class MeetingTimeConverterQueryOptions
    {
        /// <summary>
        /// Time in HH:MM or HH:MM:SS format (24-hour)
        /// </summary>
        [JsonProperty("time")]
        public string Time { get; set; }

        /// <summary>
        /// Source timezone: an IANA name (America/New_York), a common abbreviation (EST, PDT, BST, CET, CEST, IST, JST, KST, SGT, HKT, AEST, AEDT, NZST and others, always DST-aware) or a UTC/GMT offset such as UTC+05:30
        /// </summary>
        [JsonProperty("fromTimezone")]
        public string FromTimezone { get; set; }

        /// <summary>
        /// Target timezone, in the same forms as fromTimezone
        /// </summary>
        [JsonProperty("toTimezone")]
        public string ToTimezone { get; set; }

        /// <summary>
        /// Optional date in YYYY-MM-DD format (defaults to today)
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }
    }
}
