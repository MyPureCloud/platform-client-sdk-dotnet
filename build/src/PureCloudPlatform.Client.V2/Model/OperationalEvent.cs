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
    /// OperationalEvent
    /// </summary>
    [DataContract]
    public partial class OperationalEvent :  IEquatable<OperationalEvent>
    {
        /// <summary>
        /// The type of external record that referenceId refers to
        /// </summary>
        /// <value>The type of external record that referenceId refers to</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum ReferenceTypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Unknown for "Unknown"
            /// </summary>
            [EnumMember(Value = "Unknown")]
            Unknown,
            
            /// <summary>
            /// Enum Salesforce for "Salesforce"
            /// </summary>
            [EnumMember(Value = "Salesforce")]
            Salesforce
        }
        /// <summary>
        /// The type of external record that referenceId refers to
        /// </summary>
        /// <value>The type of external record that referenceId refers to</value>
        [DataMember(Name="referenceType", EmitDefaultValue=false)]
        public ReferenceTypeEnum? ReferenceType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="OperationalEvent" /> class.
        /// </summary>
        /// <param name="EventDefinition">The event that occurred..</param>
        /// <param name="EntityId">The unique identifier for the entity.</param>
        /// <param name="EntityToken">A token representing the entity.</param>
        /// <param name="EntityName">The name for the entity.</param>
        /// <param name="PreviousValue">The value prior to the event.</param>
        /// <param name="CurrentValue">The changed value following the event.</param>
        /// <param name="ErrorCode">The error code of the entity in the providing service associated to the event.</param>
        /// <param name="ParentEntityId">The unique identifier for the parent of the entity.</param>
        /// <param name="Conversation">The link to a conversation.</param>
        /// <param name="DateCreated">The date when the event created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="DateModified">The date and time the entity affected by the event was last modified. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="EntityModifiedBy">The unique identifier of the user who last modified the entity affected by the event..</param>
        /// <param name="EntityVersion">The version of the entity in the providing service.</param>
        /// <param name="PhoneNumber">The phone number associated with the event.</param>
        /// <param name="ExternalContactId">The external contact ID associated with the event.</param>
        /// <param name="ReferenceId">The identifier of an external record that provides additional information or context related to the event.</param>
        /// <param name="ReferenceType">The type of external record that referenceId refers to.</param>
        public OperationalEvent(AddressableEntityRef EventDefinition = null, string EntityId = null, string EntityToken = null, string EntityName = null, string PreviousValue = null, string CurrentValue = null, string ErrorCode = null, string ParentEntityId = null, AddressableEntityRef Conversation = null, DateTime? DateCreated = null, DateTime? DateModified = null, string EntityModifiedBy = null, string EntityVersion = null, string PhoneNumber = null, string ExternalContactId = null, string ReferenceId = null, ReferenceTypeEnum? ReferenceType = null)
        {
            this.EventDefinition = EventDefinition;
            this.EntityId = EntityId;
            this.EntityToken = EntityToken;
            this.EntityName = EntityName;
            this.PreviousValue = PreviousValue;
            this.CurrentValue = CurrentValue;
            this.ErrorCode = ErrorCode;
            this.ParentEntityId = ParentEntityId;
            this.Conversation = Conversation;
            this.DateCreated = DateCreated;
            this.DateModified = DateModified;
            this.EntityModifiedBy = EntityModifiedBy;
            this.EntityVersion = EntityVersion;
            this.PhoneNumber = PhoneNumber;
            this.ExternalContactId = ExternalContactId;
            this.ReferenceId = ReferenceId;
            this.ReferenceType = ReferenceType;
            
        }
        


        /// <summary>
        /// The event that occurred.
        /// </summary>
        /// <value>The event that occurred.</value>
        [DataMember(Name="eventDefinition", EmitDefaultValue=false)]
        public AddressableEntityRef EventDefinition { get; set; }



        /// <summary>
        /// The unique identifier for the entity
        /// </summary>
        /// <value>The unique identifier for the entity</value>
        [DataMember(Name="entityId", EmitDefaultValue=false)]
        public string EntityId { get; set; }



        /// <summary>
        /// A token representing the entity
        /// </summary>
        /// <value>A token representing the entity</value>
        [DataMember(Name="entityToken", EmitDefaultValue=false)]
        public string EntityToken { get; set; }



        /// <summary>
        /// The name for the entity
        /// </summary>
        /// <value>The name for the entity</value>
        [DataMember(Name="entityName", EmitDefaultValue=false)]
        public string EntityName { get; set; }



        /// <summary>
        /// The value prior to the event
        /// </summary>
        /// <value>The value prior to the event</value>
        [DataMember(Name="previousValue", EmitDefaultValue=false)]
        public string PreviousValue { get; set; }



        /// <summary>
        /// The changed value following the event
        /// </summary>
        /// <value>The changed value following the event</value>
        [DataMember(Name="currentValue", EmitDefaultValue=false)]
        public string CurrentValue { get; set; }



        /// <summary>
        /// The error code of the entity in the providing service associated to the event
        /// </summary>
        /// <value>The error code of the entity in the providing service associated to the event</value>
        [DataMember(Name="errorCode", EmitDefaultValue=false)]
        public string ErrorCode { get; set; }



        /// <summary>
        /// The unique identifier for the parent of the entity
        /// </summary>
        /// <value>The unique identifier for the parent of the entity</value>
        [DataMember(Name="parentEntityId", EmitDefaultValue=false)]
        public string ParentEntityId { get; set; }



        /// <summary>
        /// The link to a conversation
        /// </summary>
        /// <value>The link to a conversation</value>
        [DataMember(Name="conversation", EmitDefaultValue=false)]
        public AddressableEntityRef Conversation { get; set; }



        /// <summary>
        /// The date when the event created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>The date when the event created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateCreated", EmitDefaultValue=false)]
        public DateTime? DateCreated { get; set; }



        /// <summary>
        /// The date and time the entity affected by the event was last modified. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>The date and time the entity affected by the event was last modified. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateModified", EmitDefaultValue=false)]
        public DateTime? DateModified { get; set; }



        /// <summary>
        /// The unique identifier of the user who last modified the entity affected by the event.
        /// </summary>
        /// <value>The unique identifier of the user who last modified the entity affected by the event.</value>
        [DataMember(Name="entityModifiedBy", EmitDefaultValue=false)]
        public string EntityModifiedBy { get; set; }



        /// <summary>
        /// The version of the entity in the providing service
        /// </summary>
        /// <value>The version of the entity in the providing service</value>
        [DataMember(Name="entityVersion", EmitDefaultValue=false)]
        public string EntityVersion { get; set; }



        /// <summary>
        /// The phone number associated with the event
        /// </summary>
        /// <value>The phone number associated with the event</value>
        [DataMember(Name="phoneNumber", EmitDefaultValue=false)]
        public string PhoneNumber { get; set; }



        /// <summary>
        /// The external contact ID associated with the event
        /// </summary>
        /// <value>The external contact ID associated with the event</value>
        [DataMember(Name="externalContactId", EmitDefaultValue=false)]
        public string ExternalContactId { get; set; }



        /// <summary>
        /// The identifier of an external record that provides additional information or context related to the event
        /// </summary>
        /// <value>The identifier of an external record that provides additional information or context related to the event</value>
        [DataMember(Name="referenceId", EmitDefaultValue=false)]
        public string ReferenceId { get; set; }




        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class OperationalEvent {\n");

            sb.Append("  EventDefinition: ").Append(EventDefinition).Append("\n");
            sb.Append("  EntityId: ").Append(EntityId).Append("\n");
            sb.Append("  EntityToken: ").Append(EntityToken).Append("\n");
            sb.Append("  EntityName: ").Append(EntityName).Append("\n");
            sb.Append("  PreviousValue: ").Append(PreviousValue).Append("\n");
            sb.Append("  CurrentValue: ").Append(CurrentValue).Append("\n");
            sb.Append("  ErrorCode: ").Append(ErrorCode).Append("\n");
            sb.Append("  ParentEntityId: ").Append(ParentEntityId).Append("\n");
            sb.Append("  Conversation: ").Append(Conversation).Append("\n");
            sb.Append("  DateCreated: ").Append(DateCreated).Append("\n");
            sb.Append("  DateModified: ").Append(DateModified).Append("\n");
            sb.Append("  EntityModifiedBy: ").Append(EntityModifiedBy).Append("\n");
            sb.Append("  EntityVersion: ").Append(EntityVersion).Append("\n");
            sb.Append("  PhoneNumber: ").Append(PhoneNumber).Append("\n");
            sb.Append("  ExternalContactId: ").Append(ExternalContactId).Append("\n");
            sb.Append("  ReferenceId: ").Append(ReferenceId).Append("\n");
            sb.Append("  ReferenceType: ").Append(ReferenceType).Append("\n");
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
            return this.Equals(obj as OperationalEvent);
        }

        /// <summary>
        /// Returns true if OperationalEvent instances are equal
        /// </summary>
        /// <param name="other">Instance of OperationalEvent to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(OperationalEvent other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.EventDefinition == other.EventDefinition ||
                    this.EventDefinition != null &&
                    this.EventDefinition.Equals(other.EventDefinition)
                ) &&
                (
                    this.EntityId == other.EntityId ||
                    this.EntityId != null &&
                    this.EntityId.Equals(other.EntityId)
                ) &&
                (
                    this.EntityToken == other.EntityToken ||
                    this.EntityToken != null &&
                    this.EntityToken.Equals(other.EntityToken)
                ) &&
                (
                    this.EntityName == other.EntityName ||
                    this.EntityName != null &&
                    this.EntityName.Equals(other.EntityName)
                ) &&
                (
                    this.PreviousValue == other.PreviousValue ||
                    this.PreviousValue != null &&
                    this.PreviousValue.Equals(other.PreviousValue)
                ) &&
                (
                    this.CurrentValue == other.CurrentValue ||
                    this.CurrentValue != null &&
                    this.CurrentValue.Equals(other.CurrentValue)
                ) &&
                (
                    this.ErrorCode == other.ErrorCode ||
                    this.ErrorCode != null &&
                    this.ErrorCode.Equals(other.ErrorCode)
                ) &&
                (
                    this.ParentEntityId == other.ParentEntityId ||
                    this.ParentEntityId != null &&
                    this.ParentEntityId.Equals(other.ParentEntityId)
                ) &&
                (
                    this.Conversation == other.Conversation ||
                    this.Conversation != null &&
                    this.Conversation.Equals(other.Conversation)
                ) &&
                (
                    this.DateCreated == other.DateCreated ||
                    this.DateCreated != null &&
                    this.DateCreated.Equals(other.DateCreated)
                ) &&
                (
                    this.DateModified == other.DateModified ||
                    this.DateModified != null &&
                    this.DateModified.Equals(other.DateModified)
                ) &&
                (
                    this.EntityModifiedBy == other.EntityModifiedBy ||
                    this.EntityModifiedBy != null &&
                    this.EntityModifiedBy.Equals(other.EntityModifiedBy)
                ) &&
                (
                    this.EntityVersion == other.EntityVersion ||
                    this.EntityVersion != null &&
                    this.EntityVersion.Equals(other.EntityVersion)
                ) &&
                (
                    this.PhoneNumber == other.PhoneNumber ||
                    this.PhoneNumber != null &&
                    this.PhoneNumber.Equals(other.PhoneNumber)
                ) &&
                (
                    this.ExternalContactId == other.ExternalContactId ||
                    this.ExternalContactId != null &&
                    this.ExternalContactId.Equals(other.ExternalContactId)
                ) &&
                (
                    this.ReferenceId == other.ReferenceId ||
                    this.ReferenceId != null &&
                    this.ReferenceId.Equals(other.ReferenceId)
                ) &&
                (
                    this.ReferenceType == other.ReferenceType ||
                    this.ReferenceType != null &&
                    this.ReferenceType.Equals(other.ReferenceType)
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
                if (this.EventDefinition != null)
                    hash = hash * 59 + this.EventDefinition.GetHashCode();

                if (this.EntityId != null)
                    hash = hash * 59 + this.EntityId.GetHashCode();

                if (this.EntityToken != null)
                    hash = hash * 59 + this.EntityToken.GetHashCode();

                if (this.EntityName != null)
                    hash = hash * 59 + this.EntityName.GetHashCode();

                if (this.PreviousValue != null)
                    hash = hash * 59 + this.PreviousValue.GetHashCode();

                if (this.CurrentValue != null)
                    hash = hash * 59 + this.CurrentValue.GetHashCode();

                if (this.ErrorCode != null)
                    hash = hash * 59 + this.ErrorCode.GetHashCode();

                if (this.ParentEntityId != null)
                    hash = hash * 59 + this.ParentEntityId.GetHashCode();

                if (this.Conversation != null)
                    hash = hash * 59 + this.Conversation.GetHashCode();

                if (this.DateCreated != null)
                    hash = hash * 59 + this.DateCreated.GetHashCode();

                if (this.DateModified != null)
                    hash = hash * 59 + this.DateModified.GetHashCode();

                if (this.EntityModifiedBy != null)
                    hash = hash * 59 + this.EntityModifiedBy.GetHashCode();

                if (this.EntityVersion != null)
                    hash = hash * 59 + this.EntityVersion.GetHashCode();

                if (this.PhoneNumber != null)
                    hash = hash * 59 + this.PhoneNumber.GetHashCode();

                if (this.ExternalContactId != null)
                    hash = hash * 59 + this.ExternalContactId.GetHashCode();

                if (this.ReferenceId != null)
                    hash = hash * 59 + this.ReferenceId.GetHashCode();

                if (this.ReferenceType != null)
                    hash = hash * 59 + this.ReferenceType.GetHashCode();

                return hash;
            }
        }
    }

}
