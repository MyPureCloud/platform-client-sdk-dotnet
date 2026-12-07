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
    /// The details of an execution of a business process flow, including the current values of its output variables.
    /// </summary>
    [DataContract]
    public partial class BusinessProcessFlowExecution :  IEquatable<BusinessProcessFlowExecution>
    {
        /// <summary>
        /// The flow's running status, which indicates whether the flow is running normally or completed, etc.
        /// </summary>
        /// <value>The flow's running status, which indicates whether the flow is running normally or completed, etc.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum FlowStatusEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Unknown for "UNKNOWN"
            /// </summary>
            [EnumMember(Value = "UNKNOWN")]
            Unknown,
            
            /// <summary>
            /// Enum Running for "RUNNING"
            /// </summary>
            [EnumMember(Value = "RUNNING")]
            Running,
            
            /// <summary>
            /// Enum Error for "ERROR"
            /// </summary>
            [EnumMember(Value = "ERROR")]
            Error,
            
            /// <summary>
            /// Enum Terminated for "TERMINATED"
            /// </summary>
            [EnumMember(Value = "TERMINATED")]
            Terminated,
            
            /// <summary>
            /// Enum Completed for "COMPLETED"
            /// </summary>
            [EnumMember(Value = "COMPLETED")]
            Completed,
            
            /// <summary>
            /// Enum Failed for "FAILED"
            /// </summary>
            [EnumMember(Value = "FAILED")]
            Failed
        }
        /// <summary>
        /// Whether the flow achieved its outcome. Only present once the flow has ended.
        /// </summary>
        /// <value>Whether the flow achieved its outcome. Only present once the flow has ended.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum FlowOutcomeValueEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Success for "SUCCESS"
            /// </summary>
            [EnumMember(Value = "SUCCESS")]
            Success,
            
            /// <summary>
            /// Enum Failure for "FAILURE"
            /// </summary>
            [EnumMember(Value = "FAILURE")]
            Failure
        }
        /// <summary>
        /// The flow's running status, which indicates whether the flow is running normally or completed, etc.
        /// </summary>
        /// <value>The flow's running status, which indicates whether the flow is running normally or completed, etc.</value>
        [DataMember(Name="flowStatus", EmitDefaultValue=false)]
        public FlowStatusEnum? FlowStatus { get; set; }
        /// <summary>
        /// Whether the flow achieved its outcome. Only present once the flow has ended.
        /// </summary>
        /// <value>Whether the flow achieved its outcome. Only present once the flow has ended.</value>
        [DataMember(Name="flowOutcomeValue", EmitDefaultValue=false)]
        public FlowOutcomeValueEnum? FlowOutcomeValue { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="BusinessProcessFlowExecution" /> class.
        /// </summary>
        /// <param name="Id">The flow execution ID.</param>
        /// <param name="Name">Name.</param>
        /// <param name="FlowVersion">The version of the flow that was launched..</param>
        /// <param name="FlowIsDebug">Whether the flow was launched as a test..</param>
        /// <param name="InvokingUser">The user that launched the flow. Not present if an OAuth client launched it with a client credentials grant..</param>
        /// <param name="InvokingOauthClient">The OAuth client that made the launch request, if there was one..</param>
        /// <param name="FlowInstanceName">The name the launch gave this flow instance, if it gave one..</param>
        /// <param name="Conversation">The conversation to which this flow execution is related, if the launch named one..</param>
        /// <param name="DateStarted">The time the flow was launched. Date and time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss.SSSZ.</param>
        /// <param name="FlowStatus">The flow&#39;s running status, which indicates whether the flow is running normally or completed, etc..</param>
        /// <param name="DateEnded">The time the flow ended. Only present once the flow has ended. Date and time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss.SSSZ.</param>
        /// <param name="FlowOutcomeValue">Whether the flow achieved its outcome. Only present once the flow has ended..</param>
        /// <param name="FlowErrorInfo">Additional information if the flow is in error or has failed..</param>
        /// <param name="OutputData">The current values of the flow&#39;s output variables, by variable name, whatever state the flow is in. While the flow is running, they can still change..</param>
        public BusinessProcessFlowExecution(string Id = null, string Name = null, DomainEntityRef FlowVersion = null, bool? FlowIsDebug = null, DomainEntityRef InvokingUser = null, DomainEntityRef InvokingOauthClient = null, string FlowInstanceName = null, DomainEntityRef Conversation = null, DateTime? DateStarted = null, FlowStatusEnum? FlowStatus = null, DateTime? DateEnded = null, FlowOutcomeValueEnum? FlowOutcomeValue = null, ErrorBody FlowErrorInfo = null, Dictionary<string, Object> OutputData = null)
        {
            this.Id = Id;
            this.Name = Name;
            this.FlowVersion = FlowVersion;
            this.FlowIsDebug = FlowIsDebug;
            this.InvokingUser = InvokingUser;
            this.InvokingOauthClient = InvokingOauthClient;
            this.FlowInstanceName = FlowInstanceName;
            this.Conversation = Conversation;
            this.DateStarted = DateStarted;
            this.FlowStatus = FlowStatus;
            this.DateEnded = DateEnded;
            this.FlowOutcomeValue = FlowOutcomeValue;
            this.FlowErrorInfo = FlowErrorInfo;
            this.OutputData = OutputData;
            
        }
        


        /// <summary>
        /// The flow execution ID
        /// </summary>
        /// <value>The flow execution ID</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// The version of the flow that was launched.
        /// </summary>
        /// <value>The version of the flow that was launched.</value>
        [DataMember(Name="flowVersion", EmitDefaultValue=false)]
        public DomainEntityRef FlowVersion { get; set; }



        /// <summary>
        /// Whether the flow was launched as a test.
        /// </summary>
        /// <value>Whether the flow was launched as a test.</value>
        [DataMember(Name="flowIsDebug", EmitDefaultValue=false)]
        public bool? FlowIsDebug { get; set; }



        /// <summary>
        /// The user that launched the flow. Not present if an OAuth client launched it with a client credentials grant.
        /// </summary>
        /// <value>The user that launched the flow. Not present if an OAuth client launched it with a client credentials grant.</value>
        [DataMember(Name="invokingUser", EmitDefaultValue=false)]
        public DomainEntityRef InvokingUser { get; set; }



        /// <summary>
        /// The OAuth client that made the launch request, if there was one.
        /// </summary>
        /// <value>The OAuth client that made the launch request, if there was one.</value>
        [DataMember(Name="invokingOauthClient", EmitDefaultValue=false)]
        public DomainEntityRef InvokingOauthClient { get; set; }



        /// <summary>
        /// The name the launch gave this flow instance, if it gave one.
        /// </summary>
        /// <value>The name the launch gave this flow instance, if it gave one.</value>
        [DataMember(Name="flowInstanceName", EmitDefaultValue=false)]
        public string FlowInstanceName { get; set; }



        /// <summary>
        /// The conversation to which this flow execution is related, if the launch named one.
        /// </summary>
        /// <value>The conversation to which this flow execution is related, if the launch named one.</value>
        [DataMember(Name="conversation", EmitDefaultValue=false)]
        public DomainEntityRef Conversation { get; set; }



        /// <summary>
        /// The time the flow was launched. Date and time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss.SSSZ
        /// </summary>
        /// <value>The time the flow was launched. Date and time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss.SSSZ</value>
        [DataMember(Name="dateStarted", EmitDefaultValue=false)]
        public DateTime? DateStarted { get; set; }





        /// <summary>
        /// The time the flow ended. Only present once the flow has ended. Date and time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss.SSSZ
        /// </summary>
        /// <value>The time the flow ended. Only present once the flow has ended. Date and time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss.SSSZ</value>
        [DataMember(Name="dateEnded", EmitDefaultValue=false)]
        public DateTime? DateEnded { get; set; }





        /// <summary>
        /// Additional information if the flow is in error or has failed.
        /// </summary>
        /// <value>Additional information if the flow is in error or has failed.</value>
        [DataMember(Name="flowErrorInfo", EmitDefaultValue=false)]
        public ErrorBody FlowErrorInfo { get; set; }



        /// <summary>
        /// The current values of the flow&#39;s output variables, by variable name, whatever state the flow is in. While the flow is running, they can still change.
        /// </summary>
        /// <value>The current values of the flow&#39;s output variables, by variable name, whatever state the flow is in. While the flow is running, they can still change.</value>
        [DataMember(Name="outputData", EmitDefaultValue=false)]
        public Dictionary<string, Object> OutputData { get; set; }



        /// <summary>
        /// The URI for this object
        /// </summary>
        /// <value>The URI for this object</value>
        [DataMember(Name="selfUri", EmitDefaultValue=false)]
        public string SelfUri { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BusinessProcessFlowExecution {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  FlowVersion: ").Append(FlowVersion).Append("\n");
            sb.Append("  FlowIsDebug: ").Append(FlowIsDebug).Append("\n");
            sb.Append("  InvokingUser: ").Append(InvokingUser).Append("\n");
            sb.Append("  InvokingOauthClient: ").Append(InvokingOauthClient).Append("\n");
            sb.Append("  FlowInstanceName: ").Append(FlowInstanceName).Append("\n");
            sb.Append("  Conversation: ").Append(Conversation).Append("\n");
            sb.Append("  DateStarted: ").Append(DateStarted).Append("\n");
            sb.Append("  FlowStatus: ").Append(FlowStatus).Append("\n");
            sb.Append("  DateEnded: ").Append(DateEnded).Append("\n");
            sb.Append("  FlowOutcomeValue: ").Append(FlowOutcomeValue).Append("\n");
            sb.Append("  FlowErrorInfo: ").Append(FlowErrorInfo).Append("\n");
            sb.Append("  OutputData: ").Append(OutputData).Append("\n");
            sb.Append("  SelfUri: ").Append(SelfUri).Append("\n");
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
            return this.Equals(obj as BusinessProcessFlowExecution);
        }

        /// <summary>
        /// Returns true if BusinessProcessFlowExecution instances are equal
        /// </summary>
        /// <param name="other">Instance of BusinessProcessFlowExecution to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(BusinessProcessFlowExecution other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Id == other.Id ||
                    this.Id != null &&
                    this.Id.Equals(other.Id)
                ) &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
                ) &&
                (
                    this.FlowVersion == other.FlowVersion ||
                    this.FlowVersion != null &&
                    this.FlowVersion.Equals(other.FlowVersion)
                ) &&
                (
                    this.FlowIsDebug == other.FlowIsDebug ||
                    this.FlowIsDebug != null &&
                    this.FlowIsDebug.Equals(other.FlowIsDebug)
                ) &&
                (
                    this.InvokingUser == other.InvokingUser ||
                    this.InvokingUser != null &&
                    this.InvokingUser.Equals(other.InvokingUser)
                ) &&
                (
                    this.InvokingOauthClient == other.InvokingOauthClient ||
                    this.InvokingOauthClient != null &&
                    this.InvokingOauthClient.Equals(other.InvokingOauthClient)
                ) &&
                (
                    this.FlowInstanceName == other.FlowInstanceName ||
                    this.FlowInstanceName != null &&
                    this.FlowInstanceName.Equals(other.FlowInstanceName)
                ) &&
                (
                    this.Conversation == other.Conversation ||
                    this.Conversation != null &&
                    this.Conversation.Equals(other.Conversation)
                ) &&
                (
                    this.DateStarted == other.DateStarted ||
                    this.DateStarted != null &&
                    this.DateStarted.Equals(other.DateStarted)
                ) &&
                (
                    this.FlowStatus == other.FlowStatus ||
                    this.FlowStatus != null &&
                    this.FlowStatus.Equals(other.FlowStatus)
                ) &&
                (
                    this.DateEnded == other.DateEnded ||
                    this.DateEnded != null &&
                    this.DateEnded.Equals(other.DateEnded)
                ) &&
                (
                    this.FlowOutcomeValue == other.FlowOutcomeValue ||
                    this.FlowOutcomeValue != null &&
                    this.FlowOutcomeValue.Equals(other.FlowOutcomeValue)
                ) &&
                (
                    this.FlowErrorInfo == other.FlowErrorInfo ||
                    this.FlowErrorInfo != null &&
                    this.FlowErrorInfo.Equals(other.FlowErrorInfo)
                ) &&
                (
                    this.OutputData == other.OutputData ||
                    this.OutputData != null &&
                    this.OutputData.SequenceEqual(other.OutputData)
                ) &&
                (
                    this.SelfUri == other.SelfUri ||
                    this.SelfUri != null &&
                    this.SelfUri.Equals(other.SelfUri)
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
                if (this.Id != null)
                    hash = hash * 59 + this.Id.GetHashCode();

                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                if (this.FlowVersion != null)
                    hash = hash * 59 + this.FlowVersion.GetHashCode();

                if (this.FlowIsDebug != null)
                    hash = hash * 59 + this.FlowIsDebug.GetHashCode();

                if (this.InvokingUser != null)
                    hash = hash * 59 + this.InvokingUser.GetHashCode();

                if (this.InvokingOauthClient != null)
                    hash = hash * 59 + this.InvokingOauthClient.GetHashCode();

                if (this.FlowInstanceName != null)
                    hash = hash * 59 + this.FlowInstanceName.GetHashCode();

                if (this.Conversation != null)
                    hash = hash * 59 + this.Conversation.GetHashCode();

                if (this.DateStarted != null)
                    hash = hash * 59 + this.DateStarted.GetHashCode();

                if (this.FlowStatus != null)
                    hash = hash * 59 + this.FlowStatus.GetHashCode();

                if (this.DateEnded != null)
                    hash = hash * 59 + this.DateEnded.GetHashCode();

                if (this.FlowOutcomeValue != null)
                    hash = hash * 59 + this.FlowOutcomeValue.GetHashCode();

                if (this.FlowErrorInfo != null)
                    hash = hash * 59 + this.FlowErrorInfo.GetHashCode();

                if (this.OutputData != null)
                    hash = hash * 59 + this.OutputData.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
