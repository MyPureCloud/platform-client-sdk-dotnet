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
    /// CapabilitiesFlowTypeLimitInfo
    /// </summary>
    [DataContract]
    public partial class CapabilitiesFlowTypeLimitInfo :  IEquatable<CapabilitiesFlowTypeLimitInfo>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesFlowTypeLimitInfo" /> class.
        /// </summary>
        public CapabilitiesFlowTypeLimitInfo()
        {
            
        }
        


        /// <summary>
        /// The maximum number of action executions allowed per flow instance of this type at runtime
        /// </summary>
        /// <value>The maximum number of action executions allowed per flow instance of this type at runtime</value>
        [DataMember(Name="maxActionsPerFlow", EmitDefaultValue=false)]
        public CapabilitiesLimitCondition MaxActionsPerFlow { get; private set; }



        /// <summary>
        /// The maximum number of seconds a flow instance of this type is allowed to run
        /// </summary>
        /// <value>The maximum number of seconds a flow instance of this type is allowed to run</value>
        [DataMember(Name="maxRuntimeDurationInSeconds", EmitDefaultValue=false)]
        public CapabilitiesLimitCondition MaxRuntimeDurationInSeconds { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesFlowTypeLimitInfo {\n");

            sb.Append("  MaxActionsPerFlow: ").Append(MaxActionsPerFlow).Append("\n");
            sb.Append("  MaxRuntimeDurationInSeconds: ").Append(MaxRuntimeDurationInSeconds).Append("\n");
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
            return this.Equals(obj as CapabilitiesFlowTypeLimitInfo);
        }

        /// <summary>
        /// Returns true if CapabilitiesFlowTypeLimitInfo instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesFlowTypeLimitInfo to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesFlowTypeLimitInfo other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.MaxActionsPerFlow == other.MaxActionsPerFlow ||
                    this.MaxActionsPerFlow != null &&
                    this.MaxActionsPerFlow.Equals(other.MaxActionsPerFlow)
                ) &&
                (
                    this.MaxRuntimeDurationInSeconds == other.MaxRuntimeDurationInSeconds ||
                    this.MaxRuntimeDurationInSeconds != null &&
                    this.MaxRuntimeDurationInSeconds.Equals(other.MaxRuntimeDurationInSeconds)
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
                if (this.MaxActionsPerFlow != null)
                    hash = hash * 59 + this.MaxActionsPerFlow.GetHashCode();

                if (this.MaxRuntimeDurationInSeconds != null)
                    hash = hash * 59 + this.MaxRuntimeDurationInSeconds.GetHashCode();

                return hash;
            }
        }
    }

}
