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
    /// CampaignDiagnosticCurrentState
    /// </summary>
    [DataContract]
    public partial class CampaignDiagnosticCurrentState :  IEquatable<CampaignDiagnosticCurrentState>
    {
        /// <summary>
        /// The current status of the campaign
        /// </summary>
        /// <value>The current status of the campaign</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum CampaignStatusEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum On for "on"
            /// </summary>
            [EnumMember(Value = "on")]
            On,
            
            /// <summary>
            /// Enum Stopping for "stopping"
            /// </summary>
            [EnumMember(Value = "stopping")]
            Stopping,
            
            /// <summary>
            /// Enum Off for "off"
            /// </summary>
            [EnumMember(Value = "off")]
            Off,
            
            /// <summary>
            /// Enum Complete for "complete"
            /// </summary>
            [EnumMember(Value = "complete")]
            Complete,
            
            /// <summary>
            /// Enum Invalid for "invalid"
            /// </summary>
            [EnumMember(Value = "invalid")]
            Invalid,
            
            /// <summary>
            /// Enum ForcedOff for "forced_off"
            /// </summary>
            [EnumMember(Value = "forced_off")]
            ForcedOff,
            
            /// <summary>
            /// Enum ForcedStopping for "forced_stopping"
            /// </summary>
            [EnumMember(Value = "forced_stopping")]
            ForcedStopping
        }
        /// <summary>
        /// The dialing mode of the campaign
        /// </summary>
        /// <value>The dialing mode of the campaign</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum DialingModeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Agentless for "agentless"
            /// </summary>
            [EnumMember(Value = "agentless")]
            Agentless,
            
            /// <summary>
            /// Enum Preview for "preview"
            /// </summary>
            [EnumMember(Value = "preview")]
            Preview,
            
            /// <summary>
            /// Enum Power for "power"
            /// </summary>
            [EnumMember(Value = "power")]
            Power,
            
            /// <summary>
            /// Enum Predictive for "predictive"
            /// </summary>
            [EnumMember(Value = "predictive")]
            Predictive,
            
            /// <summary>
            /// Enum Progressive for "progressive"
            /// </summary>
            [EnumMember(Value = "progressive")]
            Progressive,
            
            /// <summary>
            /// Enum External for "external"
            /// </summary>
            [EnumMember(Value = "external")]
            External
        }
        /// <summary>
        /// The current status of the campaign
        /// </summary>
        /// <value>The current status of the campaign</value>
        [DataMember(Name="campaignStatus", EmitDefaultValue=false)]
        public CampaignStatusEnum? CampaignStatus { get; set; }
        /// <summary>
        /// The dialing mode of the campaign
        /// </summary>
        /// <value>The dialing mode of the campaign</value>
        [DataMember(Name="dialingMode", EmitDefaultValue=false)]
        public DialingModeEnum? DialingMode { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignDiagnosticCurrentState" /> class.
        /// </summary>
        /// <param name="Campaign">The campaign for which this is the current diagnostic state.</param>
        /// <param name="Date">The timestamp when this state was captured. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="Division">The division this campaign belongs to.</param>
        /// <param name="CampaignStatus">The current status of the campaign.</param>
        /// <param name="DialingMode">The dialing mode of the campaign.</param>
        /// <param name="AlwaysRunning">Whether this campaign is set to always run.</param>
        /// <param name="ConfiguredAbandonRate">The configured abandon rate for this campaign.</param>
        /// <param name="InSchedule">Whether the campaign is executed by Schedule.</param>
        /// <param name="InSequence">Whether the campaign is part of a sequence.</param>
        /// <param name="WaitingForAgents">Whether the campaign is waiting for agents.</param>
        /// <param name="WaitingForContacts">Whether the campaign is waiting for contacts.</param>
        /// <param name="WaitingForLines">Whether the campaign is waiting for lines.</param>
        /// <param name="WarnThresholdCPS">Whether the campaign is at the warning threshold for calls per second.</param>
        /// <param name="WarnMaxCallsPerAgentAlarm">Whether the campaign triggered the max calls per agent alarm.</param>
        /// <param name="ConfiguredCallsPerAgent">The configured calls per agent for this campaign.</param>
        /// <param name="SharedList">Whether the contact list is shared across campaigns.</param>
        /// <param name="OperationalAlert">Operational alert for this campaign is ON.</param>
        /// <param name="ConfigurationAlert">Configuration alert for this campaign is ON.</param>
        /// <param name="RelativeWeight">Relative weight of this campaign in dynamic line balancing.</param>
        /// <param name="OutboundLineCount">The number of outbound lines to be concurrently dialed.</param>
        /// <param name="ValidationReport">Structured validation results categorized into informational messages, operational alerts, and configuration alerts.</param>
        public CampaignDiagnosticCurrentState(AddressableEntityRef Campaign = null, DateTime? Date = null, AddressableEntityRef Division = null, CampaignStatusEnum? CampaignStatus = null, DialingModeEnum? DialingMode = null, bool? AlwaysRunning = null, double? ConfiguredAbandonRate = null, bool? InSchedule = null, bool? InSequence = null, bool? WaitingForAgents = null, bool? WaitingForContacts = null, bool? WaitingForLines = null, bool? WarnThresholdCPS = null, bool? WarnMaxCallsPerAgentAlarm = null, double? ConfiguredCallsPerAgent = null, bool? SharedList = null, bool? OperationalAlert = null, bool? ConfigurationAlert = null, int? RelativeWeight = null, int? OutboundLineCount = null, CampaignDiagnosticValidationReport ValidationReport = null)
        {
            this.Campaign = Campaign;
            this.Date = Date;
            this.Division = Division;
            this.CampaignStatus = CampaignStatus;
            this.DialingMode = DialingMode;
            this.AlwaysRunning = AlwaysRunning;
            this.ConfiguredAbandonRate = ConfiguredAbandonRate;
            this.InSchedule = InSchedule;
            this.InSequence = InSequence;
            this.WaitingForAgents = WaitingForAgents;
            this.WaitingForContacts = WaitingForContacts;
            this.WaitingForLines = WaitingForLines;
            this.WarnThresholdCPS = WarnThresholdCPS;
            this.WarnMaxCallsPerAgentAlarm = WarnMaxCallsPerAgentAlarm;
            this.ConfiguredCallsPerAgent = ConfiguredCallsPerAgent;
            this.SharedList = SharedList;
            this.OperationalAlert = OperationalAlert;
            this.ConfigurationAlert = ConfigurationAlert;
            this.RelativeWeight = RelativeWeight;
            this.OutboundLineCount = OutboundLineCount;
            this.ValidationReport = ValidationReport;
            
        }
        


        /// <summary>
        /// The campaign for which this is the current diagnostic state
        /// </summary>
        /// <value>The campaign for which this is the current diagnostic state</value>
        [DataMember(Name="campaign", EmitDefaultValue=false)]
        public AddressableEntityRef Campaign { get; set; }



        /// <summary>
        /// The timestamp when this state was captured. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>The timestamp when this state was captured. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="date", EmitDefaultValue=false)]
        public DateTime? Date { get; set; }



        /// <summary>
        /// The division this campaign belongs to
        /// </summary>
        /// <value>The division this campaign belongs to</value>
        [DataMember(Name="division", EmitDefaultValue=false)]
        public AddressableEntityRef Division { get; set; }







        /// <summary>
        /// Whether this campaign is set to always run
        /// </summary>
        /// <value>Whether this campaign is set to always run</value>
        [DataMember(Name="alwaysRunning", EmitDefaultValue=false)]
        public bool? AlwaysRunning { get; set; }



        /// <summary>
        /// The configured abandon rate for this campaign
        /// </summary>
        /// <value>The configured abandon rate for this campaign</value>
        [DataMember(Name="configuredAbandonRate", EmitDefaultValue=false)]
        public double? ConfiguredAbandonRate { get; set; }



        /// <summary>
        /// Whether the campaign is executed by Schedule
        /// </summary>
        /// <value>Whether the campaign is executed by Schedule</value>
        [DataMember(Name="inSchedule", EmitDefaultValue=false)]
        public bool? InSchedule { get; set; }



        /// <summary>
        /// Whether the campaign is part of a sequence
        /// </summary>
        /// <value>Whether the campaign is part of a sequence</value>
        [DataMember(Name="inSequence", EmitDefaultValue=false)]
        public bool? InSequence { get; set; }



        /// <summary>
        /// Whether the campaign is waiting for agents
        /// </summary>
        /// <value>Whether the campaign is waiting for agents</value>
        [DataMember(Name="waitingForAgents", EmitDefaultValue=false)]
        public bool? WaitingForAgents { get; set; }



        /// <summary>
        /// Whether the campaign is waiting for contacts
        /// </summary>
        /// <value>Whether the campaign is waiting for contacts</value>
        [DataMember(Name="waitingForContacts", EmitDefaultValue=false)]
        public bool? WaitingForContacts { get; set; }



        /// <summary>
        /// Whether the campaign is waiting for lines
        /// </summary>
        /// <value>Whether the campaign is waiting for lines</value>
        [DataMember(Name="waitingForLines", EmitDefaultValue=false)]
        public bool? WaitingForLines { get; set; }



        /// <summary>
        /// Whether the campaign is at the warning threshold for calls per second
        /// </summary>
        /// <value>Whether the campaign is at the warning threshold for calls per second</value>
        [DataMember(Name="warnThresholdCPS", EmitDefaultValue=false)]
        public bool? WarnThresholdCPS { get; set; }



        /// <summary>
        /// Whether the campaign triggered the max calls per agent alarm
        /// </summary>
        /// <value>Whether the campaign triggered the max calls per agent alarm</value>
        [DataMember(Name="warnMaxCallsPerAgentAlarm", EmitDefaultValue=false)]
        public bool? WarnMaxCallsPerAgentAlarm { get; set; }



        /// <summary>
        /// The configured calls per agent for this campaign
        /// </summary>
        /// <value>The configured calls per agent for this campaign</value>
        [DataMember(Name="configuredCallsPerAgent", EmitDefaultValue=false)]
        public double? ConfiguredCallsPerAgent { get; set; }



        /// <summary>
        /// Whether the contact list is shared across campaigns
        /// </summary>
        /// <value>Whether the contact list is shared across campaigns</value>
        [DataMember(Name="sharedList", EmitDefaultValue=false)]
        public bool? SharedList { get; set; }



        /// <summary>
        /// Operational alert for this campaign is ON
        /// </summary>
        /// <value>Operational alert for this campaign is ON</value>
        [DataMember(Name="operationalAlert", EmitDefaultValue=false)]
        public bool? OperationalAlert { get; set; }



        /// <summary>
        /// Configuration alert for this campaign is ON
        /// </summary>
        /// <value>Configuration alert for this campaign is ON</value>
        [DataMember(Name="configurationAlert", EmitDefaultValue=false)]
        public bool? ConfigurationAlert { get; set; }



        /// <summary>
        /// Relative weight of this campaign in dynamic line balancing
        /// </summary>
        /// <value>Relative weight of this campaign in dynamic line balancing</value>
        [DataMember(Name="relativeWeight", EmitDefaultValue=false)]
        public int? RelativeWeight { get; set; }



        /// <summary>
        /// The number of outbound lines to be concurrently dialed
        /// </summary>
        /// <value>The number of outbound lines to be concurrently dialed</value>
        [DataMember(Name="outboundLineCount", EmitDefaultValue=false)]
        public int? OutboundLineCount { get; set; }



        /// <summary>
        /// Structured validation results categorized into informational messages, operational alerts, and configuration alerts
        /// </summary>
        /// <value>Structured validation results categorized into informational messages, operational alerts, and configuration alerts</value>
        [DataMember(Name="validationReport", EmitDefaultValue=false)]
        public CampaignDiagnosticValidationReport ValidationReport { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CampaignDiagnosticCurrentState {\n");

            sb.Append("  Campaign: ").Append(Campaign).Append("\n");
            sb.Append("  Date: ").Append(Date).Append("\n");
            sb.Append("  Division: ").Append(Division).Append("\n");
            sb.Append("  CampaignStatus: ").Append(CampaignStatus).Append("\n");
            sb.Append("  DialingMode: ").Append(DialingMode).Append("\n");
            sb.Append("  AlwaysRunning: ").Append(AlwaysRunning).Append("\n");
            sb.Append("  ConfiguredAbandonRate: ").Append(ConfiguredAbandonRate).Append("\n");
            sb.Append("  InSchedule: ").Append(InSchedule).Append("\n");
            sb.Append("  InSequence: ").Append(InSequence).Append("\n");
            sb.Append("  WaitingForAgents: ").Append(WaitingForAgents).Append("\n");
            sb.Append("  WaitingForContacts: ").Append(WaitingForContacts).Append("\n");
            sb.Append("  WaitingForLines: ").Append(WaitingForLines).Append("\n");
            sb.Append("  WarnThresholdCPS: ").Append(WarnThresholdCPS).Append("\n");
            sb.Append("  WarnMaxCallsPerAgentAlarm: ").Append(WarnMaxCallsPerAgentAlarm).Append("\n");
            sb.Append("  ConfiguredCallsPerAgent: ").Append(ConfiguredCallsPerAgent).Append("\n");
            sb.Append("  SharedList: ").Append(SharedList).Append("\n");
            sb.Append("  OperationalAlert: ").Append(OperationalAlert).Append("\n");
            sb.Append("  ConfigurationAlert: ").Append(ConfigurationAlert).Append("\n");
            sb.Append("  RelativeWeight: ").Append(RelativeWeight).Append("\n");
            sb.Append("  OutboundLineCount: ").Append(OutboundLineCount).Append("\n");
            sb.Append("  ValidationReport: ").Append(ValidationReport).Append("\n");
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
            return this.Equals(obj as CampaignDiagnosticCurrentState);
        }

        /// <summary>
        /// Returns true if CampaignDiagnosticCurrentState instances are equal
        /// </summary>
        /// <param name="other">Instance of CampaignDiagnosticCurrentState to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CampaignDiagnosticCurrentState other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Campaign == other.Campaign ||
                    this.Campaign != null &&
                    this.Campaign.Equals(other.Campaign)
                ) &&
                (
                    this.Date == other.Date ||
                    this.Date != null &&
                    this.Date.Equals(other.Date)
                ) &&
                (
                    this.Division == other.Division ||
                    this.Division != null &&
                    this.Division.Equals(other.Division)
                ) &&
                (
                    this.CampaignStatus == other.CampaignStatus ||
                    this.CampaignStatus != null &&
                    this.CampaignStatus.Equals(other.CampaignStatus)
                ) &&
                (
                    this.DialingMode == other.DialingMode ||
                    this.DialingMode != null &&
                    this.DialingMode.Equals(other.DialingMode)
                ) &&
                (
                    this.AlwaysRunning == other.AlwaysRunning ||
                    this.AlwaysRunning != null &&
                    this.AlwaysRunning.Equals(other.AlwaysRunning)
                ) &&
                (
                    this.ConfiguredAbandonRate == other.ConfiguredAbandonRate ||
                    this.ConfiguredAbandonRate != null &&
                    this.ConfiguredAbandonRate.Equals(other.ConfiguredAbandonRate)
                ) &&
                (
                    this.InSchedule == other.InSchedule ||
                    this.InSchedule != null &&
                    this.InSchedule.Equals(other.InSchedule)
                ) &&
                (
                    this.InSequence == other.InSequence ||
                    this.InSequence != null &&
                    this.InSequence.Equals(other.InSequence)
                ) &&
                (
                    this.WaitingForAgents == other.WaitingForAgents ||
                    this.WaitingForAgents != null &&
                    this.WaitingForAgents.Equals(other.WaitingForAgents)
                ) &&
                (
                    this.WaitingForContacts == other.WaitingForContacts ||
                    this.WaitingForContacts != null &&
                    this.WaitingForContacts.Equals(other.WaitingForContacts)
                ) &&
                (
                    this.WaitingForLines == other.WaitingForLines ||
                    this.WaitingForLines != null &&
                    this.WaitingForLines.Equals(other.WaitingForLines)
                ) &&
                (
                    this.WarnThresholdCPS == other.WarnThresholdCPS ||
                    this.WarnThresholdCPS != null &&
                    this.WarnThresholdCPS.Equals(other.WarnThresholdCPS)
                ) &&
                (
                    this.WarnMaxCallsPerAgentAlarm == other.WarnMaxCallsPerAgentAlarm ||
                    this.WarnMaxCallsPerAgentAlarm != null &&
                    this.WarnMaxCallsPerAgentAlarm.Equals(other.WarnMaxCallsPerAgentAlarm)
                ) &&
                (
                    this.ConfiguredCallsPerAgent == other.ConfiguredCallsPerAgent ||
                    this.ConfiguredCallsPerAgent != null &&
                    this.ConfiguredCallsPerAgent.Equals(other.ConfiguredCallsPerAgent)
                ) &&
                (
                    this.SharedList == other.SharedList ||
                    this.SharedList != null &&
                    this.SharedList.Equals(other.SharedList)
                ) &&
                (
                    this.OperationalAlert == other.OperationalAlert ||
                    this.OperationalAlert != null &&
                    this.OperationalAlert.Equals(other.OperationalAlert)
                ) &&
                (
                    this.ConfigurationAlert == other.ConfigurationAlert ||
                    this.ConfigurationAlert != null &&
                    this.ConfigurationAlert.Equals(other.ConfigurationAlert)
                ) &&
                (
                    this.RelativeWeight == other.RelativeWeight ||
                    this.RelativeWeight != null &&
                    this.RelativeWeight.Equals(other.RelativeWeight)
                ) &&
                (
                    this.OutboundLineCount == other.OutboundLineCount ||
                    this.OutboundLineCount != null &&
                    this.OutboundLineCount.Equals(other.OutboundLineCount)
                ) &&
                (
                    this.ValidationReport == other.ValidationReport ||
                    this.ValidationReport != null &&
                    this.ValidationReport.Equals(other.ValidationReport)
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
                if (this.Campaign != null)
                    hash = hash * 59 + this.Campaign.GetHashCode();

                if (this.Date != null)
                    hash = hash * 59 + this.Date.GetHashCode();

                if (this.Division != null)
                    hash = hash * 59 + this.Division.GetHashCode();

                if (this.CampaignStatus != null)
                    hash = hash * 59 + this.CampaignStatus.GetHashCode();

                if (this.DialingMode != null)
                    hash = hash * 59 + this.DialingMode.GetHashCode();

                if (this.AlwaysRunning != null)
                    hash = hash * 59 + this.AlwaysRunning.GetHashCode();

                if (this.ConfiguredAbandonRate != null)
                    hash = hash * 59 + this.ConfiguredAbandonRate.GetHashCode();

                if (this.InSchedule != null)
                    hash = hash * 59 + this.InSchedule.GetHashCode();

                if (this.InSequence != null)
                    hash = hash * 59 + this.InSequence.GetHashCode();

                if (this.WaitingForAgents != null)
                    hash = hash * 59 + this.WaitingForAgents.GetHashCode();

                if (this.WaitingForContacts != null)
                    hash = hash * 59 + this.WaitingForContacts.GetHashCode();

                if (this.WaitingForLines != null)
                    hash = hash * 59 + this.WaitingForLines.GetHashCode();

                if (this.WarnThresholdCPS != null)
                    hash = hash * 59 + this.WarnThresholdCPS.GetHashCode();

                if (this.WarnMaxCallsPerAgentAlarm != null)
                    hash = hash * 59 + this.WarnMaxCallsPerAgentAlarm.GetHashCode();

                if (this.ConfiguredCallsPerAgent != null)
                    hash = hash * 59 + this.ConfiguredCallsPerAgent.GetHashCode();

                if (this.SharedList != null)
                    hash = hash * 59 + this.SharedList.GetHashCode();

                if (this.OperationalAlert != null)
                    hash = hash * 59 + this.OperationalAlert.GetHashCode();

                if (this.ConfigurationAlert != null)
                    hash = hash * 59 + this.ConfigurationAlert.GetHashCode();

                if (this.RelativeWeight != null)
                    hash = hash * 59 + this.RelativeWeight.GetHashCode();

                if (this.OutboundLineCount != null)
                    hash = hash * 59 + this.OutboundLineCount.GetHashCode();

                if (this.ValidationReport != null)
                    hash = hash * 59 + this.ValidationReport.GetHashCode();

                return hash;
            }
        }
    }

}
