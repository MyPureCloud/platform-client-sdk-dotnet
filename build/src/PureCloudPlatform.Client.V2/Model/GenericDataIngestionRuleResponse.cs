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
    /// GenericDataIngestionRuleResponse
    /// </summary>
    [DataContract]
    public partial class GenericDataIngestionRuleResponse :  IEquatable<GenericDataIngestionRuleResponse>
    {
        /// <summary>
        /// The status of the data ingestion rule.
        /// </summary>
        /// <value>The status of the data ingestion rule.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum StatusEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Active for "Active"
            /// </summary>
            [EnumMember(Value = "Active")]
            Active,
            
            /// <summary>
            /// Enum Deleted for "Deleted"
            /// </summary>
            [EnumMember(Value = "Deleted")]
            Deleted,
            
            /// <summary>
            /// Enum Error for "Error"
            /// </summary>
            [EnumMember(Value = "Error")]
            Error,
            
            /// <summary>
            /// Enum Paused for "Paused"
            /// </summary>
            [EnumMember(Value = "Paused")]
            Paused,
            
            /// <summary>
            /// Enum Pending for "Pending"
            /// </summary>
            [EnumMember(Value = "Pending")]
            Pending,
            
            /// <summary>
            /// Enum Systempaused for "SystemPaused"
            /// </summary>
            [EnumMember(Value = "SystemPaused")]
            Systempaused
        }
        /// <summary>
        /// Gets or Sets MessageTypes
        /// </summary>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum MessageTypesEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Post for "Post"
            /// </summary>
            [EnumMember(Value = "Post")]
            Post,
            
            /// <summary>
            /// Enum Comment for "Comment"
            /// </summary>
            [EnumMember(Value = "Comment")]
            Comment
        }
        /// <summary>
        /// The status of the data ingestion rule.
        /// </summary>
        /// <value>The status of the data ingestion rule.</value>
        [DataMember(Name="status", EmitDefaultValue=false)]
        public StatusEnum? Status { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="GenericDataIngestionRuleResponse" /> class.
        /// </summary>
        /// <param name="Id">ID of the data ingestion rule..</param>
        /// <param name="Name">The name of the data ingestion rule..</param>
        /// <param name="Description">A description of the data ingestion rule..</param>
        /// <param name="Status">The status of the data ingestion rule..</param>
        /// <param name="Version">The version number of the data ingestion rule..</param>
        /// <param name="IngestionRuleInfo">The Info about ingestion rule..</param>
        /// <param name="Countries">ISO 3166-1 alpha-2 country codes where Data Ingestion Rules should apply. Defaults to worldwide..</param>
        /// <param name="NonOwnedAccount">The non-owned Instagram account for listening. Can be present when source is External..</param>
        /// <param name="Hashtags">The hashtags configuration for listening. Can be present when source is External..</param>
        /// <param name="IntegrationId">The Integration Id from which public social posts are ingested..</param>
        /// <param name="SearchTerms">Search terms for X (formally Twitter)..</param>
        /// <param name="MessageTypes">Array of message types to fetch when source type is external..</param>
        /// <param name="PageId">The ID of the Facebook page when source is external..</param>
        /// <param name="ExternalSource">The external source associated with this data ingestion rule, which is used when performing identity resolution..</param>
        public GenericDataIngestionRuleResponse(string Id = null, string Name = null, string Description = null, StatusEnum? Status = null, int? Version = null, MessageInfo IngestionRuleInfo = null, List<string> Countries = null, Object NonOwnedAccount = null, Object Hashtags = null, string IntegrationId = null, string SearchTerms = null, List<MessageTypesEnum> MessageTypes = null, string PageId = null, DomainEntityRef ExternalSource = null)
        {
            this.Id = Id;
            this.Name = Name;
            this.Description = Description;
            this.Status = Status;
            this.Version = Version;
            this.IngestionRuleInfo = IngestionRuleInfo;
            this.Countries = Countries;
            this.NonOwnedAccount = NonOwnedAccount;
            this.Hashtags = Hashtags;
            this.IntegrationId = IntegrationId;
            this.SearchTerms = SearchTerms;
            this.MessageTypes = MessageTypes;
            this.PageId = PageId;
            this.ExternalSource = ExternalSource;
            
        }
        


        /// <summary>
        /// ID of the data ingestion rule.
        /// </summary>
        /// <value>ID of the data ingestion rule.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// The name of the data ingestion rule.
        /// </summary>
        /// <value>The name of the data ingestion rule.</value>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// A description of the data ingestion rule.
        /// </summary>
        /// <value>A description of the data ingestion rule.</value>
        [DataMember(Name="description", EmitDefaultValue=false)]
        public string Description { get; set; }





        /// <summary>
        /// The version number of the data ingestion rule.
        /// </summary>
        /// <value>The version number of the data ingestion rule.</value>
        [DataMember(Name="version", EmitDefaultValue=false)]
        public int? Version { get; set; }



        /// <summary>
        /// Timestamp indicating when the data ingestion rule was created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>Timestamp indicating when the data ingestion rule was created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateCreated", EmitDefaultValue=false)]
        public DateTime? DateCreated { get; private set; }



        /// <summary>
        /// Timestamp indicating when the data ingestion rule was last updated. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>Timestamp indicating when the data ingestion rule was last updated. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateModified", EmitDefaultValue=false)]
        public DateTime? DateModified { get; private set; }



        /// <summary>
        /// The platform of the data ingestion rule.
        /// </summary>
        /// <value>The platform of the data ingestion rule.</value>
        [DataMember(Name="platform", EmitDefaultValue=false)]
        public string Platform { get; private set; }



        /// <summary>
        /// The Info about ingestion rule.
        /// </summary>
        /// <value>The Info about ingestion rule.</value>
        [DataMember(Name="ingestionRuleInfo", EmitDefaultValue=false)]
        public MessageInfo IngestionRuleInfo { get; set; }



        /// <summary>
        /// ISO 3166-1 alpha-2 country codes where Data Ingestion Rules should apply. Defaults to worldwide.
        /// </summary>
        /// <value>ISO 3166-1 alpha-2 country codes where Data Ingestion Rules should apply. Defaults to worldwide.</value>
        [DataMember(Name="countries", EmitDefaultValue=false)]
        public List<string> Countries { get; set; }



        /// <summary>
        /// The non-owned Instagram account for listening. Can be present when source is External.
        /// </summary>
        /// <value>The non-owned Instagram account for listening. Can be present when source is External.</value>
        [DataMember(Name="nonOwnedAccount", EmitDefaultValue=false)]
        public Object NonOwnedAccount { get; set; }



        /// <summary>
        /// The hashtags configuration for listening. Can be present when source is External.
        /// </summary>
        /// <value>The hashtags configuration for listening. Can be present when source is External.</value>
        [DataMember(Name="hashtags", EmitDefaultValue=false)]
        public Object Hashtags { get; set; }



        /// <summary>
        /// The Integration Id from which public social posts are ingested.
        /// </summary>
        /// <value>The Integration Id from which public social posts are ingested.</value>
        [DataMember(Name="integrationId", EmitDefaultValue=false)]
        public string IntegrationId { get; set; }



        /// <summary>
        /// Search terms for X (formally Twitter).
        /// </summary>
        /// <value>Search terms for X (formally Twitter).</value>
        [DataMember(Name="searchTerms", EmitDefaultValue=false)]
        public string SearchTerms { get; set; }



        /// <summary>
        /// Array of message types to fetch when source type is external.
        /// </summary>
        /// <value>Array of message types to fetch when source type is external.</value>
        [DataMember(Name="messageTypes", EmitDefaultValue=false)]
        public List<MessageTypesEnum> MessageTypes { get; set; }



        /// <summary>
        /// The ID of the Facebook page when source is external.
        /// </summary>
        /// <value>The ID of the Facebook page when source is external.</value>
        [DataMember(Name="pageId", EmitDefaultValue=false)]
        public string PageId { get; set; }



        /// <summary>
        /// The external source associated with this data ingestion rule, which is used when performing identity resolution.
        /// </summary>
        /// <value>The external source associated with this data ingestion rule, which is used when performing identity resolution.</value>
        [DataMember(Name="externalSource", EmitDefaultValue=false)]
        public DomainEntityRef ExternalSource { get; set; }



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
            sb.Append("class GenericDataIngestionRuleResponse {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  Version: ").Append(Version).Append("\n");
            sb.Append("  DateCreated: ").Append(DateCreated).Append("\n");
            sb.Append("  DateModified: ").Append(DateModified).Append("\n");
            sb.Append("  Platform: ").Append(Platform).Append("\n");
            sb.Append("  IngestionRuleInfo: ").Append(IngestionRuleInfo).Append("\n");
            sb.Append("  Countries: ").Append(Countries).Append("\n");
            sb.Append("  NonOwnedAccount: ").Append(NonOwnedAccount).Append("\n");
            sb.Append("  Hashtags: ").Append(Hashtags).Append("\n");
            sb.Append("  IntegrationId: ").Append(IntegrationId).Append("\n");
            sb.Append("  SearchTerms: ").Append(SearchTerms).Append("\n");
            sb.Append("  MessageTypes: ").Append(MessageTypes).Append("\n");
            sb.Append("  PageId: ").Append(PageId).Append("\n");
            sb.Append("  ExternalSource: ").Append(ExternalSource).Append("\n");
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
            return this.Equals(obj as GenericDataIngestionRuleResponse);
        }

        /// <summary>
        /// Returns true if GenericDataIngestionRuleResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of GenericDataIngestionRuleResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(GenericDataIngestionRuleResponse other)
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
                    this.Description == other.Description ||
                    this.Description != null &&
                    this.Description.Equals(other.Description)
                ) &&
                (
                    this.Status == other.Status ||
                    this.Status != null &&
                    this.Status.Equals(other.Status)
                ) &&
                (
                    this.Version == other.Version ||
                    this.Version != null &&
                    this.Version.Equals(other.Version)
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
                    this.Platform == other.Platform ||
                    this.Platform != null &&
                    this.Platform.Equals(other.Platform)
                ) &&
                (
                    this.IngestionRuleInfo == other.IngestionRuleInfo ||
                    this.IngestionRuleInfo != null &&
                    this.IngestionRuleInfo.Equals(other.IngestionRuleInfo)
                ) &&
                (
                    this.Countries == other.Countries ||
                    this.Countries != null &&
                    this.Countries.SequenceEqual(other.Countries)
                ) &&
                (
                    this.NonOwnedAccount == other.NonOwnedAccount ||
                    this.NonOwnedAccount != null &&
                    this.NonOwnedAccount.Equals(other.NonOwnedAccount)
                ) &&
                (
                    this.Hashtags == other.Hashtags ||
                    this.Hashtags != null &&
                    this.Hashtags.Equals(other.Hashtags)
                ) &&
                (
                    this.IntegrationId == other.IntegrationId ||
                    this.IntegrationId != null &&
                    this.IntegrationId.Equals(other.IntegrationId)
                ) &&
                (
                    this.SearchTerms == other.SearchTerms ||
                    this.SearchTerms != null &&
                    this.SearchTerms.Equals(other.SearchTerms)
                ) &&
                (
                    this.MessageTypes == other.MessageTypes ||
                    this.MessageTypes != null &&
                    this.MessageTypes.SequenceEqual(other.MessageTypes)
                ) &&
                (
                    this.PageId == other.PageId ||
                    this.PageId != null &&
                    this.PageId.Equals(other.PageId)
                ) &&
                (
                    this.ExternalSource == other.ExternalSource ||
                    this.ExternalSource != null &&
                    this.ExternalSource.Equals(other.ExternalSource)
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

                if (this.Description != null)
                    hash = hash * 59 + this.Description.GetHashCode();

                if (this.Status != null)
                    hash = hash * 59 + this.Status.GetHashCode();

                if (this.Version != null)
                    hash = hash * 59 + this.Version.GetHashCode();

                if (this.DateCreated != null)
                    hash = hash * 59 + this.DateCreated.GetHashCode();

                if (this.DateModified != null)
                    hash = hash * 59 + this.DateModified.GetHashCode();

                if (this.Platform != null)
                    hash = hash * 59 + this.Platform.GetHashCode();

                if (this.IngestionRuleInfo != null)
                    hash = hash * 59 + this.IngestionRuleInfo.GetHashCode();

                if (this.Countries != null)
                    hash = hash * 59 + this.Countries.GetHashCode();

                if (this.NonOwnedAccount != null)
                    hash = hash * 59 + this.NonOwnedAccount.GetHashCode();

                if (this.Hashtags != null)
                    hash = hash * 59 + this.Hashtags.GetHashCode();

                if (this.IntegrationId != null)
                    hash = hash * 59 + this.IntegrationId.GetHashCode();

                if (this.SearchTerms != null)
                    hash = hash * 59 + this.SearchTerms.GetHashCode();

                if (this.MessageTypes != null)
                    hash = hash * 59 + this.MessageTypes.GetHashCode();

                if (this.PageId != null)
                    hash = hash * 59 + this.PageId.GetHashCode();

                if (this.ExternalSource != null)
                    hash = hash * 59 + this.ExternalSource.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
