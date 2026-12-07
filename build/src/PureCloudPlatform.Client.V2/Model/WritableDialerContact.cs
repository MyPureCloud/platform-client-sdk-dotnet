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
    /// WritableDialerContact
    /// </summary>
    [DataContract]
    public partial class WritableDialerContact :  IEquatable<WritableDialerContact>
    {
        /// <summary>
        /// The type of retention for this contact. Valid values: Never, Today, RetentionDays, DateExpiration
        /// </summary>
        /// <value>The type of retention for this contact. Valid values: Never, Today, RetentionDays, DateExpiration</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum RetentionTypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Never for "Never"
            /// </summary>
            [EnumMember(Value = "Never")]
            Never,
            
            /// <summary>
            /// Enum Today for "Today"
            /// </summary>
            [EnumMember(Value = "Today")]
            Today,
            
            /// <summary>
            /// Enum Retentiondays for "RetentionDays"
            /// </summary>
            [EnumMember(Value = "RetentionDays")]
            Retentiondays,
            
            /// <summary>
            /// Enum Dateexpiration for "DateExpiration"
            /// </summary>
            [EnumMember(Value = "DateExpiration")]
            Dateexpiration
        }
        /// <summary>
        /// The type of retention for this contact. Valid values: Never, Today, RetentionDays, DateExpiration
        /// </summary>
        /// <value>The type of retention for this contact. Valid values: Never, Today, RetentionDays, DateExpiration</value>
        [DataMember(Name="retentionType", EmitDefaultValue=false)]
        public RetentionTypeEnum? RetentionType { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="WritableDialerContact" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected WritableDialerContact() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="WritableDialerContact" /> class.
        /// </summary>
        /// <param name="Id">The globally unique identifier for the object..</param>
        /// <param name="ContactListId">The identifier of the contact list containing this contact. (required).</param>
        /// <param name="Data">An ordered map of the contact&#39;s columns and corresponding values. (required).</param>
        /// <param name="LatestWhatsAppEvaluations">A map of whatsapp records for the contact whatsapp columns..</param>
        /// <param name="Callable">Indicates whether or not the contact can be called..</param>
        /// <param name="PhoneNumberStatus">A map of phone number columns to PhoneNumberStatuses, which indicate if the phone number is callable or not..</param>
        /// <param name="ContactableStatus">A map of media types (Voice, SMS and Email) to ContactableStatus, which indicates if the contact can be contacted using the specified media type..</param>
        /// <param name="RetentionType">The type of retention for this contact. Valid values: Never, Today, RetentionDays, DateExpiration.</param>
        /// <param name="RetentionDays">The number of days to retain this contact. Required when retentionType is RetentionDays..</param>
        /// <param name="DateExpiration">The expiration date of the contact. Required when retentionType is DateExpiration. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        public WritableDialerContact(string Id = null, string ContactListId = null, Dictionary<string, string> Data = null, Dictionary<string, MessageEvaluation> LatestWhatsAppEvaluations = null, bool? Callable = null, Dictionary<string, PhoneNumberStatus> PhoneNumberStatus = null, Dictionary<string, ContactableStatus> ContactableStatus = null, RetentionTypeEnum? RetentionType = null, int? RetentionDays = null, DateTime? DateExpiration = null)
        {
            this.Id = Id;
            this.ContactListId = ContactListId;
            this.Data = Data;
            this.LatestWhatsAppEvaluations = LatestWhatsAppEvaluations;
            this.Callable = Callable;
            this.PhoneNumberStatus = PhoneNumberStatus;
            this.ContactableStatus = ContactableStatus;
            this.RetentionType = RetentionType;
            this.RetentionDays = RetentionDays;
            this.DateExpiration = DateExpiration;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// The identifier of the contact list containing this contact.
        /// </summary>
        /// <value>The identifier of the contact list containing this contact.</value>
        [DataMember(Name="contactListId", EmitDefaultValue=false)]
        public string ContactListId { get; set; }



        /// <summary>
        /// An ordered map of the contact&#39;s columns and corresponding values.
        /// </summary>
        /// <value>An ordered map of the contact&#39;s columns and corresponding values.</value>
        [DataMember(Name="data", EmitDefaultValue=false)]
        public Dictionary<string, string> Data { get; set; }



        /// <summary>
        /// A map of SMS records for the contact phone columns.
        /// </summary>
        /// <value>A map of SMS records for the contact phone columns.</value>
        [DataMember(Name="latestSmsEvaluations", EmitDefaultValue=false)]
        public Dictionary<string, MessageEvaluation> LatestSmsEvaluations { get; private set; }



        /// <summary>
        /// A map of email records for the contact email columns.
        /// </summary>
        /// <value>A map of email records for the contact email columns.</value>
        [DataMember(Name="latestEmailEvaluations", EmitDefaultValue=false)]
        public Dictionary<string, MessageEvaluation> LatestEmailEvaluations { get; private set; }



        /// <summary>
        /// A map of whatsapp records for the contact whatsapp columns.
        /// </summary>
        /// <value>A map of whatsapp records for the contact whatsapp columns.</value>
        [DataMember(Name="latestWhatsAppEvaluations", EmitDefaultValue=false)]
        public Dictionary<string, MessageEvaluation> LatestWhatsAppEvaluations { get; set; }



        /// <summary>
        /// Indicates whether or not the contact can be called.
        /// </summary>
        /// <value>Indicates whether or not the contact can be called.</value>
        [DataMember(Name="callable", EmitDefaultValue=false)]
        public bool? Callable { get; set; }



        /// <summary>
        /// A map of phone number columns to PhoneNumberStatuses, which indicate if the phone number is callable or not.
        /// </summary>
        /// <value>A map of phone number columns to PhoneNumberStatuses, which indicate if the phone number is callable or not.</value>
        [DataMember(Name="phoneNumberStatus", EmitDefaultValue=false)]
        public Dictionary<string, PhoneNumberStatus> PhoneNumberStatus { get; set; }



        /// <summary>
        /// A map of media types (Voice, SMS and Email) to ContactableStatus, which indicates if the contact can be contacted using the specified media type.
        /// </summary>
        /// <value>A map of media types (Voice, SMS and Email) to ContactableStatus, which indicates if the contact can be contacted using the specified media type.</value>
        [DataMember(Name="contactableStatus", EmitDefaultValue=false)]
        public Dictionary<string, ContactableStatus> ContactableStatus { get; set; }



        /// <summary>
        /// Timestamp for when the contact was added. Contacts added prior to 2023 September 1 may be missing this value. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>Timestamp for when the contact was added. Contacts added prior to 2023 September 1 may be missing this value. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateCreated", EmitDefaultValue=false)]
        public DateTime? DateCreated { get; private set; }





        /// <summary>
        /// The number of days to retain this contact. Required when retentionType is RetentionDays.
        /// </summary>
        /// <value>The number of days to retain this contact. Required when retentionType is RetentionDays.</value>
        [DataMember(Name="retentionDays", EmitDefaultValue=false)]
        public int? RetentionDays { get; set; }



        /// <summary>
        /// The expiration date of the contact. Required when retentionType is DateExpiration. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>The expiration date of the contact. Required when retentionType is DateExpiration. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateExpiration", EmitDefaultValue=false)]
        public DateTime? DateExpiration { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class WritableDialerContact {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  ContactListId: ").Append(ContactListId).Append("\n");
            sb.Append("  Data: ").Append(Data).Append("\n");
            sb.Append("  LatestSmsEvaluations: ").Append(LatestSmsEvaluations).Append("\n");
            sb.Append("  LatestEmailEvaluations: ").Append(LatestEmailEvaluations).Append("\n");
            sb.Append("  LatestWhatsAppEvaluations: ").Append(LatestWhatsAppEvaluations).Append("\n");
            sb.Append("  Callable: ").Append(Callable).Append("\n");
            sb.Append("  PhoneNumberStatus: ").Append(PhoneNumberStatus).Append("\n");
            sb.Append("  ContactableStatus: ").Append(ContactableStatus).Append("\n");
            sb.Append("  DateCreated: ").Append(DateCreated).Append("\n");
            sb.Append("  RetentionType: ").Append(RetentionType).Append("\n");
            sb.Append("  RetentionDays: ").Append(RetentionDays).Append("\n");
            sb.Append("  DateExpiration: ").Append(DateExpiration).Append("\n");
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
            return this.Equals(obj as WritableDialerContact);
        }

        /// <summary>
        /// Returns true if WritableDialerContact instances are equal
        /// </summary>
        /// <param name="other">Instance of WritableDialerContact to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WritableDialerContact other)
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
                    this.ContactListId == other.ContactListId ||
                    this.ContactListId != null &&
                    this.ContactListId.Equals(other.ContactListId)
                ) &&
                (
                    this.Data == other.Data ||
                    this.Data != null &&
                    this.Data.SequenceEqual(other.Data)
                ) &&
                (
                    this.LatestSmsEvaluations == other.LatestSmsEvaluations ||
                    this.LatestSmsEvaluations != null &&
                    this.LatestSmsEvaluations.SequenceEqual(other.LatestSmsEvaluations)
                ) &&
                (
                    this.LatestEmailEvaluations == other.LatestEmailEvaluations ||
                    this.LatestEmailEvaluations != null &&
                    this.LatestEmailEvaluations.SequenceEqual(other.LatestEmailEvaluations)
                ) &&
                (
                    this.LatestWhatsAppEvaluations == other.LatestWhatsAppEvaluations ||
                    this.LatestWhatsAppEvaluations != null &&
                    this.LatestWhatsAppEvaluations.SequenceEqual(other.LatestWhatsAppEvaluations)
                ) &&
                (
                    this.Callable == other.Callable ||
                    this.Callable != null &&
                    this.Callable.Equals(other.Callable)
                ) &&
                (
                    this.PhoneNumberStatus == other.PhoneNumberStatus ||
                    this.PhoneNumberStatus != null &&
                    this.PhoneNumberStatus.SequenceEqual(other.PhoneNumberStatus)
                ) &&
                (
                    this.ContactableStatus == other.ContactableStatus ||
                    this.ContactableStatus != null &&
                    this.ContactableStatus.SequenceEqual(other.ContactableStatus)
                ) &&
                (
                    this.DateCreated == other.DateCreated ||
                    this.DateCreated != null &&
                    this.DateCreated.Equals(other.DateCreated)
                ) &&
                (
                    this.RetentionType == other.RetentionType ||
                    this.RetentionType != null &&
                    this.RetentionType.Equals(other.RetentionType)
                ) &&
                (
                    this.RetentionDays == other.RetentionDays ||
                    this.RetentionDays != null &&
                    this.RetentionDays.Equals(other.RetentionDays)
                ) &&
                (
                    this.DateExpiration == other.DateExpiration ||
                    this.DateExpiration != null &&
                    this.DateExpiration.Equals(other.DateExpiration)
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

                if (this.ContactListId != null)
                    hash = hash * 59 + this.ContactListId.GetHashCode();

                if (this.Data != null)
                    hash = hash * 59 + this.Data.GetHashCode();

                if (this.LatestSmsEvaluations != null)
                    hash = hash * 59 + this.LatestSmsEvaluations.GetHashCode();

                if (this.LatestEmailEvaluations != null)
                    hash = hash * 59 + this.LatestEmailEvaluations.GetHashCode();

                if (this.LatestWhatsAppEvaluations != null)
                    hash = hash * 59 + this.LatestWhatsAppEvaluations.GetHashCode();

                if (this.Callable != null)
                    hash = hash * 59 + this.Callable.GetHashCode();

                if (this.PhoneNumberStatus != null)
                    hash = hash * 59 + this.PhoneNumberStatus.GetHashCode();

                if (this.ContactableStatus != null)
                    hash = hash * 59 + this.ContactableStatus.GetHashCode();

                if (this.DateCreated != null)
                    hash = hash * 59 + this.DateCreated.GetHashCode();

                if (this.RetentionType != null)
                    hash = hash * 59 + this.RetentionType.GetHashCode();

                if (this.RetentionDays != null)
                    hash = hash * 59 + this.RetentionDays.GetHashCode();

                if (this.DateExpiration != null)
                    hash = hash * 59 + this.DateExpiration.GetHashCode();

                return hash;
            }
        }
    }

}
