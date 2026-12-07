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
    /// AgenticVirtualAgentAggregateQueryPredicate
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentAggregateQueryPredicate :  IEquatable<AgenticVirtualAgentAggregateQueryPredicate>
    {
        /// <summary>
        /// Optional type, can usually be inferred
        /// </summary>
        /// <value>Optional type, can usually be inferred</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum TypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Dimension for "dimension"
            /// </summary>
            [EnumMember(Value = "dimension")]
            Dimension,
            
            /// <summary>
            /// Enum Property for "property"
            /// </summary>
            [EnumMember(Value = "property")]
            Property,
            
            /// <summary>
            /// Enum Metric for "metric"
            /// </summary>
            [EnumMember(Value = "metric")]
            Metric
        }
        /// <summary>
        /// Left hand side for dimension predicates
        /// </summary>
        /// <value>Left hand side for dimension predicates</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum DimensionEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Agentid for "agentId"
            /// </summary>
            [EnumMember(Value = "agentId")]
            Agentid,
            
            /// <summary>
            /// Enum Agentname for "agentName"
            /// </summary>
            [EnumMember(Value = "agentName")]
            Agentname,
            
            /// <summary>
            /// Enum Botsessionid for "botSessionId"
            /// </summary>
            [EnumMember(Value = "botSessionId")]
            Botsessionid,
            
            /// <summary>
            /// Enum Conversationid for "conversationId"
            /// </summary>
            [EnumMember(Value = "conversationId")]
            Conversationid,
            
            /// <summary>
            /// Enum Externalcontactid for "externalContactId"
            /// </summary>
            [EnumMember(Value = "externalContactId")]
            Externalcontactid,
            
            /// <summary>
            /// Enum Guardrailviolationcategory for "guardrailViolationCategory"
            /// </summary>
            [EnumMember(Value = "guardrailViolationCategory")]
            Guardrailviolationcategory,
            
            /// <summary>
            /// Enum Inputeventtype for "inputEventType"
            /// </summary>
            [EnumMember(Value = "inputEventType")]
            Inputeventtype,
            
            /// <summary>
            /// Enum Inputmode for "inputMode"
            /// </summary>
            [EnumMember(Value = "inputMode")]
            Inputmode,
            
            /// <summary>
            /// Enum Invokingflowid for "invokingFlowId"
            /// </summary>
            [EnumMember(Value = "invokingFlowId")]
            Invokingflowid,
            
            /// <summary>
            /// Enum Knowledgebasetoolcallcount for "knowledgeBaseToolCallCount"
            /// </summary>
            [EnumMember(Value = "knowledgeBaseToolCallCount")]
            Knowledgebasetoolcallcount,
            
            /// <summary>
            /// Enum Knowledgefabrictoolcallcount for "knowledgeFabricToolCallCount"
            /// </summary>
            [EnumMember(Value = "knowledgeFabricToolCallCount")]
            Knowledgefabrictoolcallcount,
            
            /// <summary>
            /// Enum Mediatype for "mediaType"
            /// </summary>
            [EnumMember(Value = "mediaType")]
            Mediatype,
            
            /// <summary>
            /// Enum Messagetype for "messageType"
            /// </summary>
            [EnumMember(Value = "messageType")]
            Messagetype,
            
            /// <summary>
            /// Enum Nextactionreason for "nextActionReason"
            /// </summary>
            [EnumMember(Value = "nextActionReason")]
            Nextactionreason,
            
            /// <summary>
            /// Enum Nextactiontype for "nextActionType"
            /// </summary>
            [EnumMember(Value = "nextActionType")]
            Nextactiontype,
            
            /// <summary>
            /// Enum Outputmode for "outputMode"
            /// </summary>
            [EnumMember(Value = "outputMode")]
            Outputmode,
            
            /// <summary>
            /// Enum Sessionid for "sessionId"
            /// </summary>
            [EnumMember(Value = "sessionId")]
            Sessionid,
            
            /// <summary>
            /// Enum Toolcallid for "toolCallId"
            /// </summary>
            [EnumMember(Value = "toolCallId")]
            Toolcallid,
            
            /// <summary>
            /// Enum Toolcallname for "toolCallName"
            /// </summary>
            [EnumMember(Value = "toolCallName")]
            Toolcallname,
            
            /// <summary>
            /// Enum Toolcalltype for "toolCallType"
            /// </summary>
            [EnumMember(Value = "toolCallType")]
            Toolcalltype,
            
            /// <summary>
            /// Enum Toolresultcallid for "toolResultCallId"
            /// </summary>
            [EnumMember(Value = "toolResultCallId")]
            Toolresultcallid,
            
            /// <summary>
            /// Enum Toolresultname for "toolResultName"
            /// </summary>
            [EnumMember(Value = "toolResultName")]
            Toolresultname,
            
            /// <summary>
            /// Enum Toolresultsuccess for "toolResultSuccess"
            /// </summary>
            [EnumMember(Value = "toolResultSuccess")]
            Toolresultsuccess,
            
            /// <summary>
            /// Enum Toolresulttype for "toolResultType"
            /// </summary>
            [EnumMember(Value = "toolResultType")]
            Toolresulttype,
            
            /// <summary>
            /// Enum Versionnumber for "versionNumber"
            /// </summary>
            [EnumMember(Value = "versionNumber")]
            Versionnumber
        }
        /// <summary>
        /// Optional operator, default is matches
        /// </summary>
        /// <value>Optional operator, default is matches</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum OperatorEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Matches for "matches"
            /// </summary>
            [EnumMember(Value = "matches")]
            Matches,
            
            /// <summary>
            /// Enum Exists for "exists"
            /// </summary>
            [EnumMember(Value = "exists")]
            Exists,
            
            /// <summary>
            /// Enum Notexists for "notExists"
            /// </summary>
            [EnumMember(Value = "notExists")]
            Notexists
        }
        /// <summary>
        /// Optional type, can usually be inferred
        /// </summary>
        /// <value>Optional type, can usually be inferred</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        public TypeEnum? Type { get; set; }
        /// <summary>
        /// Left hand side for dimension predicates
        /// </summary>
        /// <value>Left hand side for dimension predicates</value>
        [DataMember(Name="dimension", EmitDefaultValue=false)]
        public DimensionEnum? Dimension { get; set; }
        /// <summary>
        /// Optional operator, default is matches
        /// </summary>
        /// <value>Optional operator, default is matches</value>
        [DataMember(Name="operator", EmitDefaultValue=false)]
        public OperatorEnum? Operator { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentAggregateQueryPredicate" /> class.
        /// </summary>
        /// <param name="Type">Optional type, can usually be inferred.</param>
        /// <param name="Dimension">Left hand side for dimension predicates.</param>
        /// <param name="Operator">Optional operator, default is matches.</param>
        /// <param name="Value">Right hand side for dimension predicates.</param>
        /// <param name="Range">Right hand side for dimension predicates.</param>
        public AgenticVirtualAgentAggregateQueryPredicate(TypeEnum? Type = null, DimensionEnum? Dimension = null, OperatorEnum? Operator = null, string Value = null, NumericRange Range = null)
        {
            this.Type = Type;
            this.Dimension = Dimension;
            this.Operator = Operator;
            this.Value = Value;
            this.Range = Range;
            
        }
        








        /// <summary>
        /// Right hand side for dimension predicates
        /// </summary>
        /// <value>Right hand side for dimension predicates</value>
        [DataMember(Name="value", EmitDefaultValue=false)]
        public string Value { get; set; }



        /// <summary>
        /// Right hand side for dimension predicates
        /// </summary>
        /// <value>Right hand side for dimension predicates</value>
        [DataMember(Name="range", EmitDefaultValue=false)]
        public NumericRange Range { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentAggregateQueryPredicate {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Dimension: ").Append(Dimension).Append("\n");
            sb.Append("  Operator: ").Append(Operator).Append("\n");
            sb.Append("  Value: ").Append(Value).Append("\n");
            sb.Append("  Range: ").Append(Range).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentAggregateQueryPredicate);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentAggregateQueryPredicate instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentAggregateQueryPredicate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentAggregateQueryPredicate other)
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
                    this.Dimension == other.Dimension ||
                    this.Dimension != null &&
                    this.Dimension.Equals(other.Dimension)
                ) &&
                (
                    this.Operator == other.Operator ||
                    this.Operator != null &&
                    this.Operator.Equals(other.Operator)
                ) &&
                (
                    this.Value == other.Value ||
                    this.Value != null &&
                    this.Value.Equals(other.Value)
                ) &&
                (
                    this.Range == other.Range ||
                    this.Range != null &&
                    this.Range.Equals(other.Range)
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

                if (this.Dimension != null)
                    hash = hash * 59 + this.Dimension.GetHashCode();

                if (this.Operator != null)
                    hash = hash * 59 + this.Operator.GetHashCode();

                if (this.Value != null)
                    hash = hash * 59 + this.Value.GetHashCode();

                if (this.Range != null)
                    hash = hash * 59 + this.Range.GetHashCode();

                return hash;
            }
        }
    }

}
