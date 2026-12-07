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
    /// Per-day effort score trends for the filtered window with dates and score aligned by position
    /// </summary>
    [DataContract]
    public partial class EffortScoreTrends :  IEquatable<EffortScoreTrends>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EffortScoreTrends" /> class.
        /// </summary>
        /// <param name="Dates">Dates for each day in the filtered window.</param>
        /// <param name="Score">Per-day average effort score.</param>
        public EffortScoreTrends(List<String> Dates = null, List<int?> Score = null)
        {
            this.Dates = Dates;
            this.Score = Score;
            
        }
        


        /// <summary>
        /// Dates for each day in the filtered window
        /// </summary>
        /// <value>Dates for each day in the filtered window</value>
        [DataMember(Name="dates", EmitDefaultValue=false)]
        public List<String> Dates { get; set; }



        /// <summary>
        /// Per-day average effort score
        /// </summary>
        /// <value>Per-day average effort score</value>
        [DataMember(Name="score", EmitDefaultValue=false)]
        public List<int?> Score { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EffortScoreTrends {\n");

            sb.Append("  Dates: ").Append(Dates).Append("\n");
            sb.Append("  Score: ").Append(Score).Append("\n");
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
            return this.Equals(obj as EffortScoreTrends);
        }

        /// <summary>
        /// Returns true if EffortScoreTrends instances are equal
        /// </summary>
        /// <param name="other">Instance of EffortScoreTrends to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EffortScoreTrends other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Dates == other.Dates ||
                    this.Dates != null &&
                    this.Dates.SequenceEqual(other.Dates)
                ) &&
                (
                    this.Score == other.Score ||
                    this.Score != null &&
                    this.Score.SequenceEqual(other.Score)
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
                if (this.Dates != null)
                    hash = hash * 59 + this.Dates.GetHashCode();

                if (this.Score != null)
                    hash = hash * 59 + this.Score.GetHashCode();

                return hash;
            }
        }
    }

}
