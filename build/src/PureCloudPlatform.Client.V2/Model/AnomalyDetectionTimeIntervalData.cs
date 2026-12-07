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
    /// AnomalyDetectionTimeIntervalData
    /// </summary>
    [DataContract]
    public partial class AnomalyDetectionTimeIntervalData :  IEquatable<AnomalyDetectionTimeIntervalData>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionTimeIntervalData" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyDetectionTimeIntervalData() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionTimeIntervalData" /> class.
        /// </summary>
        /// <param name="DateIntervalStart">Start time of the interval, in ISO-8601 format (required).</param>
        /// <param name="DateIntervalEnd">End time of the interval, in ISO-8601 format (required).</param>
        /// <param name="ExpectedValue">Expected value for this time interval (required).</param>
        /// <param name="LowerBound">Lower bound of the forecasted range (required).</param>
        /// <param name="UpperBound">Upper bound of the forecasted range (required).</param>
        public AnomalyDetectionTimeIntervalData(DateTime? DateIntervalStart = null, DateTime? DateIntervalEnd = null, double? ExpectedValue = null, double? LowerBound = null, double? UpperBound = null)
        {
            this.DateIntervalStart = DateIntervalStart;
            this.DateIntervalEnd = DateIntervalEnd;
            this.ExpectedValue = ExpectedValue;
            this.LowerBound = LowerBound;
            this.UpperBound = UpperBound;
            
        }
        


        /// <summary>
        /// Start time of the interval, in ISO-8601 format
        /// </summary>
        /// <value>Start time of the interval, in ISO-8601 format</value>
        [DataMember(Name="dateIntervalStart", EmitDefaultValue=false)]
        public DateTime? DateIntervalStart { get; set; }



        /// <summary>
        /// End time of the interval, in ISO-8601 format
        /// </summary>
        /// <value>End time of the interval, in ISO-8601 format</value>
        [DataMember(Name="dateIntervalEnd", EmitDefaultValue=false)]
        public DateTime? DateIntervalEnd { get; set; }



        /// <summary>
        /// Expected value for this time interval
        /// </summary>
        /// <value>Expected value for this time interval</value>
        [DataMember(Name="expectedValue", EmitDefaultValue=false)]
        public double? ExpectedValue { get; set; }



        /// <summary>
        /// Lower bound of the forecasted range
        /// </summary>
        /// <value>Lower bound of the forecasted range</value>
        [DataMember(Name="lowerBound", EmitDefaultValue=false)]
        public double? LowerBound { get; set; }



        /// <summary>
        /// Upper bound of the forecasted range
        /// </summary>
        /// <value>Upper bound of the forecasted range</value>
        [DataMember(Name="upperBound", EmitDefaultValue=false)]
        public double? UpperBound { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalyDetectionTimeIntervalData {\n");

            sb.Append("  DateIntervalStart: ").Append(DateIntervalStart).Append("\n");
            sb.Append("  DateIntervalEnd: ").Append(DateIntervalEnd).Append("\n");
            sb.Append("  ExpectedValue: ").Append(ExpectedValue).Append("\n");
            sb.Append("  LowerBound: ").Append(LowerBound).Append("\n");
            sb.Append("  UpperBound: ").Append(UpperBound).Append("\n");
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
            return this.Equals(obj as AnomalyDetectionTimeIntervalData);
        }

        /// <summary>
        /// Returns true if AnomalyDetectionTimeIntervalData instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyDetectionTimeIntervalData to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyDetectionTimeIntervalData other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.DateIntervalStart == other.DateIntervalStart ||
                    this.DateIntervalStart != null &&
                    this.DateIntervalStart.Equals(other.DateIntervalStart)
                ) &&
                (
                    this.DateIntervalEnd == other.DateIntervalEnd ||
                    this.DateIntervalEnd != null &&
                    this.DateIntervalEnd.Equals(other.DateIntervalEnd)
                ) &&
                (
                    this.ExpectedValue == other.ExpectedValue ||
                    this.ExpectedValue != null &&
                    this.ExpectedValue.Equals(other.ExpectedValue)
                ) &&
                (
                    this.LowerBound == other.LowerBound ||
                    this.LowerBound != null &&
                    this.LowerBound.Equals(other.LowerBound)
                ) &&
                (
                    this.UpperBound == other.UpperBound ||
                    this.UpperBound != null &&
                    this.UpperBound.Equals(other.UpperBound)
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
                if (this.DateIntervalStart != null)
                    hash = hash * 59 + this.DateIntervalStart.GetHashCode();

                if (this.DateIntervalEnd != null)
                    hash = hash * 59 + this.DateIntervalEnd.GetHashCode();

                if (this.ExpectedValue != null)
                    hash = hash * 59 + this.ExpectedValue.GetHashCode();

                if (this.LowerBound != null)
                    hash = hash * 59 + this.LowerBound.GetHashCode();

                if (this.UpperBound != null)
                    hash = hash * 59 + this.UpperBound.GetHashCode();

                return hash;
            }
        }
    }

}
