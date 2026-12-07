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
    /// RoutingData
    /// </summary>
    [DataContract]
    public partial class RoutingData :  IEquatable<RoutingData>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="RoutingData" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RoutingData() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RoutingData" /> class.
        /// </summary>
        /// <param name="QueueId">The identifier of the routing queue (required).</param>
        /// <param name="LanguageId">The identifier of a language to be considered in routing.</param>
        /// <param name="Label">An optional label that categorizes the conversation.  Max-utilization settings can be configured at a per-label level.</param>
        /// <param name="Priority">The priority for routing.</param>
        /// <param name="SkillIds">A list of skill identifiers to be considered in routing.</param>
        /// <param name="SkillExpression">Optional skill expression for routing when skillIds are present. Used to match agents by a logical expression over skills..</param>
        /// <param name="PreferredAgentIds">A list of agents to be preferred in routing.</param>
        /// <param name="ScoredAgents">A list of scored agents for routing decisions. For Agent Owned Callbacks use one scored agent with a score of 100..</param>
        /// <param name="RoutingFlags">An array of flags indicating how the conversation should be routed. Use \&quot;AGENT_OWNED_CALLBACK\&quot; when creating an Agent Owned Callback..</param>
        public RoutingData(string QueueId = null, string LanguageId = null, string Label = null, int? Priority = null, List<string> SkillIds = null, string SkillExpression = null, List<string> PreferredAgentIds = null, List<ScoredAgent> ScoredAgents = null, List<string> RoutingFlags = null)
        {
            this.QueueId = QueueId;
            this.LanguageId = LanguageId;
            this.Label = Label;
            this.Priority = Priority;
            this.SkillIds = SkillIds;
            this.SkillExpression = SkillExpression;
            this.PreferredAgentIds = PreferredAgentIds;
            this.ScoredAgents = ScoredAgents;
            this.RoutingFlags = RoutingFlags;
            
        }
        


        /// <summary>
        /// The identifier of the routing queue
        /// </summary>
        /// <value>The identifier of the routing queue</value>
        [DataMember(Name="queueId", EmitDefaultValue=false)]
        public string QueueId { get; set; }



        /// <summary>
        /// The identifier of a language to be considered in routing
        /// </summary>
        /// <value>The identifier of a language to be considered in routing</value>
        [DataMember(Name="languageId", EmitDefaultValue=false)]
        public string LanguageId { get; set; }



        /// <summary>
        /// An optional label that categorizes the conversation.  Max-utilization settings can be configured at a per-label level
        /// </summary>
        /// <value>An optional label that categorizes the conversation.  Max-utilization settings can be configured at a per-label level</value>
        [DataMember(Name="label", EmitDefaultValue=false)]
        public string Label { get; set; }



        /// <summary>
        /// The priority for routing
        /// </summary>
        /// <value>The priority for routing</value>
        [DataMember(Name="priority", EmitDefaultValue=false)]
        public int? Priority { get; set; }



        /// <summary>
        /// A list of skill identifiers to be considered in routing
        /// </summary>
        /// <value>A list of skill identifiers to be considered in routing</value>
        [DataMember(Name="skillIds", EmitDefaultValue=false)]
        public List<string> SkillIds { get; set; }



        /// <summary>
        /// Optional skill expression for routing when skillIds are present. Used to match agents by a logical expression over skills.
        /// </summary>
        /// <value>Optional skill expression for routing when skillIds are present. Used to match agents by a logical expression over skills.</value>
        [DataMember(Name="skillExpression", EmitDefaultValue=false)]
        public string SkillExpression { get; set; }



        /// <summary>
        /// A list of agents to be preferred in routing
        /// </summary>
        /// <value>A list of agents to be preferred in routing</value>
        [DataMember(Name="preferredAgentIds", EmitDefaultValue=false)]
        public List<string> PreferredAgentIds { get; set; }



        /// <summary>
        /// A list of scored agents for routing decisions. For Agent Owned Callbacks use one scored agent with a score of 100.
        /// </summary>
        /// <value>A list of scored agents for routing decisions. For Agent Owned Callbacks use one scored agent with a score of 100.</value>
        [DataMember(Name="scoredAgents", EmitDefaultValue=false)]
        public List<ScoredAgent> ScoredAgents { get; set; }



        /// <summary>
        /// An array of flags indicating how the conversation should be routed. Use \&quot;AGENT_OWNED_CALLBACK\&quot; when creating an Agent Owned Callback.
        /// </summary>
        /// <value>An array of flags indicating how the conversation should be routed. Use \&quot;AGENT_OWNED_CALLBACK\&quot; when creating an Agent Owned Callback.</value>
        [DataMember(Name="routingFlags", EmitDefaultValue=false)]
        public List<string> RoutingFlags { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class RoutingData {\n");

            sb.Append("  QueueId: ").Append(QueueId).Append("\n");
            sb.Append("  LanguageId: ").Append(LanguageId).Append("\n");
            sb.Append("  Label: ").Append(Label).Append("\n");
            sb.Append("  Priority: ").Append(Priority).Append("\n");
            sb.Append("  SkillIds: ").Append(SkillIds).Append("\n");
            sb.Append("  SkillExpression: ").Append(SkillExpression).Append("\n");
            sb.Append("  PreferredAgentIds: ").Append(PreferredAgentIds).Append("\n");
            sb.Append("  ScoredAgents: ").Append(ScoredAgents).Append("\n");
            sb.Append("  RoutingFlags: ").Append(RoutingFlags).Append("\n");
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
            return this.Equals(obj as RoutingData);
        }

        /// <summary>
        /// Returns true if RoutingData instances are equal
        /// </summary>
        /// <param name="other">Instance of RoutingData to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RoutingData other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.QueueId == other.QueueId ||
                    this.QueueId != null &&
                    this.QueueId.Equals(other.QueueId)
                ) &&
                (
                    this.LanguageId == other.LanguageId ||
                    this.LanguageId != null &&
                    this.LanguageId.Equals(other.LanguageId)
                ) &&
                (
                    this.Label == other.Label ||
                    this.Label != null &&
                    this.Label.Equals(other.Label)
                ) &&
                (
                    this.Priority == other.Priority ||
                    this.Priority != null &&
                    this.Priority.Equals(other.Priority)
                ) &&
                (
                    this.SkillIds == other.SkillIds ||
                    this.SkillIds != null &&
                    this.SkillIds.SequenceEqual(other.SkillIds)
                ) &&
                (
                    this.SkillExpression == other.SkillExpression ||
                    this.SkillExpression != null &&
                    this.SkillExpression.Equals(other.SkillExpression)
                ) &&
                (
                    this.PreferredAgentIds == other.PreferredAgentIds ||
                    this.PreferredAgentIds != null &&
                    this.PreferredAgentIds.SequenceEqual(other.PreferredAgentIds)
                ) &&
                (
                    this.ScoredAgents == other.ScoredAgents ||
                    this.ScoredAgents != null &&
                    this.ScoredAgents.SequenceEqual(other.ScoredAgents)
                ) &&
                (
                    this.RoutingFlags == other.RoutingFlags ||
                    this.RoutingFlags != null &&
                    this.RoutingFlags.SequenceEqual(other.RoutingFlags)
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
                if (this.QueueId != null)
                    hash = hash * 59 + this.QueueId.GetHashCode();

                if (this.LanguageId != null)
                    hash = hash * 59 + this.LanguageId.GetHashCode();

                if (this.Label != null)
                    hash = hash * 59 + this.Label.GetHashCode();

                if (this.Priority != null)
                    hash = hash * 59 + this.Priority.GetHashCode();

                if (this.SkillIds != null)
                    hash = hash * 59 + this.SkillIds.GetHashCode();

                if (this.SkillExpression != null)
                    hash = hash * 59 + this.SkillExpression.GetHashCode();

                if (this.PreferredAgentIds != null)
                    hash = hash * 59 + this.PreferredAgentIds.GetHashCode();

                if (this.ScoredAgents != null)
                    hash = hash * 59 + this.ScoredAgents.GetHashCode();

                if (this.RoutingFlags != null)
                    hash = hash * 59 + this.RoutingFlags.GetHashCode();

                return hash;
            }
        }
    }

}
