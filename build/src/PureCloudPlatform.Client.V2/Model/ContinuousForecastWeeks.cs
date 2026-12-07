using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using PureCloudPlatform.Client.V2.Client;

namespace PureCloudPlatform.Client.V2.Model
{
    /// <summary>
    /// ContinuousForecastWeeks
    /// </summary>
    [DataContract]
    public partial class ContinuousForecastWeeks :  IEquatable<ContinuousForecastWeeks>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ContinuousForecastWeeks" /> class.
        /// </summary>
        /// <param name="WeekOffset">The week offset from data start date.</param>
        /// <param name="Values">data per interval (daily or quarter hour) for this week. The value could be double or null.</param>
        public ContinuousForecastWeeks(int? WeekOffset = null, List<double?> Values = null)
        {
            this.WeekOffset = WeekOffset;
            this.Values = Values;
            
        }
        


        /// <summary>
        /// The week offset from data start date
        /// </summary>
        /// <value>The week offset from data start date</value>
        [DataMember(Name="weekOffset", EmitDefaultValue=false)]
        public int? WeekOffset { get; set; }



        /// <summary>
        /// data per interval (daily or quarter hour) for this week. The value could be double or null
        /// </summary>
        /// <value>data per interval (daily or quarter hour) for this week. The value could be double or null</value>
        [DataMember(Name="values", EmitDefaultValue=false)]
        public List<double?> Values { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ContinuousForecastWeeks {\n");

            sb.Append("  WeekOffset: ").Append(WeekOffset).Append("\n");
            sb.Append("  Values: ").Append(Values).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }
  
        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public string ToJson()
        {
            return JsonConvert.SerializeObject(this, new JsonSerializerSettings
            {
                MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
                Formatting = Formatting.Indented
            });
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        /// <param name="obj">Object to be compared</param>
        /// <returns>Boolean</returns>
        public override bool Equals(object obj)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            return this.Equals(obj as ContinuousForecastWeeks);
        }

        /// <summary>
        /// Returns true if ContinuousForecastWeeks instances are equal
        /// </summary>
        /// <param name="other">Instance of ContinuousForecastWeeks to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ContinuousForecastWeeks other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.WeekOffset == other.WeekOffset ||
                    this.WeekOffset != null &&
                    this.WeekOffset.Equals(other.WeekOffset)
                ) &&
                (
                    this.Values == other.Values ||
                    this.Values != null &&
                    this.Values.SequenceEqual(other.Values)
                );
        }

        /// <summary>
        /// Gets the hash code
        /// </summary>
        /// <returns>Hash code</returns>
        public override int GetHashCode()
        {
            // credit: http://stackoverflow.com/a/263416/677735
            unchecked // Overflow is fine, just wrap
            {
                int hash = 41;
                // Suitable nullity checks etc, of course :)
                if (this.WeekOffset != null)
                    hash = hash * 59 + this.WeekOffset.GetHashCode();

                if (this.Values != null)
                    hash = hash * 59 + this.Values.GetHashCode();

                return hash;
            }
        }
    }

}
