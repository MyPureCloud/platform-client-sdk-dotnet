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
    /// AnomalySummarySettings
    /// </summary>
    [DataContract]
    public partial class AnomalySummarySettings :  IEquatable<AnomalySummarySettings>
    {
        /// <summary>
        /// The granularity used for grouping anomaly counts into time windows
        /// </summary>
        /// <value>The granularity used for grouping anomaly counts into time windows</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum GranularityEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Halfhour for "HalfHour"
            /// </summary>
            [EnumMember(Value = "HalfHour")]
            Halfhour,
            
            /// <summary>
            /// Enum Day for "Day"
            /// </summary>
            [EnumMember(Value = "Day")]
            Day,
            
            /// <summary>
            /// Enum Week for "Week"
            /// </summary>
            [EnumMember(Value = "Week")]
            Week
        }
        /// <summary>
        /// The granularity used for grouping anomaly counts into time windows
        /// </summary>
        /// <value>The granularity used for grouping anomaly counts into time windows</value>
        [DataMember(Name="granularity", EmitDefaultValue=false)]
        public GranularityEnum? Granularity { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalySummarySettings" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalySummarySettings() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalySummarySettings" /> class.
        /// </summary>
        /// <param name="Granularity">The granularity used for grouping anomaly counts into time windows (required).</param>
        public AnomalySummarySettings(GranularityEnum? Granularity = null)
        {
            this.Granularity = Granularity;
            
        }
        



        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalySummarySettings {\n");

            sb.Append("  Granularity: ").Append(Granularity).Append("\n");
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
            return this.Equals(obj as AnomalySummarySettings);
        }

        /// <summary>
        /// Returns true if AnomalySummarySettings instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalySummarySettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalySummarySettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Granularity == other.Granularity ||
                    this.Granularity != null &&
                    this.Granularity.Equals(other.Granularity)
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
                if (this.Granularity != null)
                    hash = hash * 59 + this.Granularity.GetHashCode();

                return hash;
            }
        }
    }

}
