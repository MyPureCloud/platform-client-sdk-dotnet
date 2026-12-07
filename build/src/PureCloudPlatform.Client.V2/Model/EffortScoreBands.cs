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
    /// Effort score band boundaries for the org
    /// </summary>
    [DataContract]
    public partial class EffortScoreBands :  IEquatable<EffortScoreBands>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EffortScoreBands" /> class.
        /// </summary>
        /// <param name="Min">Lower bound of the score range (inclusive), starts the veryLow band.</param>
        /// <param name="VeryLow">Upper bound of the veryLow band (inclusive).</param>
        /// <param name="Low">Upper bound of the low band (inclusive).</param>
        /// <param name="High">Upper bound of the high band (inclusive).</param>
        /// <param name="VeryHigh">Upper bound of the veryHigh band (inclusive).</param>
        public EffortScoreBands(double? Min = null, double? VeryLow = null, double? Low = null, double? High = null, double? VeryHigh = null)
        {
            this.Min = Min;
            this.VeryLow = VeryLow;
            this.Low = Low;
            this.High = High;
            this.VeryHigh = VeryHigh;
            
        }
        


        /// <summary>
        /// Lower bound of the score range (inclusive), starts the veryLow band
        /// </summary>
        /// <value>Lower bound of the score range (inclusive), starts the veryLow band</value>
        [DataMember(Name="min", EmitDefaultValue=false)]
        public double? Min { get; set; }



        /// <summary>
        /// Upper bound of the veryLow band (inclusive)
        /// </summary>
        /// <value>Upper bound of the veryLow band (inclusive)</value>
        [DataMember(Name="veryLow", EmitDefaultValue=false)]
        public double? VeryLow { get; set; }



        /// <summary>
        /// Upper bound of the low band (inclusive)
        /// </summary>
        /// <value>Upper bound of the low band (inclusive)</value>
        [DataMember(Name="low", EmitDefaultValue=false)]
        public double? Low { get; set; }



        /// <summary>
        /// Upper bound of the high band (inclusive)
        /// </summary>
        /// <value>Upper bound of the high band (inclusive)</value>
        [DataMember(Name="high", EmitDefaultValue=false)]
        public double? High { get; set; }



        /// <summary>
        /// Upper bound of the veryHigh band (inclusive)
        /// </summary>
        /// <value>Upper bound of the veryHigh band (inclusive)</value>
        [DataMember(Name="veryHigh", EmitDefaultValue=false)]
        public double? VeryHigh { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EffortScoreBands {\n");

            sb.Append("  Min: ").Append(Min).Append("\n");
            sb.Append("  VeryLow: ").Append(VeryLow).Append("\n");
            sb.Append("  Low: ").Append(Low).Append("\n");
            sb.Append("  High: ").Append(High).Append("\n");
            sb.Append("  VeryHigh: ").Append(VeryHigh).Append("\n");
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
            return this.Equals(obj as EffortScoreBands);
        }

        /// <summary>
        /// Returns true if EffortScoreBands instances are equal
        /// </summary>
        /// <param name="other">Instance of EffortScoreBands to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EffortScoreBands other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Min == other.Min ||
                    this.Min != null &&
                    this.Min.Equals(other.Min)
                ) &&
                (
                    this.VeryLow == other.VeryLow ||
                    this.VeryLow != null &&
                    this.VeryLow.Equals(other.VeryLow)
                ) &&
                (
                    this.Low == other.Low ||
                    this.Low != null &&
                    this.Low.Equals(other.Low)
                ) &&
                (
                    this.High == other.High ||
                    this.High != null &&
                    this.High.Equals(other.High)
                ) &&
                (
                    this.VeryHigh == other.VeryHigh ||
                    this.VeryHigh != null &&
                    this.VeryHigh.Equals(other.VeryHigh)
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
                if (this.Min != null)
                    hash = hash * 59 + this.Min.GetHashCode();

                if (this.VeryLow != null)
                    hash = hash * 59 + this.VeryLow.GetHashCode();

                if (this.Low != null)
                    hash = hash * 59 + this.Low.GetHashCode();

                if (this.High != null)
                    hash = hash * 59 + this.High.GetHashCode();

                if (this.VeryHigh != null)
                    hash = hash * 59 + this.VeryHigh.GetHashCode();

                return hash;
            }
        }
    }

}
