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
    /// OpportunityShiftActivityRuleEvaluation
    /// </summary>
    [DataContract]
    public partial class OpportunityShiftActivityRuleEvaluation :  IEquatable<OpportunityShiftActivityRuleEvaluation>
    {
        /// <summary>
        /// Whether the rule was applied. Evaluated means a rule applied and has an outcome. Missing means the business unit mode is on but no rule is configured for the agent's work plan, so there is no outcome and the missing association behavior applies
        /// </summary>
        /// <value>Whether the rule was applied. Evaluated means a rule applied and has an outcome. Missing means the business unit mode is on but no rule is configured for the agent's work plan, so there is no outcome and the missing association behavior applies</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum EvaluationStateEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Evaluated for "Evaluated"
            /// </summary>
            [EnumMember(Value = "Evaluated")]
            Evaluated,
            
            /// <summary>
            /// Enum Missing for "Missing"
            /// </summary>
            [EnumMember(Value = "Missing")]
            Missing
        }
        /// <summary>
        /// How the business unit handles an agent whose work plan has no rule. Present only when the evaluation state is Missing
        /// </summary>
        /// <value>How the business unit handles an agent whose work plan has no rule. Present only when the evaluation state is Missing</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum MissingAssociationBehaviorEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Allowprocessing for "AllowProcessing"
            /// </summary>
            [EnumMember(Value = "AllowProcessing")]
            Allowprocessing,
            
            /// <summary>
            /// Enum Blockprocessing for "BlockProcessing"
            /// </summary>
            [EnumMember(Value = "BlockProcessing")]
            Blockprocessing
        }
        /// <summary>
        /// The result of the evaluation. Present only when the evaluation state is Evaluated
        /// </summary>
        /// <value>The result of the evaluation. Present only when the evaluation state is Evaluated</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum OutcomeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Passedafterreschedule for "PassedAfterReschedule"
            /// </summary>
            [EnumMember(Value = "PassedAfterReschedule")]
            Passedafterreschedule,
            
            /// <summary>
            /// Enum Passedreschedulingnotneeded for "PassedReschedulingNotNeeded"
            /// </summary>
            [EnumMember(Value = "PassedReschedulingNotNeeded")]
            Passedreschedulingnotneeded,
            
            /// <summary>
            /// Enum Violatedafterreschedule for "ViolatedAfterReschedule"
            /// </summary>
            [EnumMember(Value = "ViolatedAfterReschedule")]
            Violatedafterreschedule
        }
        /// <summary>
        /// Whether the rule was applied. Evaluated means a rule applied and has an outcome. Missing means the business unit mode is on but no rule is configured for the agent's work plan, so there is no outcome and the missing association behavior applies
        /// </summary>
        /// <value>Whether the rule was applied. Evaluated means a rule applied and has an outcome. Missing means the business unit mode is on but no rule is configured for the agent's work plan, so there is no outcome and the missing association behavior applies</value>
        [DataMember(Name="evaluationState", EmitDefaultValue=false)]
        public EvaluationStateEnum? EvaluationState { get; set; }
        /// <summary>
        /// How the business unit handles an agent whose work plan has no rule. Present only when the evaluation state is Missing
        /// </summary>
        /// <value>How the business unit handles an agent whose work plan has no rule. Present only when the evaluation state is Missing</value>
        [DataMember(Name="missingAssociationBehavior", EmitDefaultValue=false)]
        public MissingAssociationBehaviorEnum? MissingAssociationBehavior { get; set; }
        /// <summary>
        /// The result of the evaluation. Present only when the evaluation state is Evaluated
        /// </summary>
        /// <value>The result of the evaluation. Present only when the evaluation state is Evaluated</value>
        [DataMember(Name="outcome", EmitDefaultValue=false)]
        public OutcomeEnum? Outcome { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpportunityShiftActivityRuleEvaluation" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected OpportunityShiftActivityRuleEvaluation() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="OpportunityShiftActivityRuleEvaluation" /> class.
        /// </summary>
        /// <param name="EvaluationState">Whether the rule was applied. Evaluated means a rule applied and has an outcome. Missing means the business unit mode is on but no rule is configured for the agent&#39;s work plan, so there is no outcome and the missing association behavior applies (required).</param>
        /// <param name="MissingAssociationBehavior">How the business unit handles an agent whose work plan has no rule. Present only when the evaluation state is Missing.</param>
        /// <param name="Outcome">The result of the evaluation. Present only when the evaluation state is Evaluated.</param>
        public OpportunityShiftActivityRuleEvaluation(EvaluationStateEnum? EvaluationState = null, MissingAssociationBehaviorEnum? MissingAssociationBehavior = null, OutcomeEnum? Outcome = null)
        {
            this.EvaluationState = EvaluationState;
            this.MissingAssociationBehavior = MissingAssociationBehavior;
            this.Outcome = Outcome;
            
        }
        







        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class OpportunityShiftActivityRuleEvaluation {\n");

            sb.Append("  EvaluationState: ").Append(EvaluationState).Append("\n");
            sb.Append("  MissingAssociationBehavior: ").Append(MissingAssociationBehavior).Append("\n");
            sb.Append("  Outcome: ").Append(Outcome).Append("\n");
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
            return this.Equals(obj as OpportunityShiftActivityRuleEvaluation);
        }

        /// <summary>
        /// Returns true if OpportunityShiftActivityRuleEvaluation instances are equal
        /// </summary>
        /// <param name="other">Instance of OpportunityShiftActivityRuleEvaluation to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(OpportunityShiftActivityRuleEvaluation other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.EvaluationState == other.EvaluationState ||
                    this.EvaluationState != null &&
                    this.EvaluationState.Equals(other.EvaluationState)
                ) &&
                (
                    this.MissingAssociationBehavior == other.MissingAssociationBehavior ||
                    this.MissingAssociationBehavior != null &&
                    this.MissingAssociationBehavior.Equals(other.MissingAssociationBehavior)
                ) &&
                (
                    this.Outcome == other.Outcome ||
                    this.Outcome != null &&
                    this.Outcome.Equals(other.Outcome)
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
                if (this.EvaluationState != null)
                    hash = hash * 59 + this.EvaluationState.GetHashCode();

                if (this.MissingAssociationBehavior != null)
                    hash = hash * 59 + this.MissingAssociationBehavior.GetHashCode();

                if (this.Outcome != null)
                    hash = hash * 59 + this.Outcome.GetHashCode();

                return hash;
            }
        }
    }

}
