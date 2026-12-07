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
    /// ActivityPlanJobResponse
    /// </summary>
    [DataContract]
    public partial class ActivityPlanJobResponse :  IEquatable<ActivityPlanJobResponse>
    {
        /// <summary>
        /// The status of the job
        /// </summary>
        /// <value>The status of the job</value>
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
            /// Enum Processing for "Processing"
            /// </summary>
            [EnumMember(Value = "Processing")]
            Processing,
            
            /// <summary>
            /// Enum Complete for "Complete"
            /// </summary>
            [EnumMember(Value = "Complete")]
            Complete,
            
            /// <summary>
            /// Enum Error for "Error"
            /// </summary>
            [EnumMember(Value = "Error")]
            Error
        }
        /// <summary>
        /// The type of the job
        /// </summary>
        /// <value>The type of the job</value>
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
            /// Enum Runplan for "RunPlan"
            /// </summary>
            [EnumMember(Value = "RunPlan")]
            Runplan,
            
            /// <summary>
            /// Enum Deleteactivityplan for "DeleteActivityPlan"
            /// </summary>
            [EnumMember(Value = "DeleteActivityPlan")]
            Deleteactivityplan,
            
            /// <summary>
            /// Enum Deleteoccurrence for "DeleteOccurrence"
            /// </summary>
            [EnumMember(Value = "DeleteOccurrence")]
            Deleteoccurrence,
            
            /// <summary>
            /// Enum Deleteoccurrences for "DeleteOccurrences"
            /// </summary>
            [EnumMember(Value = "DeleteOccurrences")]
            Deleteoccurrences,
            
            /// <summary>
            /// Enum Deletesessions for "DeleteSessions"
            /// </summary>
            [EnumMember(Value = "DeleteSessions")]
            Deletesessions,
            
            /// <summary>
            /// Enum Deletesessionusers for "DeleteSessionUsers"
            /// </summary>
            [EnumMember(Value = "DeleteSessionUsers")]
            Deletesessionusers,
            
            /// <summary>
            /// Enum Runoccurrence for "RunOccurrence"
            /// </summary>
            [EnumMember(Value = "RunOccurrence")]
            Runoccurrence,
            
            /// <summary>
            /// Enum Createsession for "CreateSession"
            /// </summary>
            [EnumMember(Value = "CreateSession")]
            Createsession,
            
            /// <summary>
            /// Enum Editsession for "EditSession"
            /// </summary>
            [EnumMember(Value = "EditSession")]
            Editsession
        }
        /// <summary>
        /// The status of the job
        /// </summary>
        /// <value>The status of the job</value>
        [DataMember(Name="status", EmitDefaultValue=false)]
        public StatusEnum? Status { get; set; }
        /// <summary>
        /// The type of the job
        /// </summary>
        /// <value>The type of the job</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        public TypeEnum? Type { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityPlanJobResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ActivityPlanJobResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityPlanJobResponse" /> class.
        /// </summary>
        /// <param name="Id">The globally unique identifier for the object. (required).</param>
        /// <param name="Status">The status of the job (required).</param>
        /// <param name="Exceptions">The list of exceptions that occurred while running this activity plan job. These are exceptions that affect individual occurrences but didn&#39;t prevent the job from completing (required).</param>
        /// <param name="Error">Error details if status &#x3D;&#x3D; &#39;Error&#39;. These are errors that caused the job to fail to complete.</param>
        /// <param name="ActivityPlan">The activity plan associated with this job (required).</param>
        /// <param name="Type">The type of the job (required).</param>
        /// <param name="Occurrence">The occurrence associated with this job if type &#x3D;&#x3D; &#39;DeleteOccurrence&#39;.</param>
        public ActivityPlanJobResponse(string Id = null, StatusEnum? Status = null, List<ActivityPlanJobException> Exceptions = null, ErrorBody Error = null, ActivityPlanStructureWithOccurrenceSessionsUsersReference ActivityPlan = null, TypeEnum? Type = null, ActivityPlanOccurrenceReference Occurrence = null)
        {
            this.Id = Id;
            this.Status = Status;
            this.Exceptions = Exceptions;
            this.Error = Error;
            this.ActivityPlan = ActivityPlan;
            this.Type = Type;
            this.Occurrence = Occurrence;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }





        /// <summary>
        /// The list of exceptions that occurred while running this activity plan job. These are exceptions that affect individual occurrences but didn&#39;t prevent the job from completing
        /// </summary>
        /// <value>The list of exceptions that occurred while running this activity plan job. These are exceptions that affect individual occurrences but didn&#39;t prevent the job from completing</value>
        [DataMember(Name="exceptions", EmitDefaultValue=false)]
        public List<ActivityPlanJobException> Exceptions { get; set; }



        /// <summary>
        /// Error details if status &#x3D;&#x3D; &#39;Error&#39;. These are errors that caused the job to fail to complete
        /// </summary>
        /// <value>Error details if status &#x3D;&#x3D; &#39;Error&#39;. These are errors that caused the job to fail to complete</value>
        [DataMember(Name="error", EmitDefaultValue=false)]
        public ErrorBody Error { get; set; }



        /// <summary>
        /// The activity plan associated with this job
        /// </summary>
        /// <value>The activity plan associated with this job</value>
        [DataMember(Name="activityPlan", EmitDefaultValue=false)]
        public ActivityPlanStructureWithOccurrenceSessionsUsersReference ActivityPlan { get; set; }





        /// <summary>
        /// The occurrence associated with this job if type &#x3D;&#x3D; &#39;DeleteOccurrence&#39;
        /// </summary>
        /// <value>The occurrence associated with this job if type &#x3D;&#x3D; &#39;DeleteOccurrence&#39;</value>
        [DataMember(Name="occurrence", EmitDefaultValue=false)]
        public ActivityPlanOccurrenceReference Occurrence { get; set; }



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
            sb.Append("class ActivityPlanJobResponse {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  Exceptions: ").Append(Exceptions).Append("\n");
            sb.Append("  Error: ").Append(Error).Append("\n");
            sb.Append("  ActivityPlan: ").Append(ActivityPlan).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Occurrence: ").Append(Occurrence).Append("\n");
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
            return this.Equals(obj as ActivityPlanJobResponse);
        }

        /// <summary>
        /// Returns true if ActivityPlanJobResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of ActivityPlanJobResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ActivityPlanJobResponse other)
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
                    this.Status == other.Status ||
                    this.Status != null &&
                    this.Status.Equals(other.Status)
                ) &&
                (
                    this.Exceptions == other.Exceptions ||
                    this.Exceptions != null &&
                    this.Exceptions.SequenceEqual(other.Exceptions)
                ) &&
                (
                    this.Error == other.Error ||
                    this.Error != null &&
                    this.Error.Equals(other.Error)
                ) &&
                (
                    this.ActivityPlan == other.ActivityPlan ||
                    this.ActivityPlan != null &&
                    this.ActivityPlan.Equals(other.ActivityPlan)
                ) &&
                (
                    this.Type == other.Type ||
                    this.Type != null &&
                    this.Type.Equals(other.Type)
                ) &&
                (
                    this.Occurrence == other.Occurrence ||
                    this.Occurrence != null &&
                    this.Occurrence.Equals(other.Occurrence)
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

                if (this.Status != null)
                    hash = hash * 59 + this.Status.GetHashCode();

                if (this.Exceptions != null)
                    hash = hash * 59 + this.Exceptions.GetHashCode();

                if (this.Error != null)
                    hash = hash * 59 + this.Error.GetHashCode();

                if (this.ActivityPlan != null)
                    hash = hash * 59 + this.ActivityPlan.GetHashCode();

                if (this.Type != null)
                    hash = hash * 59 + this.Type.GetHashCode();

                if (this.Occurrence != null)
                    hash = hash * 59 + this.Occurrence.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
