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
    /// Guardrails event response settings.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentGuardrailsSettingsAllOf :  IEquatable<AgenticVirtualAgentGuardrailsSettingsAllOf>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentGuardrailsSettingsAllOf" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentGuardrailsSettingsAllOf() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentGuardrailsSettingsAllOf" /> class.
        /// </summary>
        /// <param name="ViolationThreshold">Number of guardrail violations allowed before the threshold is crossed. (required).</param>
        /// <param name="ViolationThresholdCrossedMessage">Message the virtual agent should return when the guardrail violation threshold is crossed. (required).</param>
        public AgenticVirtualAgentGuardrailsSettingsAllOf(int? ViolationThreshold = null, string ViolationThresholdCrossedMessage = null)
        {
            this.ViolationThreshold = ViolationThreshold;
            this.ViolationThresholdCrossedMessage = ViolationThresholdCrossedMessage;
            
        }
        


        /// <summary>
        /// Number of guardrail violations allowed before the threshold is crossed.
        /// </summary>
        /// <value>Number of guardrail violations allowed before the threshold is crossed.</value>
        [DataMember(Name="violationThreshold", EmitDefaultValue=false)]
        public int? ViolationThreshold { get; set; }



        /// <summary>
        /// Message the virtual agent should return when the guardrail violation threshold is crossed.
        /// </summary>
        /// <value>Message the virtual agent should return when the guardrail violation threshold is crossed.</value>
        [DataMember(Name="violationThresholdCrossedMessage", EmitDefaultValue=false)]
        public string ViolationThresholdCrossedMessage { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentGuardrailsSettingsAllOf {\n");

            sb.Append("  ViolationThreshold: ").Append(ViolationThreshold).Append("\n");
            sb.Append("  ViolationThresholdCrossedMessage: ").Append(ViolationThresholdCrossedMessage).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentGuardrailsSettingsAllOf);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentGuardrailsSettingsAllOf instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentGuardrailsSettingsAllOf to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentGuardrailsSettingsAllOf other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.ViolationThreshold == other.ViolationThreshold ||
                    this.ViolationThreshold != null &&
                    this.ViolationThreshold.Equals(other.ViolationThreshold)
                ) &&
                (
                    this.ViolationThresholdCrossedMessage == other.ViolationThresholdCrossedMessage ||
                    this.ViolationThresholdCrossedMessage != null &&
                    this.ViolationThresholdCrossedMessage.Equals(other.ViolationThresholdCrossedMessage)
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
                if (this.ViolationThreshold != null)
                    hash = hash * 59 + this.ViolationThreshold.GetHashCode();

                if (this.ViolationThresholdCrossedMessage != null)
                    hash = hash * 59 + this.ViolationThresholdCrossedMessage.GetHashCode();

                return hash;
            }
        }
    }

}
