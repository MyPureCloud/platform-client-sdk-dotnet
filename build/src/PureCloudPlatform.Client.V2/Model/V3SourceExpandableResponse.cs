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
    /// V3SourceExpandableResponse
    /// </summary>
    [DataContract]
    public partial class V3SourceExpandableResponse :  IEquatable<V3SourceExpandableResponse>
    {
        /// <summary>
        /// The type of the source.
        /// </summary>
        /// <value>The type of the source.</value>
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
            /// Enum Sharepoint for "Sharepoint"
            /// </summary>
            [EnumMember(Value = "Sharepoint")]
            Sharepoint,
            
            /// <summary>
            /// Enum Fileupload for "FileUpload"
            /// </summary>
            [EnumMember(Value = "FileUpload")]
            Fileupload
        }
        /// <summary>
        /// The trigger type of the source.
        /// </summary>
        /// <value>The trigger type of the source.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum TriggerTypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Scheduled for "Scheduled"
            /// </summary>
            [EnumMember(Value = "Scheduled")]
            Scheduled,
            
            /// <summary>
            /// Enum Manual for "Manual"
            /// </summary>
            [EnumMember(Value = "Manual")]
            Manual
        }
        /// <summary>
        /// The current status of the source.
        /// </summary>
        /// <value>The current status of the source.</value>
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
            /// Enum Errored for "Errored"
            /// </summary>
            [EnumMember(Value = "Errored")]
            Errored,
            
            /// <summary>
            /// Enum Deleted for "Deleted"
            /// </summary>
            [EnumMember(Value = "Deleted")]
            Deleted
        }
        /// <summary>
        /// The type of the source.
        /// </summary>
        /// <value>The type of the source.</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        public TypeEnum? Type { get; set; }
        /// <summary>
        /// The trigger type of the source.
        /// </summary>
        /// <value>The trigger type of the source.</value>
        [DataMember(Name="triggerType", EmitDefaultValue=false)]
        public TriggerTypeEnum? TriggerType { get; set; }
        /// <summary>
        /// The current status of the source.
        /// </summary>
        /// <value>The current status of the source.</value>
        [DataMember(Name="status", EmitDefaultValue=false)]
        public StatusEnum? Status { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="V3SourceExpandableResponse" /> class.
        /// </summary>
        /// <param name="Name">The name of the source..</param>
        /// <param name="ConnectionId">The connectionId of the source..</param>
        /// <param name="Type">The type of the source..</param>
        /// <param name="TriggerType">The trigger type of the source..</param>
        /// <param name="Status">The current status of the source..</param>
        /// <param name="CreatedBy">The user who created the source..</param>
        /// <param name="ModifiedBy">The user who modified the document..</param>
        /// <param name="DateCreated">Source creation date-time. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="DateModified">Source last modification date-time. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="LastSync">The last synchronization of the source..</param>
        /// <param name="ScheduleSettings">Settings that determine when the source starts a sync..</param>
        /// <param name="Filters">Filters that determine what documents are synced..</param>
        /// <param name="FilterDetails">Additional details to the source&#39;s filters..</param>
        /// <param name="Connection">The connection associated with the source. Needs to be expanded..</param>
        /// <param name="Error">Optional error details of an errored source..</param>
        public V3SourceExpandableResponse(string Name = null, string ConnectionId = null, TypeEnum? Type = null, TriggerTypeEnum? TriggerType = null, StatusEnum? Status = null, UserReference CreatedBy = null, UserReference ModifiedBy = null, DateTime? DateCreated = null, DateTime? DateModified = null, V3SourceLastSynchronization LastSync = null, V3SourceScheduleSettings ScheduleSettings = null, V3SourceFilter Filters = null, V3SourceFilterDetails FilterDetails = null, ConnectionResponse Connection = null, ErrorBody Error = null)
        {
            this.Name = Name;
            this.ConnectionId = ConnectionId;
            this.Type = Type;
            this.TriggerType = TriggerType;
            this.Status = Status;
            this.CreatedBy = CreatedBy;
            this.ModifiedBy = ModifiedBy;
            this.DateCreated = DateCreated;
            this.DateModified = DateModified;
            this.LastSync = LastSync;
            this.ScheduleSettings = ScheduleSettings;
            this.Filters = Filters;
            this.FilterDetails = FilterDetails;
            this.Connection = Connection;
            this.Error = Error;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; private set; }



        /// <summary>
        /// The name of the source.
        /// </summary>
        /// <value>The name of the source.</value>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// The connectionId of the source.
        /// </summary>
        /// <value>The connectionId of the source.</value>
        [DataMember(Name="connectionId", EmitDefaultValue=false)]
        public string ConnectionId { get; set; }









        /// <summary>
        /// The user who created the source.
        /// </summary>
        /// <value>The user who created the source.</value>
        [DataMember(Name="createdBy", EmitDefaultValue=false)]
        public UserReference CreatedBy { get; set; }



        /// <summary>
        /// The user who modified the document.
        /// </summary>
        /// <value>The user who modified the document.</value>
        [DataMember(Name="modifiedBy", EmitDefaultValue=false)]
        public UserReference ModifiedBy { get; set; }



        /// <summary>
        /// Source creation date-time. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>Source creation date-time. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateCreated", EmitDefaultValue=false)]
        public DateTime? DateCreated { get; set; }



        /// <summary>
        /// Source last modification date-time. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>Source last modification date-time. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateModified", EmitDefaultValue=false)]
        public DateTime? DateModified { get; set; }



        /// <summary>
        /// The last synchronization of the source.
        /// </summary>
        /// <value>The last synchronization of the source.</value>
        [DataMember(Name="lastSync", EmitDefaultValue=false)]
        public V3SourceLastSynchronization LastSync { get; set; }



        /// <summary>
        /// Settings that determine when the source starts a sync.
        /// </summary>
        /// <value>Settings that determine when the source starts a sync.</value>
        [DataMember(Name="scheduleSettings", EmitDefaultValue=false)]
        public V3SourceScheduleSettings ScheduleSettings { get; set; }



        /// <summary>
        /// Filters that determine what documents are synced.
        /// </summary>
        /// <value>Filters that determine what documents are synced.</value>
        [DataMember(Name="filters", EmitDefaultValue=false)]
        public V3SourceFilter Filters { get; set; }



        /// <summary>
        /// Additional details to the source&#39;s filters.
        /// </summary>
        /// <value>Additional details to the source&#39;s filters.</value>
        [DataMember(Name="filterDetails", EmitDefaultValue=false)]
        public V3SourceFilterDetails FilterDetails { get; set; }



        /// <summary>
        /// The connection associated with the source. Needs to be expanded.
        /// </summary>
        /// <value>The connection associated with the source. Needs to be expanded.</value>
        [DataMember(Name="connection", EmitDefaultValue=false)]
        public ConnectionResponse Connection { get; set; }



        /// <summary>
        /// Optional error details of an errored source.
        /// </summary>
        /// <value>Optional error details of an errored source.</value>
        [DataMember(Name="error", EmitDefaultValue=false)]
        public ErrorBody Error { get; set; }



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
            sb.Append("class V3SourceExpandableResponse {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  ConnectionId: ").Append(ConnectionId).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  TriggerType: ").Append(TriggerType).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  CreatedBy: ").Append(CreatedBy).Append("\n");
            sb.Append("  ModifiedBy: ").Append(ModifiedBy).Append("\n");
            sb.Append("  DateCreated: ").Append(DateCreated).Append("\n");
            sb.Append("  DateModified: ").Append(DateModified).Append("\n");
            sb.Append("  LastSync: ").Append(LastSync).Append("\n");
            sb.Append("  ScheduleSettings: ").Append(ScheduleSettings).Append("\n");
            sb.Append("  Filters: ").Append(Filters).Append("\n");
            sb.Append("  FilterDetails: ").Append(FilterDetails).Append("\n");
            sb.Append("  Connection: ").Append(Connection).Append("\n");
            sb.Append("  Error: ").Append(Error).Append("\n");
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
            return this.Equals(obj as V3SourceExpandableResponse);
        }

        /// <summary>
        /// Returns true if V3SourceExpandableResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of V3SourceExpandableResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(V3SourceExpandableResponse other)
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
                    this.ConnectionId == other.ConnectionId ||
                    this.ConnectionId != null &&
                    this.ConnectionId.Equals(other.ConnectionId)
                ) &&
                (
                    this.Type == other.Type ||
                    this.Type != null &&
                    this.Type.Equals(other.Type)
                ) &&
                (
                    this.TriggerType == other.TriggerType ||
                    this.TriggerType != null &&
                    this.TriggerType.Equals(other.TriggerType)
                ) &&
                (
                    this.Status == other.Status ||
                    this.Status != null &&
                    this.Status.Equals(other.Status)
                ) &&
                (
                    this.CreatedBy == other.CreatedBy ||
                    this.CreatedBy != null &&
                    this.CreatedBy.Equals(other.CreatedBy)
                ) &&
                (
                    this.ModifiedBy == other.ModifiedBy ||
                    this.ModifiedBy != null &&
                    this.ModifiedBy.Equals(other.ModifiedBy)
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
                    this.LastSync == other.LastSync ||
                    this.LastSync != null &&
                    this.LastSync.Equals(other.LastSync)
                ) &&
                (
                    this.ScheduleSettings == other.ScheduleSettings ||
                    this.ScheduleSettings != null &&
                    this.ScheduleSettings.Equals(other.ScheduleSettings)
                ) &&
                (
                    this.Filters == other.Filters ||
                    this.Filters != null &&
                    this.Filters.Equals(other.Filters)
                ) &&
                (
                    this.FilterDetails == other.FilterDetails ||
                    this.FilterDetails != null &&
                    this.FilterDetails.Equals(other.FilterDetails)
                ) &&
                (
                    this.Connection == other.Connection ||
                    this.Connection != null &&
                    this.Connection.Equals(other.Connection)
                ) &&
                (
                    this.Error == other.Error ||
                    this.Error != null &&
                    this.Error.Equals(other.Error)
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

                if (this.ConnectionId != null)
                    hash = hash * 59 + this.ConnectionId.GetHashCode();

                if (this.Type != null)
                    hash = hash * 59 + this.Type.GetHashCode();

                if (this.TriggerType != null)
                    hash = hash * 59 + this.TriggerType.GetHashCode();

                if (this.Status != null)
                    hash = hash * 59 + this.Status.GetHashCode();

                if (this.CreatedBy != null)
                    hash = hash * 59 + this.CreatedBy.GetHashCode();

                if (this.ModifiedBy != null)
                    hash = hash * 59 + this.ModifiedBy.GetHashCode();

                if (this.DateCreated != null)
                    hash = hash * 59 + this.DateCreated.GetHashCode();

                if (this.DateModified != null)
                    hash = hash * 59 + this.DateModified.GetHashCode();

                if (this.LastSync != null)
                    hash = hash * 59 + this.LastSync.GetHashCode();

                if (this.ScheduleSettings != null)
                    hash = hash * 59 + this.ScheduleSettings.GetHashCode();

                if (this.Filters != null)
                    hash = hash * 59 + this.Filters.GetHashCode();

                if (this.FilterDetails != null)
                    hash = hash * 59 + this.FilterDetails.GetHashCode();

                if (this.Connection != null)
                    hash = hash * 59 + this.Connection.GetHashCode();

                if (this.Error != null)
                    hash = hash * 59 + this.Error.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
