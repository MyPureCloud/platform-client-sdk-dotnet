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
    /// AgenticVirtualAgentEventSettings
    /// AgenticVirtualAgentEventSettings is the parent class of AgenticVirtualAgentEscalationEventSettings, AgenticVirtualAgentGuardrailsSettings, AgenticVirtualAgentUserExitEventSettings, and AgenticVirtualAgentEventSettingsOutdatedSdkVersion.
    /// AgenticVirtualAgentEventSettingsOutdatedSdkVersion is used to prevent deserialization errors - e.g. outdated SDK version: a new child class variant has been added to the AgenticVirtualAgentEventSettings class, in the Platform API (compared to the version of the Platform API used to build this version of the SDK).
    /// </summary>
    [DataContract]
    [JsonConverter(typeof(AgenticVirtualAgentEventSettingsConverter))]
    public abstract partial class AgenticVirtualAgentEventSettings :  IEquatable<AgenticVirtualAgentEventSettings>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentEventSettings" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentEventSettings() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentEventSettings" /> class.
        /// </summary>
        /// <param name="Type">Event type discriminator. (required).</param>
        /// <param name="Message">Message the virtual agent should return when this event is handled..</param>
        public AgenticVirtualAgentEventSettings(string Type = null, string Message = null)
        {
            this.Type = Type;
            this.Message = Message;
            
        }
        
        /// <summary>
        /// Event type discriminator.
        /// </summary>
        /// <value>Event type discriminator.</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        [JsonProperty("type", Required = Required.Always)]
        public abstract string Type { get; set; }

        /// <summary>
        /// Message the virtual agent should return when this event is handled.
        /// </summary>
        /// <value>Message the virtual agent should return when this event is handled.</value>
        [DataMember(Name="message", EmitDefaultValue=false)]
        public abstract string Message { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentEventSettings {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Message: ").Append(Message).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentEventSettings);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentEventSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentEventSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentEventSettings other)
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

                return hash;
            }
        }
    }

    public class AgenticVirtualAgentEventSettingsConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(AgenticVirtualAgentEventSettings);
        }

        public override object ReadJson(
            JsonReader reader,
            Type objectType,
            object existingValue,
            JsonSerializer serializer)
        {
            var jsonObject = JObject.Load(reader);

            var discriminator = jsonObject["type"]?.Value<string>();

            AgenticVirtualAgentEventSettings target;

            switch (discriminator)
            {
                case "Escalation":
                    target = new AgenticVirtualAgentEscalationEventSettings();
                    break;
                case "Guardrails":
                    target = new AgenticVirtualAgentGuardrailsSettings();
                    break;
                case "UserExit":
                    target = new AgenticVirtualAgentUserExitEventSettings();
                    break;
                default:
                    target = new AgenticVirtualAgentEventSettingsOutdatedSdkVersion();
                    break;
            }

            serializer.Populate(jsonObject.CreateReader(), target);

            return target;
        }

        public override void WriteJson(
            JsonWriter writer,
            object value,
            JsonSerializer serializer)
        {
            // We only need this converter for deserialization.
            throw new NotSupportedException();
        }

        public override bool CanWrite => false;
    }

}
