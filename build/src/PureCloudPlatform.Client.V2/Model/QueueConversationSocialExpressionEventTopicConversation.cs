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
    /// QueueConversationSocialExpressionEventTopicConversation
    /// </summary>
    [DataContract]
    public partial class QueueConversationSocialExpressionEventTopicConversation :  IEquatable<QueueConversationSocialExpressionEventTopicConversation>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QueueConversationSocialExpressionEventTopicConversation" /> class.
        /// </summary>
        /// <param name="Id">Id.</param>
        /// <param name="MaxParticipants">MaxParticipants.</param>
        /// <param name="Participants">Participants.</param>
        /// <param name="RecentTransfers">RecentTransfers.</param>
        /// <param name="RecordingState">RecordingState.</param>
        /// <param name="Address">Address.</param>
        /// <param name="ExternalTag">ExternalTag.</param>
        /// <param name="UtilizationLabelId">UtilizationLabelId.</param>
        /// <param name="AccessAttributes">AccessAttributes.</param>
        /// <param name="SecurePause">SecurePause.</param>
        /// <param name="InactivityTimeout">InactivityTimeout.</param>
        /// <param name="AssociatedConversation">AssociatedConversation.</param>
        /// <param name="ConsultationConversations">ConsultationConversations.</param>
        /// <param name="Divisions">Divisions.</param>
        public QueueConversationSocialExpressionEventTopicConversation(string Id = null, long? MaxParticipants = null, List<QueueConversationSocialExpressionEventTopicParticipant> Participants = null, List<QueueConversationSocialExpressionEventTopicTransferResponse> RecentTransfers = null, string RecordingState = null, string Address = null, string ExternalTag = null, string UtilizationLabelId = null, List<string> AccessAttributes = null, bool? SecurePause = null, DateTime? InactivityTimeout = null, QueueConversationSocialExpressionEventTopicDomainEntityRef AssociatedConversation = null, List<QueueConversationSocialExpressionEventTopicDomainEntityRef> ConsultationConversations = null, List<QueueConversationSocialExpressionEventTopicConversationDivisionMembership> Divisions = null)
        {
            this.Id = Id;
            this.MaxParticipants = MaxParticipants;
            this.Participants = Participants;
            this.RecentTransfers = RecentTransfers;
            this.RecordingState = RecordingState;
            this.Address = Address;
            this.ExternalTag = ExternalTag;
            this.UtilizationLabelId = UtilizationLabelId;
            this.AccessAttributes = AccessAttributes;
            this.SecurePause = SecurePause;
            this.InactivityTimeout = InactivityTimeout;
            this.AssociatedConversation = AssociatedConversation;
            this.ConsultationConversations = ConsultationConversations;
            this.Divisions = Divisions;
            
        }
        


        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// Gets or Sets MaxParticipants
        /// </summary>
        [DataMember(Name="maxParticipants", EmitDefaultValue=false)]
        public long? MaxParticipants { get; set; }



        /// <summary>
        /// Gets or Sets Participants
        /// </summary>
        [DataMember(Name="participants", EmitDefaultValue=false)]
        public List<QueueConversationSocialExpressionEventTopicParticipant> Participants { get; set; }



        /// <summary>
        /// Gets or Sets RecentTransfers
        /// </summary>
        [DataMember(Name="recentTransfers", EmitDefaultValue=false)]
        public List<QueueConversationSocialExpressionEventTopicTransferResponse> RecentTransfers { get; set; }



        /// <summary>
        /// Gets or Sets RecordingState
        /// </summary>
        [DataMember(Name="recordingState", EmitDefaultValue=false)]
        public string RecordingState { get; set; }



        /// <summary>
        /// Gets or Sets Address
        /// </summary>
        [DataMember(Name="address", EmitDefaultValue=false)]
        public string Address { get; set; }



        /// <summary>
        /// Gets or Sets ExternalTag
        /// </summary>
        [DataMember(Name="externalTag", EmitDefaultValue=false)]
        public string ExternalTag { get; set; }



        /// <summary>
        /// Gets or Sets UtilizationLabelId
        /// </summary>
        [DataMember(Name="utilizationLabelId", EmitDefaultValue=false)]
        public string UtilizationLabelId { get; set; }



        /// <summary>
        /// Gets or Sets AccessAttributes
        /// </summary>
        [DataMember(Name="accessAttributes", EmitDefaultValue=false)]
        public List<string> AccessAttributes { get; set; }



        /// <summary>
        /// Gets or Sets SecurePause
        /// </summary>
        [DataMember(Name="securePause", EmitDefaultValue=false)]
        public bool? SecurePause { get; set; }



        /// <summary>
        /// Gets or Sets InactivityTimeout
        /// </summary>
        [DataMember(Name="inactivityTimeout", EmitDefaultValue=false)]
        public DateTime? InactivityTimeout { get; set; }



        /// <summary>
        /// Gets or Sets AssociatedConversation
        /// </summary>
        [DataMember(Name="associatedConversation", EmitDefaultValue=false)]
        public QueueConversationSocialExpressionEventTopicDomainEntityRef AssociatedConversation { get; set; }



        /// <summary>
        /// Gets or Sets ConsultationConversations
        /// </summary>
        [DataMember(Name="consultationConversations", EmitDefaultValue=false)]
        public List<QueueConversationSocialExpressionEventTopicDomainEntityRef> ConsultationConversations { get; set; }



        /// <summary>
        /// Gets or Sets Divisions
        /// </summary>
        [DataMember(Name="divisions", EmitDefaultValue=false)]
        public List<QueueConversationSocialExpressionEventTopicConversationDivisionMembership> Divisions { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class QueueConversationSocialExpressionEventTopicConversation {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  MaxParticipants: ").Append(MaxParticipants).Append("\n");
            sb.Append("  Participants: ").Append(Participants).Append("\n");
            sb.Append("  RecentTransfers: ").Append(RecentTransfers).Append("\n");
            sb.Append("  RecordingState: ").Append(RecordingState).Append("\n");
            sb.Append("  Address: ").Append(Address).Append("\n");
            sb.Append("  ExternalTag: ").Append(ExternalTag).Append("\n");
            sb.Append("  UtilizationLabelId: ").Append(UtilizationLabelId).Append("\n");
            sb.Append("  AccessAttributes: ").Append(AccessAttributes).Append("\n");
            sb.Append("  SecurePause: ").Append(SecurePause).Append("\n");
            sb.Append("  InactivityTimeout: ").Append(InactivityTimeout).Append("\n");
            sb.Append("  AssociatedConversation: ").Append(AssociatedConversation).Append("\n");
            sb.Append("  ConsultationConversations: ").Append(ConsultationConversations).Append("\n");
            sb.Append("  Divisions: ").Append(Divisions).Append("\n");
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
            return this.Equals(obj as QueueConversationSocialExpressionEventTopicConversation);
        }

        /// <summary>
        /// Returns true if QueueConversationSocialExpressionEventTopicConversation instances are equal
        /// </summary>
        /// <param name="other">Instance of QueueConversationSocialExpressionEventTopicConversation to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(QueueConversationSocialExpressionEventTopicConversation other)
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
                    this.MaxParticipants == other.MaxParticipants ||
                    this.MaxParticipants != null &&
                    this.MaxParticipants.Equals(other.MaxParticipants)
                ) &&
                (
                    this.Participants == other.Participants ||
                    this.Participants != null &&
                    this.Participants.SequenceEqual(other.Participants)
                ) &&
                (
                    this.RecentTransfers == other.RecentTransfers ||
                    this.RecentTransfers != null &&
                    this.RecentTransfers.SequenceEqual(other.RecentTransfers)
                ) &&
                (
                    this.RecordingState == other.RecordingState ||
                    this.RecordingState != null &&
                    this.RecordingState.Equals(other.RecordingState)
                ) &&
                (
                    this.Address == other.Address ||
                    this.Address != null &&
                    this.Address.Equals(other.Address)
                ) &&
                (
                    this.ExternalTag == other.ExternalTag ||
                    this.ExternalTag != null &&
                    this.ExternalTag.Equals(other.ExternalTag)
                ) &&
                (
                    this.UtilizationLabelId == other.UtilizationLabelId ||
                    this.UtilizationLabelId != null &&
                    this.UtilizationLabelId.Equals(other.UtilizationLabelId)
                ) &&
                (
                    this.AccessAttributes == other.AccessAttributes ||
                    this.AccessAttributes != null &&
                    this.AccessAttributes.SequenceEqual(other.AccessAttributes)
                ) &&
                (
                    this.SecurePause == other.SecurePause ||
                    this.SecurePause != null &&
                    this.SecurePause.Equals(other.SecurePause)
                ) &&
                (
                    this.InactivityTimeout == other.InactivityTimeout ||
                    this.InactivityTimeout != null &&
                    this.InactivityTimeout.Equals(other.InactivityTimeout)
                ) &&
                (
                    this.AssociatedConversation == other.AssociatedConversation ||
                    this.AssociatedConversation != null &&
                    this.AssociatedConversation.Equals(other.AssociatedConversation)
                ) &&
                (
                    this.ConsultationConversations == other.ConsultationConversations ||
                    this.ConsultationConversations != null &&
                    this.ConsultationConversations.SequenceEqual(other.ConsultationConversations)
                ) &&
                (
                    this.Divisions == other.Divisions ||
                    this.Divisions != null &&
                    this.Divisions.SequenceEqual(other.Divisions)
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

                if (this.MaxParticipants != null)
                    hash = hash * 59 + this.MaxParticipants.GetHashCode();

                if (this.Participants != null)
                    hash = hash * 59 + this.Participants.GetHashCode();

                if (this.RecentTransfers != null)
                    hash = hash * 59 + this.RecentTransfers.GetHashCode();

                if (this.RecordingState != null)
                    hash = hash * 59 + this.RecordingState.GetHashCode();

                if (this.Address != null)
                    hash = hash * 59 + this.Address.GetHashCode();

                if (this.ExternalTag != null)
                    hash = hash * 59 + this.ExternalTag.GetHashCode();

                if (this.UtilizationLabelId != null)
                    hash = hash * 59 + this.UtilizationLabelId.GetHashCode();

                if (this.AccessAttributes != null)
                    hash = hash * 59 + this.AccessAttributes.GetHashCode();

                if (this.SecurePause != null)
                    hash = hash * 59 + this.SecurePause.GetHashCode();

                if (this.InactivityTimeout != null)
                    hash = hash * 59 + this.InactivityTimeout.GetHashCode();

                if (this.AssociatedConversation != null)
                    hash = hash * 59 + this.AssociatedConversation.GetHashCode();

                if (this.ConsultationConversations != null)
                    hash = hash * 59 + this.ConsultationConversations.GetHashCode();

                if (this.Divisions != null)
                    hash = hash * 59 + this.Divisions.GetHashCode();

                return hash;
            }
        }
    }

}
