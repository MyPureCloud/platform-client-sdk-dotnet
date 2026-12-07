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
    /// Definition of a virtual agent version.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentVersionDefinition :  IEquatable<AgenticVirtualAgentVersionDefinition>
    {
        /// <summary>
        /// The model powering the virtual agent version. Where a new model version is available, the Preview value can be used to opt into using it for your virtual agent. Note: Preview model versions will over time become the Stable version used.
        /// </summary>
        /// <value>The model powering the virtual agent version. Where a new model version is available, the Preview value can be used to opt into using it for your virtual agent. Note: Preview model versions will over time become the Stable version used.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum ModelEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Stable for "Stable"
            /// </summary>
            [EnumMember(Value = "Stable")]
            Stable,
            
            /// <summary>
            /// Enum Preview for "Preview"
            /// </summary>
            [EnumMember(Value = "Preview")]
            Preview
        }
        /// <summary>
        /// The model powering the virtual agent version. Where a new model version is available, the Preview value can be used to opt into using it for your virtual agent. Note: Preview model versions will over time become the Stable version used.
        /// </summary>
        /// <value>The model powering the virtual agent version. Where a new model version is available, the Preview value can be used to opt into using it for your virtual agent. Note: Preview model versions will over time become the Stable version used.</value>
        [DataMember(Name="model", EmitDefaultValue=false)]
        public ModelEnum? Model { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentVersionDefinition" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentVersionDefinition() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentVersionDefinition" /> class.
        /// </summary>
        /// <param name="Role">A brief description of the virtual agent&#39;s high-level capabilities. Specific policies go in the instructions field. (required).</param>
        /// <param name="Instructions">List of instructions, rules, or guidelines the virtual agent must always follow. (required).</param>
        /// <param name="Guardrails">Custom guardrail rules used to detect and block matching user behavior..</param>
        /// <param name="Tools">Tools available to the virtual agent. Each tool is a single action the virtual agent can take, and the virtual agent can call multiple tools in a single turn before responding to the user. AgenticVirtualAgentTool is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentDataActionTool (type: DataAction), AgenticVirtualAgentExternalA2AServerTool (type: ExternalA2AServer), AgenticVirtualAgentKnowledgeBaseTool (type: KnowledgeBase), AgenticVirtualAgentKnowledgeSettingTool (type: KnowledgeSetting), AgenticVirtualAgentMcpTool (type: MCP) or AgenticVirtualAgentToolOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentToolOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK)..</param>
        /// <param name="Types">Types the virtual agent can use for tool inputs, return types, and errors..</param>
        /// <param name="Events">Event settings for the virtual agent. Guardrails events configure generated guardrail behavior. AgenticVirtualAgentEventSettings is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentEscalationEventSettings (type: Escalation), AgenticVirtualAgentGuardrailsSettings (type: Guardrails), AgenticVirtualAgentUserExitEventSettings (type: UserExit) or AgenticVirtualAgentEventSettingsOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentEventSettingsOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK)..</param>
        /// <param name="Settings">Additional settings for the virtual agent version..</param>
        /// <param name="Model">The model powering the virtual agent version. Where a new model version is available, the Preview value can be used to opt into using it for your virtual agent. Note: Preview model versions will over time become the Stable version used..</param>
        public AgenticVirtualAgentVersionDefinition(string Role = null, List<string> Instructions = null, AgenticVirtualAgentGuardrails Guardrails = null, List<AgenticVirtualAgentTool> Tools = null, List<AgenticVirtualAgentTypeDefinition> Types = null, List<AgenticVirtualAgentEventSettings> Events = null, AgenticVirtualAgentVersionSettings Settings = null, ModelEnum? Model = null)
        {
            this.Role = Role;
            this.Instructions = Instructions;
            this.Guardrails = Guardrails;
            this.Tools = Tools;
            this.Types = Types;
            this.Events = Events;
            this.Settings = Settings;
            this.Model = Model;
            
        }
        


        /// <summary>
        /// A brief description of the virtual agent&#39;s high-level capabilities. Specific policies go in the instructions field.
        /// </summary>
        /// <value>A brief description of the virtual agent&#39;s high-level capabilities. Specific policies go in the instructions field.</value>
        [DataMember(Name="role", EmitDefaultValue=false)]
        public string Role { get; set; }



        /// <summary>
        /// List of instructions, rules, or guidelines the virtual agent must always follow.
        /// </summary>
        /// <value>List of instructions, rules, or guidelines the virtual agent must always follow.</value>
        [DataMember(Name="instructions", EmitDefaultValue=false)]
        public List<string> Instructions { get; set; }



        /// <summary>
        /// Custom guardrail rules used to detect and block matching user behavior.
        /// </summary>
        /// <value>Custom guardrail rules used to detect and block matching user behavior.</value>
        [DataMember(Name="guardrails", EmitDefaultValue=false)]
        public AgenticVirtualAgentGuardrails Guardrails { get; set; }



        /// <summary>
        /// Tools available to the virtual agent. Each tool is a single action the virtual agent can take, and the virtual agent can call multiple tools in a single turn before responding to the user. AgenticVirtualAgentTool is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentDataActionTool (type: DataAction), AgenticVirtualAgentExternalA2AServerTool (type: ExternalA2AServer), AgenticVirtualAgentKnowledgeBaseTool (type: KnowledgeBase), AgenticVirtualAgentKnowledgeSettingTool (type: KnowledgeSetting), AgenticVirtualAgentMcpTool (type: MCP) or AgenticVirtualAgentToolOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentToolOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).
        /// </summary>
        /// <value>Tools available to the virtual agent. Each tool is a single action the virtual agent can take, and the virtual agent can call multiple tools in a single turn before responding to the user. AgenticVirtualAgentTool is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentDataActionTool (type: DataAction), AgenticVirtualAgentExternalA2AServerTool (type: ExternalA2AServer), AgenticVirtualAgentKnowledgeBaseTool (type: KnowledgeBase), AgenticVirtualAgentKnowledgeSettingTool (type: KnowledgeSetting), AgenticVirtualAgentMcpTool (type: MCP) or AgenticVirtualAgentToolOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentToolOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).</value>
        [DataMember(Name="tools", EmitDefaultValue=false)]
        public List<AgenticVirtualAgentTool> Tools { get; set; }



        /// <summary>
        /// Types the virtual agent can use for tool inputs, return types, and errors.
        /// </summary>
        /// <value>Types the virtual agent can use for tool inputs, return types, and errors.</value>
        [DataMember(Name="types", EmitDefaultValue=false)]
        public List<AgenticVirtualAgentTypeDefinition> Types { get; set; }



        /// <summary>
        /// Event settings for the virtual agent. Guardrails events configure generated guardrail behavior. AgenticVirtualAgentEventSettings is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentEscalationEventSettings (type: Escalation), AgenticVirtualAgentGuardrailsSettings (type: Guardrails), AgenticVirtualAgentUserExitEventSettings (type: UserExit) or AgenticVirtualAgentEventSettingsOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentEventSettingsOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).
        /// </summary>
        /// <value>Event settings for the virtual agent. Guardrails events configure generated guardrail behavior. AgenticVirtualAgentEventSettings is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentEscalationEventSettings (type: Escalation), AgenticVirtualAgentGuardrailsSettings (type: Guardrails), AgenticVirtualAgentUserExitEventSettings (type: UserExit) or AgenticVirtualAgentEventSettingsOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentEventSettingsOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).</value>
        [DataMember(Name="events", EmitDefaultValue=false)]
        public List<AgenticVirtualAgentEventSettings> Events { get; set; }



        /// <summary>
        /// Additional settings for the virtual agent version.
        /// </summary>
        /// <value>Additional settings for the virtual agent version.</value>
        [DataMember(Name="settings", EmitDefaultValue=false)]
        public AgenticVirtualAgentVersionSettings Settings { get; set; }




        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentVersionDefinition {\n");

            sb.Append("  Role: ").Append(Role).Append("\n");
            sb.Append("  Instructions: ").Append(Instructions).Append("\n");
            sb.Append("  Guardrails: ").Append(Guardrails).Append("\n");
            sb.Append("  Tools: ").Append(Tools).Append("\n");
            sb.Append("  Types: ").Append(Types).Append("\n");
            sb.Append("  Events: ").Append(Events).Append("\n");
            sb.Append("  Settings: ").Append(Settings).Append("\n");
            sb.Append("  Model: ").Append(Model).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentVersionDefinition);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentVersionDefinition instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentVersionDefinition to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentVersionDefinition other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Role == other.Role ||
                    this.Role != null &&
                    this.Role.Equals(other.Role)
                ) &&
                (
                    this.Instructions == other.Instructions ||
                    this.Instructions != null &&
                    this.Instructions.SequenceEqual(other.Instructions)
                ) &&
                (
                    this.Guardrails == other.Guardrails ||
                    this.Guardrails != null &&
                    this.Guardrails.Equals(other.Guardrails)
                ) &&
                (
                    this.Tools == other.Tools ||
                    this.Tools != null &&
                    this.Tools.SequenceEqual(other.Tools)
                ) &&
                (
                    this.Types == other.Types ||
                    this.Types != null &&
                    this.Types.SequenceEqual(other.Types)
                ) &&
                (
                    this.Events == other.Events ||
                    this.Events != null &&
                    this.Events.SequenceEqual(other.Events)
                ) &&
                (
                    this.Settings == other.Settings ||
                    this.Settings != null &&
                    this.Settings.Equals(other.Settings)
                ) &&
                (
                    this.Model == other.Model ||
                    this.Model != null &&
                    this.Model.Equals(other.Model)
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
                if (this.Role != null)
                    hash = hash * 59 + this.Role.GetHashCode();

                if (this.Instructions != null)
                    hash = hash * 59 + this.Instructions.GetHashCode();

                if (this.Guardrails != null)
                    hash = hash * 59 + this.Guardrails.GetHashCode();

                if (this.Tools != null)
                    hash = hash * 59 + this.Tools.GetHashCode();

                if (this.Types != null)
                    hash = hash * 59 + this.Types.GetHashCode();

                if (this.Events != null)
                    hash = hash * 59 + this.Events.GetHashCode();

                if (this.Settings != null)
                    hash = hash * 59 + this.Settings.GetHashCode();

                if (this.Model != null)
                    hash = hash * 59 + this.Model.GetHashCode();

                return hash;
            }
        }
    }

}
