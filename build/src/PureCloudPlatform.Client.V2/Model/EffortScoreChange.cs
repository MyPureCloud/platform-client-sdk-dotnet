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
    /// Effort score difference between the current and prior windows
    /// </summary>
    [DataContract]
    public partial class EffortScoreChange :  IEquatable<EffortScoreChange>
    {
        /// <summary>
        /// Direction of the effort score change
        /// </summary>
        /// <value>Direction of the effort score change</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum DirectionEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Up for "Up"
            /// </summary>
            [EnumMember(Value = "Up")]
            Up,
            
            /// <summary>
            /// Enum Down for "Down"
            /// </summary>
            [EnumMember(Value = "Down")]
            Down,
            
            /// <summary>
            /// Enum Flat for "Flat"
            /// </summary>
            [EnumMember(Value = "Flat")]
            Flat
        }
        /// <summary>
        /// Direction of the effort score change
        /// </summary>
        /// <value>Direction of the effort score change</value>
        [DataMember(Name="direction", EmitDefaultValue=false)]
        public DirectionEnum? Direction { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="EffortScoreChange" /> class.
        /// </summary>
        /// <param name="Value">Absolute score difference (current effortScore minus prior effortScore).</param>
        /// <param name="Direction">Direction of the effort score change.</param>
        public EffortScoreChange(int? Value = null, DirectionEnum? Direction = null)
        {
            this.Value = Value;
            this.Direction = Direction;
            
        }
        


        /// <summary>
        /// Absolute score difference (current effortScore minus prior effortScore)
        /// </summary>
        /// <value>Absolute score difference (current effortScore minus prior effortScore)</value>
        [DataMember(Name="value", EmitDefaultValue=false)]
        public int? Value { get; set; }




        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EffortScoreChange {\n");

            sb.Append("  Value: ").Append(Value).Append("\n");
            sb.Append("  Direction: ").Append(Direction).Append("\n");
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
            return this.Equals(obj as EffortScoreChange);
        }

        /// <summary>
        /// Returns true if EffortScoreChange instances are equal
        /// </summary>
        /// <param name="other">Instance of EffortScoreChange to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EffortScoreChange other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Value == other.Value ||
                    this.Value != null &&
                    this.Value.Equals(other.Value)
                ) &&
                (
                    this.Direction == other.Direction ||
                    this.Direction != null &&
                    this.Direction.Equals(other.Direction)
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
                if (this.Value != null)
                    hash = hash * 59 + this.Value.GetHashCode();

                if (this.Direction != null)
                    hash = hash * 59 + this.Direction.GetHashCode();

                return hash;
            }
        }
    }

}
