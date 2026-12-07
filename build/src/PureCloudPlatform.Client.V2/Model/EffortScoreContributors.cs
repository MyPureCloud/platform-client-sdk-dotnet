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
    /// Effort driver contribution percentages that sum to 100
    /// </summary>
    [DataContract]
    public partial class EffortScoreContributors :  IEquatable<EffortScoreContributors>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EffortScoreContributors" /> class.
        /// </summary>
        /// <param name="ElapsedTime">Percentage contribution of elapsed time to effort.</param>
        /// <param name="WaitTime">Percentage contribution of wait time to effort.</param>
        /// <param name="WastedEffort">Percentage contribution of wasted effort.</param>
        /// <param name="SwitchTransfers">Percentage contribution of switches and transfers to effort.</param>
        public EffortScoreContributors(double? ElapsedTime = null, double? WaitTime = null, double? WastedEffort = null, double? SwitchTransfers = null)
        {
            this.ElapsedTime = ElapsedTime;
            this.WaitTime = WaitTime;
            this.WastedEffort = WastedEffort;
            this.SwitchTransfers = SwitchTransfers;
            
        }
        


        /// <summary>
        /// Percentage contribution of elapsed time to effort
        /// </summary>
        /// <value>Percentage contribution of elapsed time to effort</value>
        [DataMember(Name="elapsedTime", EmitDefaultValue=false)]
        public double? ElapsedTime { get; set; }



        /// <summary>
        /// Percentage contribution of wait time to effort
        /// </summary>
        /// <value>Percentage contribution of wait time to effort</value>
        [DataMember(Name="waitTime", EmitDefaultValue=false)]
        public double? WaitTime { get; set; }



        /// <summary>
        /// Percentage contribution of wasted effort
        /// </summary>
        /// <value>Percentage contribution of wasted effort</value>
        [DataMember(Name="wastedEffort", EmitDefaultValue=false)]
        public double? WastedEffort { get; set; }



        /// <summary>
        /// Percentage contribution of switches and transfers to effort
        /// </summary>
        /// <value>Percentage contribution of switches and transfers to effort</value>
        [DataMember(Name="switchTransfers", EmitDefaultValue=false)]
        public double? SwitchTransfers { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EffortScoreContributors {\n");

            sb.Append("  ElapsedTime: ").Append(ElapsedTime).Append("\n");
            sb.Append("  WaitTime: ").Append(WaitTime).Append("\n");
            sb.Append("  WastedEffort: ").Append(WastedEffort).Append("\n");
            sb.Append("  SwitchTransfers: ").Append(SwitchTransfers).Append("\n");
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
            return this.Equals(obj as EffortScoreContributors);
        }

        /// <summary>
        /// Returns true if EffortScoreContributors instances are equal
        /// </summary>
        /// <param name="other">Instance of EffortScoreContributors to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EffortScoreContributors other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.ElapsedTime == other.ElapsedTime ||
                    this.ElapsedTime != null &&
                    this.ElapsedTime.Equals(other.ElapsedTime)
                ) &&
                (
                    this.WaitTime == other.WaitTime ||
                    this.WaitTime != null &&
                    this.WaitTime.Equals(other.WaitTime)
                ) &&
                (
                    this.WastedEffort == other.WastedEffort ||
                    this.WastedEffort != null &&
                    this.WastedEffort.Equals(other.WastedEffort)
                ) &&
                (
                    this.SwitchTransfers == other.SwitchTransfers ||
                    this.SwitchTransfers != null &&
                    this.SwitchTransfers.Equals(other.SwitchTransfers)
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
                if (this.ElapsedTime != null)
                    hash = hash * 59 + this.ElapsedTime.GetHashCode();

                if (this.WaitTime != null)
                    hash = hash * 59 + this.WaitTime.GetHashCode();

                if (this.WastedEffort != null)
                    hash = hash * 59 + this.WastedEffort.GetHashCode();

                if (this.SwitchTransfers != null)
                    hash = hash * 59 + this.SwitchTransfers.GetHashCode();

                return hash;
            }
        }
    }

}
