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
    /// MeteredAssignmentByAgent
    /// </summary>
    [DataContract]
    public partial class MeteredAssignmentByAgent :  IEquatable<MeteredAssignmentByAgent>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeteredAssignmentByAgent" /> class.
        /// </summary>
        /// <param name="EvaluationContextId">EvaluationContextId.</param>
        /// <param name="Evaluators">Evaluators.</param>
        /// <param name="MaxNumberEvaluations">MaxNumberEvaluations.</param>
        /// <param name="EvaluationForm">EvaluationForm.</param>
        /// <param name="TimeInterval">TimeInterval.</param>
        /// <param name="TimeZone">TimeZone.</param>
        /// <param name="Percentage">Percentage of eligible conversations to sample for evaluation, from 0.00 to 100.00. If 0.00 or not set, percentage sampling is not used and maxNumberEvaluations applies..</param>
        /// <param name="Minimum">Minimum number of evaluations to create when percentage sampling is used..</param>
        /// <param name="AgentConnectedTimeCriteria">Only create evaluations for conversations where the agent&#39;s connected time satisfies this duration condition. Connected time runs from when the agent connected until the conversation ended, excluding alerting, dialing and wrap-up..</param>
        public MeteredAssignmentByAgent(string EvaluationContextId = null, List<User> Evaluators = null, int? MaxNumberEvaluations = null, EvaluationForm EvaluationForm = null, TimeInterval TimeInterval = null, string TimeZone = null, float? Percentage = null, int? Minimum = null, DurationCondition AgentConnectedTimeCriteria = null)
        {
            this.EvaluationContextId = EvaluationContextId;
            this.Evaluators = Evaluators;
            this.MaxNumberEvaluations = MaxNumberEvaluations;
            this.EvaluationForm = EvaluationForm;
            this.TimeInterval = TimeInterval;
            this.TimeZone = TimeZone;
            this.Percentage = Percentage;
            this.Minimum = Minimum;
            this.AgentConnectedTimeCriteria = AgentConnectedTimeCriteria;
            
        }
        


        /// <summary>
        /// Gets or Sets EvaluationContextId
        /// </summary>
        [DataMember(Name="evaluationContextId", EmitDefaultValue=false)]
        public string EvaluationContextId { get; set; }



        /// <summary>
        /// Gets or Sets Evaluators
        /// </summary>
        [DataMember(Name="evaluators", EmitDefaultValue=false)]
        public List<User> Evaluators { get; set; }



        /// <summary>
        /// Gets or Sets MaxNumberEvaluations
        /// </summary>
        [DataMember(Name="maxNumberEvaluations", EmitDefaultValue=false)]
        public int? MaxNumberEvaluations { get; set; }



        /// <summary>
        /// Gets or Sets EvaluationForm
        /// </summary>
        [DataMember(Name="evaluationForm", EmitDefaultValue=false)]
        public EvaluationForm EvaluationForm { get; set; }



        /// <summary>
        /// Gets or Sets TimeInterval
        /// </summary>
        [DataMember(Name="timeInterval", EmitDefaultValue=false)]
        public TimeInterval TimeInterval { get; set; }



        /// <summary>
        /// Gets or Sets TimeZone
        /// </summary>
        [DataMember(Name="timeZone", EmitDefaultValue=false)]
        public string TimeZone { get; set; }



        /// <summary>
        /// Percentage of eligible conversations to sample for evaluation, from 0.00 to 100.00. If 0.00 or not set, percentage sampling is not used and maxNumberEvaluations applies.
        /// </summary>
        /// <value>Percentage of eligible conversations to sample for evaluation, from 0.00 to 100.00. If 0.00 or not set, percentage sampling is not used and maxNumberEvaluations applies.</value>
        [DataMember(Name="percentage", EmitDefaultValue=false)]
        public float? Percentage { get; set; }



        /// <summary>
        /// Minimum number of evaluations to create when percentage sampling is used.
        /// </summary>
        /// <value>Minimum number of evaluations to create when percentage sampling is used.</value>
        [DataMember(Name="minimum", EmitDefaultValue=false)]
        public int? Minimum { get; set; }



        /// <summary>
        /// Only create evaluations for conversations where the agent&#39;s connected time satisfies this duration condition. Connected time runs from when the agent connected until the conversation ended, excluding alerting, dialing and wrap-up.
        /// </summary>
        /// <value>Only create evaluations for conversations where the agent&#39;s connected time satisfies this duration condition. Connected time runs from when the agent connected until the conversation ended, excluding alerting, dialing and wrap-up.</value>
        [DataMember(Name="agentConnectedTimeCriteria", EmitDefaultValue=false)]
        public DurationCondition AgentConnectedTimeCriteria { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class MeteredAssignmentByAgent {\n");

            sb.Append("  EvaluationContextId: ").Append(EvaluationContextId).Append("\n");
            sb.Append("  Evaluators: ").Append(Evaluators).Append("\n");
            sb.Append("  MaxNumberEvaluations: ").Append(MaxNumberEvaluations).Append("\n");
            sb.Append("  EvaluationForm: ").Append(EvaluationForm).Append("\n");
            sb.Append("  TimeInterval: ").Append(TimeInterval).Append("\n");
            sb.Append("  TimeZone: ").Append(TimeZone).Append("\n");
            sb.Append("  Percentage: ").Append(Percentage).Append("\n");
            sb.Append("  Minimum: ").Append(Minimum).Append("\n");
            sb.Append("  AgentConnectedTimeCriteria: ").Append(AgentConnectedTimeCriteria).Append("\n");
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
            return this.Equals(obj as MeteredAssignmentByAgent);
        }

        /// <summary>
        /// Returns true if MeteredAssignmentByAgent instances are equal
        /// </summary>
        /// <param name="other">Instance of MeteredAssignmentByAgent to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(MeteredAssignmentByAgent other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.EvaluationContextId == other.EvaluationContextId ||
                    this.EvaluationContextId != null &&
                    this.EvaluationContextId.Equals(other.EvaluationContextId)
                ) &&
                (
                    this.Evaluators == other.Evaluators ||
                    this.Evaluators != null &&
                    this.Evaluators.SequenceEqual(other.Evaluators)
                ) &&
                (
                    this.MaxNumberEvaluations == other.MaxNumberEvaluations ||
                    this.MaxNumberEvaluations != null &&
                    this.MaxNumberEvaluations.Equals(other.MaxNumberEvaluations)
                ) &&
                (
                    this.EvaluationForm == other.EvaluationForm ||
                    this.EvaluationForm != null &&
                    this.EvaluationForm.Equals(other.EvaluationForm)
                ) &&
                (
                    this.TimeInterval == other.TimeInterval ||
                    this.TimeInterval != null &&
                    this.TimeInterval.Equals(other.TimeInterval)
                ) &&
                (
                    this.TimeZone == other.TimeZone ||
                    this.TimeZone != null &&
                    this.TimeZone.Equals(other.TimeZone)
                ) &&
                (
                    this.Percentage == other.Percentage ||
                    this.Percentage != null &&
                    this.Percentage.Equals(other.Percentage)
                ) &&
                (
                    this.Minimum == other.Minimum ||
                    this.Minimum != null &&
                    this.Minimum.Equals(other.Minimum)
                ) &&
                (
                    this.AgentConnectedTimeCriteria == other.AgentConnectedTimeCriteria ||
                    this.AgentConnectedTimeCriteria != null &&
                    this.AgentConnectedTimeCriteria.Equals(other.AgentConnectedTimeCriteria)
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
                if (this.EvaluationContextId != null)
                    hash = hash * 59 + this.EvaluationContextId.GetHashCode();

                if (this.Evaluators != null)
                    hash = hash * 59 + this.Evaluators.GetHashCode();

                if (this.MaxNumberEvaluations != null)
                    hash = hash * 59 + this.MaxNumberEvaluations.GetHashCode();

                if (this.EvaluationForm != null)
                    hash = hash * 59 + this.EvaluationForm.GetHashCode();

                if (this.TimeInterval != null)
                    hash = hash * 59 + this.TimeInterval.GetHashCode();

                if (this.TimeZone != null)
                    hash = hash * 59 + this.TimeZone.GetHashCode();

                if (this.Percentage != null)
                    hash = hash * 59 + this.Percentage.GetHashCode();

                if (this.Minimum != null)
                    hash = hash * 59 + this.Minimum.GetHashCode();

                if (this.AgentConnectedTimeCriteria != null)
                    hash = hash * 59 + this.AgentConnectedTimeCriteria.GetHashCode();

                return hash;
            }
        }
    }

}
