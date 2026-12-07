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
    /// ReportingTurn
    /// </summary>
    [DataContract]
    public partial class ReportingTurn :  IEquatable<ReportingTurn>
    {
        /// <summary>
        /// Result of the bot flow 'ask' action.
        /// </summary>
        /// <value>Result of the bot flow 'ask' action.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum AskActionResultEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Successcollection for "SuccessCollection"
            /// </summary>
            [EnumMember(Value = "SuccessCollection")]
            Successcollection,
            
            /// <summary>
            /// Enum Successconfirmationyes for "SuccessConfirmationYes"
            /// </summary>
            [EnumMember(Value = "SuccessConfirmationYes")]
            Successconfirmationyes,
            
            /// <summary>
            /// Enum Successconfirmationno for "SuccessConfirmationNo"
            /// </summary>
            [EnumMember(Value = "SuccessConfirmationNo")]
            Successconfirmationno,
            
            /// <summary>
            /// Enum Skippedcollection for "SkippedCollection"
            /// </summary>
            [EnumMember(Value = "SkippedCollection")]
            Skippedcollection,
            
            /// <summary>
            /// Enum Partialcollection for "PartialCollection"
            /// </summary>
            [EnumMember(Value = "PartialCollection")]
            Partialcollection,
            
            /// <summary>
            /// Enum Guardrailsviolation for "GuardrailsViolation"
            /// </summary>
            [EnumMember(Value = "GuardrailsViolation")]
            Guardrailsviolation,
            
            /// <summary>
            /// Enum Nomatchcollection for "NoMatchCollection"
            /// </summary>
            [EnumMember(Value = "NoMatchCollection")]
            Nomatchcollection,
            
            /// <summary>
            /// Enum Nomatchconfirmation for "NoMatchConfirmation"
            /// </summary>
            [EnumMember(Value = "NoMatchConfirmation")]
            Nomatchconfirmation,
            
            /// <summary>
            /// Enum Agentrequestedbyuser for "AgentRequestedByUser"
            /// </summary>
            [EnumMember(Value = "AgentRequestedByUser")]
            Agentrequestedbyuser,
            
            /// <summary>
            /// Enum Confirmationrequired for "ConfirmationRequired"
            /// </summary>
            [EnumMember(Value = "ConfirmationRequired")]
            Confirmationrequired,
            
            /// <summary>
            /// Enum Error for "Error"
            /// </summary>
            [EnumMember(Value = "Error")]
            Error,
            
            /// <summary>
            /// Enum Expressionerror for "ExpressionError"
            /// </summary>
            [EnumMember(Value = "ExpressionError")]
            Expressionerror,
            
            /// <summary>
            /// Enum Noinputcollection for "NoInputCollection"
            /// </summary>
            [EnumMember(Value = "NoInputCollection")]
            Noinputcollection,
            
            /// <summary>
            /// Enum Noinputconfirmation for "NoInputConfirmation"
            /// </summary>
            [EnumMember(Value = "NoInputConfirmation")]
            Noinputconfirmation,
            
            /// <summary>
            /// Enum Disambiguationrequired for "DisambiguationRequired"
            /// </summary>
            [EnumMember(Value = "DisambiguationRequired")]
            Disambiguationrequired,
            
            /// <summary>
            /// Enum Successdisambiguation for "SuccessDisambiguation"
            /// </summary>
            [EnumMember(Value = "SuccessDisambiguation")]
            Successdisambiguation,
            
            /// <summary>
            /// Enum Successdisambiguationnone for "SuccessDisambiguationNone"
            /// </summary>
            [EnumMember(Value = "SuccessDisambiguationNone")]
            Successdisambiguationnone,
            
            /// <summary>
            /// Enum Nomatchdisambiguation for "NoMatchDisambiguation"
            /// </summary>
            [EnumMember(Value = "NoMatchDisambiguation")]
            Nomatchdisambiguation,
            
            /// <summary>
            /// Enum Noinputdisambiguation for "NoInputDisambiguation"
            /// </summary>
            [EnumMember(Value = "NoInputDisambiguation")]
            Noinputdisambiguation
        }
        /// <summary>
        /// Result of the bot flow 'ask' action.
        /// </summary>
        /// <value>Result of the bot flow 'ask' action.</value>
        [DataMember(Name="askActionResult", EmitDefaultValue=false)]
        public AskActionResultEnum? AskActionResult { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="ReportingTurn" /> class.
        /// </summary>
        /// <param name="UserInput">The chosen user input associated with this reporting turn..</param>
        /// <param name="BotPrompts">The bot prompts associated with this reporting turn..</param>
        /// <param name="SessionId">The bot session ID that this reporting turn is grouped under..</param>
        /// <param name="Conversation">The conversation details, across potentially multiple Bot Flow sessions..</param>
        /// <param name="AskAction">The bot flow &#39;ask&#39; action associated with this reporting turn (e.g. AskForIntent)..</param>
        /// <param name="Intent">The intent and associated slots detected during this reporting turn..</param>
        /// <param name="Knowledge">The knowledge data captured during this reporting turn..</param>
        /// <param name="KnowledgeBaseEvents">The knowledge data captured during this reporting turn..</param>
        /// <param name="BotFlowInvocationEvents">The details related to the invoking and invoked flows of the bot flow session..</param>
        /// <param name="DateInputStarted">Timestamp indicating the datetime when the input came from the user. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="DateCreated">Timestamp indicating when the original turn was created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="DateCompleted">Timestamp indicating when the original turn was completed. Note: The &#39;interval&#39; query param uses this timestamp to filter the output. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="AskActionResult">Result of the bot flow &#39;ask&#39; action..</param>
        /// <param name="SessionEndDetails">The details related to end of bot flow session..</param>
        /// <param name="ToolCalls">Metadata of tool calls carried out in the reporting turn..</param>
        /// <param name="GuardrailEvents">Metadata of any Guardrail events that occurred in the reporting turn..</param>
        /// <param name="ExecutionFrameId">The executionFrameId of the ask action within the reportingTurn..</param>
        public ReportingTurn(string UserInput = null, List<string> BotPrompts = null, string SessionId = null, AddressableEntityRef Conversation = null, ReportingTurnAction AskAction = null, ReportingTurnIntent Intent = null, ReportingTurnKnowledge Knowledge = null, ReportingTurnKnowledgeEvents KnowledgeBaseEvents = null, List<ReportingTurnBotFlowInvocationEvent> BotFlowInvocationEvents = null, DateTime? DateInputStarted = null, DateTime? DateCreated = null, DateTime? DateCompleted = null, AskActionResultEnum? AskActionResult = null, SessionEndDetails SessionEndDetails = null, List<ReportingTurnToolCall> ToolCalls = null, List<ReportingTurnGuardrailEvent> GuardrailEvents = null, string ExecutionFrameId = null)
        {
            this.UserInput = UserInput;
            this.BotPrompts = BotPrompts;
            this.SessionId = SessionId;
            this.Conversation = Conversation;
            this.AskAction = AskAction;
            this.Intent = Intent;
            this.Knowledge = Knowledge;
            this.KnowledgeBaseEvents = KnowledgeBaseEvents;
            this.BotFlowInvocationEvents = BotFlowInvocationEvents;
            this.DateInputStarted = DateInputStarted;
            this.DateCreated = DateCreated;
            this.DateCompleted = DateCompleted;
            this.AskActionResult = AskActionResult;
            this.SessionEndDetails = SessionEndDetails;
            this.ToolCalls = ToolCalls;
            this.GuardrailEvents = GuardrailEvents;
            this.ExecutionFrameId = ExecutionFrameId;
            
        }
        


        /// <summary>
        /// The chosen user input associated with this reporting turn.
        /// </summary>
        /// <value>The chosen user input associated with this reporting turn.</value>
        [DataMember(Name="userInput", EmitDefaultValue=false)]
        public string UserInput { get; set; }



        /// <summary>
        /// The bot prompts associated with this reporting turn.
        /// </summary>
        /// <value>The bot prompts associated with this reporting turn.</value>
        [DataMember(Name="botPrompts", EmitDefaultValue=false)]
        public List<string> BotPrompts { get; set; }



        /// <summary>
        /// The bot session ID that this reporting turn is grouped under.
        /// </summary>
        /// <value>The bot session ID that this reporting turn is grouped under.</value>
        [DataMember(Name="sessionId", EmitDefaultValue=false)]
        public string SessionId { get; set; }



        /// <summary>
        /// The conversation details, across potentially multiple Bot Flow sessions.
        /// </summary>
        /// <value>The conversation details, across potentially multiple Bot Flow sessions.</value>
        [DataMember(Name="conversation", EmitDefaultValue=false)]
        public AddressableEntityRef Conversation { get; set; }



        /// <summary>
        /// The bot flow &#39;ask&#39; action associated with this reporting turn (e.g. AskForIntent).
        /// </summary>
        /// <value>The bot flow &#39;ask&#39; action associated with this reporting turn (e.g. AskForIntent).</value>
        [DataMember(Name="askAction", EmitDefaultValue=false)]
        public ReportingTurnAction AskAction { get; set; }



        /// <summary>
        /// The intent and associated slots detected during this reporting turn.
        /// </summary>
        /// <value>The intent and associated slots detected during this reporting turn.</value>
        [DataMember(Name="intent", EmitDefaultValue=false)]
        public ReportingTurnIntent Intent { get; set; }



        /// <summary>
        /// The knowledge data captured during this reporting turn.
        /// </summary>
        /// <value>The knowledge data captured during this reporting turn.</value>
        [DataMember(Name="knowledge", EmitDefaultValue=false)]
        public ReportingTurnKnowledge Knowledge { get; set; }



        /// <summary>
        /// The knowledge data captured during this reporting turn.
        /// </summary>
        /// <value>The knowledge data captured during this reporting turn.</value>
        [DataMember(Name="knowledgeBaseEvents", EmitDefaultValue=false)]
        public ReportingTurnKnowledgeEvents KnowledgeBaseEvents { get; set; }



        /// <summary>
        /// The details related to the invoking and invoked flows of the bot flow session.
        /// </summary>
        /// <value>The details related to the invoking and invoked flows of the bot flow session.</value>
        [DataMember(Name="botFlowInvocationEvents", EmitDefaultValue=false)]
        public List<ReportingTurnBotFlowInvocationEvent> BotFlowInvocationEvents { get; set; }



        /// <summary>
        /// Timestamp indicating the datetime when the input came from the user. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>Timestamp indicating the datetime when the input came from the user. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateInputStarted", EmitDefaultValue=false)]
        public DateTime? DateInputStarted { get; set; }



        /// <summary>
        /// Timestamp indicating when the original turn was created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>Timestamp indicating when the original turn was created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateCreated", EmitDefaultValue=false)]
        public DateTime? DateCreated { get; set; }



        /// <summary>
        /// Timestamp indicating when the original turn was completed. Note: The &#39;interval&#39; query param uses this timestamp to filter the output. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>Timestamp indicating when the original turn was completed. Note: The &#39;interval&#39; query param uses this timestamp to filter the output. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateCompleted", EmitDefaultValue=false)]
        public DateTime? DateCompleted { get; set; }





        /// <summary>
        /// The details related to end of bot flow session.
        /// </summary>
        /// <value>The details related to end of bot flow session.</value>
        [DataMember(Name="sessionEndDetails", EmitDefaultValue=false)]
        public SessionEndDetails SessionEndDetails { get; set; }



        /// <summary>
        /// Metadata of tool calls carried out in the reporting turn.
        /// </summary>
        /// <value>Metadata of tool calls carried out in the reporting turn.</value>
        [DataMember(Name="toolCalls", EmitDefaultValue=false)]
        public List<ReportingTurnToolCall> ToolCalls { get; set; }



        /// <summary>
        /// Metadata of any Guardrail events that occurred in the reporting turn.
        /// </summary>
        /// <value>Metadata of any Guardrail events that occurred in the reporting turn.</value>
        [DataMember(Name="guardrailEvents", EmitDefaultValue=false)]
        public List<ReportingTurnGuardrailEvent> GuardrailEvents { get; set; }



        /// <summary>
        /// The executionFrameId of the ask action within the reportingTurn.
        /// </summary>
        /// <value>The executionFrameId of the ask action within the reportingTurn.</value>
        [DataMember(Name="executionFrameId", EmitDefaultValue=false)]
        public string ExecutionFrameId { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ReportingTurn {\n");

            sb.Append("  UserInput: ").Append(UserInput).Append("\n");
            sb.Append("  BotPrompts: ").Append(BotPrompts).Append("\n");
            sb.Append("  SessionId: ").Append(SessionId).Append("\n");
            sb.Append("  Conversation: ").Append(Conversation).Append("\n");
            sb.Append("  AskAction: ").Append(AskAction).Append("\n");
            sb.Append("  Intent: ").Append(Intent).Append("\n");
            sb.Append("  Knowledge: ").Append(Knowledge).Append("\n");
            sb.Append("  KnowledgeBaseEvents: ").Append(KnowledgeBaseEvents).Append("\n");
            sb.Append("  BotFlowInvocationEvents: ").Append(BotFlowInvocationEvents).Append("\n");
            sb.Append("  DateInputStarted: ").Append(DateInputStarted).Append("\n");
            sb.Append("  DateCreated: ").Append(DateCreated).Append("\n");
            sb.Append("  DateCompleted: ").Append(DateCompleted).Append("\n");
            sb.Append("  AskActionResult: ").Append(AskActionResult).Append("\n");
            sb.Append("  SessionEndDetails: ").Append(SessionEndDetails).Append("\n");
            sb.Append("  ToolCalls: ").Append(ToolCalls).Append("\n");
            sb.Append("  GuardrailEvents: ").Append(GuardrailEvents).Append("\n");
            sb.Append("  ExecutionFrameId: ").Append(ExecutionFrameId).Append("\n");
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
            return this.Equals(obj as ReportingTurn);
        }

        /// <summary>
        /// Returns true if ReportingTurn instances are equal
        /// </summary>
        /// <param name="other">Instance of ReportingTurn to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ReportingTurn other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.UserInput == other.UserInput ||
                    this.UserInput != null &&
                    this.UserInput.Equals(other.UserInput)
                ) &&
                (
                    this.BotPrompts == other.BotPrompts ||
                    this.BotPrompts != null &&
                    this.BotPrompts.SequenceEqual(other.BotPrompts)
                ) &&
                (
                    this.SessionId == other.SessionId ||
                    this.SessionId != null &&
                    this.SessionId.Equals(other.SessionId)
                ) &&
                (
                    this.Conversation == other.Conversation ||
                    this.Conversation != null &&
                    this.Conversation.Equals(other.Conversation)
                ) &&
                (
                    this.AskAction == other.AskAction ||
                    this.AskAction != null &&
                    this.AskAction.Equals(other.AskAction)
                ) &&
                (
                    this.Intent == other.Intent ||
                    this.Intent != null &&
                    this.Intent.Equals(other.Intent)
                ) &&
                (
                    this.Knowledge == other.Knowledge ||
                    this.Knowledge != null &&
                    this.Knowledge.Equals(other.Knowledge)
                ) &&
                (
                    this.KnowledgeBaseEvents == other.KnowledgeBaseEvents ||
                    this.KnowledgeBaseEvents != null &&
                    this.KnowledgeBaseEvents.Equals(other.KnowledgeBaseEvents)
                ) &&
                (
                    this.BotFlowInvocationEvents == other.BotFlowInvocationEvents ||
                    this.BotFlowInvocationEvents != null &&
                    this.BotFlowInvocationEvents.SequenceEqual(other.BotFlowInvocationEvents)
                ) &&
                (
                    this.DateInputStarted == other.DateInputStarted ||
                    this.DateInputStarted != null &&
                    this.DateInputStarted.Equals(other.DateInputStarted)
                ) &&
                (
                    this.DateCreated == other.DateCreated ||
                    this.DateCreated != null &&
                    this.DateCreated.Equals(other.DateCreated)
                ) &&
                (
                    this.DateCompleted == other.DateCompleted ||
                    this.DateCompleted != null &&
                    this.DateCompleted.Equals(other.DateCompleted)
                ) &&
                (
                    this.AskActionResult == other.AskActionResult ||
                    this.AskActionResult != null &&
                    this.AskActionResult.Equals(other.AskActionResult)
                ) &&
                (
                    this.SessionEndDetails == other.SessionEndDetails ||
                    this.SessionEndDetails != null &&
                    this.SessionEndDetails.Equals(other.SessionEndDetails)
                ) &&
                (
                    this.ToolCalls == other.ToolCalls ||
                    this.ToolCalls != null &&
                    this.ToolCalls.SequenceEqual(other.ToolCalls)
                ) &&
                (
                    this.GuardrailEvents == other.GuardrailEvents ||
                    this.GuardrailEvents != null &&
                    this.GuardrailEvents.SequenceEqual(other.GuardrailEvents)
                ) &&
                (
                    this.ExecutionFrameId == other.ExecutionFrameId ||
                    this.ExecutionFrameId != null &&
                    this.ExecutionFrameId.Equals(other.ExecutionFrameId)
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
                if (this.UserInput != null)
                    hash = hash * 59 + this.UserInput.GetHashCode();

                if (this.BotPrompts != null)
                    hash = hash * 59 + this.BotPrompts.GetHashCode();

                if (this.SessionId != null)
                    hash = hash * 59 + this.SessionId.GetHashCode();

                if (this.Conversation != null)
                    hash = hash * 59 + this.Conversation.GetHashCode();

                if (this.AskAction != null)
                    hash = hash * 59 + this.AskAction.GetHashCode();

                if (this.Intent != null)
                    hash = hash * 59 + this.Intent.GetHashCode();

                if (this.Knowledge != null)
                    hash = hash * 59 + this.Knowledge.GetHashCode();

                if (this.KnowledgeBaseEvents != null)
                    hash = hash * 59 + this.KnowledgeBaseEvents.GetHashCode();

                if (this.BotFlowInvocationEvents != null)
                    hash = hash * 59 + this.BotFlowInvocationEvents.GetHashCode();

                if (this.DateInputStarted != null)
                    hash = hash * 59 + this.DateInputStarted.GetHashCode();

                if (this.DateCreated != null)
                    hash = hash * 59 + this.DateCreated.GetHashCode();

                if (this.DateCompleted != null)
                    hash = hash * 59 + this.DateCompleted.GetHashCode();

                if (this.AskActionResult != null)
                    hash = hash * 59 + this.AskActionResult.GetHashCode();

                if (this.SessionEndDetails != null)
                    hash = hash * 59 + this.SessionEndDetails.GetHashCode();

                if (this.ToolCalls != null)
                    hash = hash * 59 + this.ToolCalls.GetHashCode();

                if (this.GuardrailEvents != null)
                    hash = hash * 59 + this.GuardrailEvents.GetHashCode();

                if (this.ExecutionFrameId != null)
                    hash = hash * 59 + this.ExecutionFrameId.GetHashCode();

                return hash;
            }
        }
    }

}
