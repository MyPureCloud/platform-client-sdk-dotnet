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
    /// AgenticVirtualAgentGuardrailsSettings
    /// AgenticVirtualAgentGuardrailsSettings is a child class of AgenticVirtualAgentEventSettings.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentGuardrailsSettings : AgenticVirtualAgentEventSettings,  IEquatable<AgenticVirtualAgentGuardrailsSettings>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentGuardrailsSettings" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentGuardrailsSettings() {
            this.Type = "Guardrails";
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentGuardrailsSettings" /> class.
        /// </summary>
        /// <param name="Message">Message the virtual agent should return when this event is handled..</param>
        /// <param name="ViolationThreshold">Number of guardrail violations allowed before the threshold is crossed. (required).</param>
        /// <param name="ViolationThresholdCrossedMessage">Message the virtual agent should return when the guardrail violation threshold is crossed. (required).</param>
        public AgenticVirtualAgentGuardrailsSettings(
            string Message = null,
            int? ViolationThreshold = null,
            string ViolationThresholdCrossedMessage = null
        )
        {
            this.Type = "Guardrails";
            this.Message = Message;
            this.ViolationThreshold = ViolationThreshold;
            this.ViolationThresholdCrossedMessage = ViolationThresholdCrossedMessage;
        }
        
        /// <summary>
        /// Event type discriminator.
        /// </summary>
        /// <value>Event type discriminator.</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        [JsonProperty("type")]
        public override string Type { get; set; } = "Guardrails";

        /// <summary>
        /// Message the virtual agent should return when this event is handled.
        /// </summary>
        /// <value>Message the virtual agent should return when this event is handled.</value>
        [DataMember(Name="message", EmitDefaultValue=false)]
        public override string Message { get; set; }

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
            sb.Append("class AgenticVirtualAgentGuardrailsSettings {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Message: ").Append(Message).Append("\n");
            sb.Append("  ViolationThreshold: ").Append(ViolationThreshold).Append("\n");
            sb.Append("  ViolationThresholdCrossedMessage: ").Append(ViolationThresholdCrossedMessage).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }
  
        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public  new string ToJson()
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
            return this.Equals(obj as AgenticVirtualAgentGuardrailsSettings);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentGuardrailsSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentGuardrailsSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentGuardrailsSettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Type == other.Type ||
                    this.Type != null &&
                    this.Type.Equals(other.Type)
                ) &&
                (
                    this.Message == other.Message ||
                    this.Message != null &&
                    this.Message.Equals(other.Message)
                ) &&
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
                if (this.Type != null)
                    hash = hash * 59 + this.Type.GetHashCode();

                if (this.Message != null)
                    hash = hash * 59 + this.Message.GetHashCode();

                if (this.ViolationThreshold != null)
                    hash = hash * 59 + this.ViolationThreshold.GetHashCode();

                if (this.ViolationThresholdCrossedMessage != null)
                    hash = hash * 59 + this.ViolationThresholdCrossedMessage.GetHashCode();

                return hash;
            }
        }
    }

}
