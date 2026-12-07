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
    /// TestTopicPhraseJobs
    /// </summary>
    [DataContract]
    public partial class TestTopicPhraseJobs :  IEquatable<TestTopicPhraseJobs>
    {
        /// <summary>
        /// Gets or Sets State
        /// </summary>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum StateEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Running for "Running"
            /// </summary>
            [EnumMember(Value = "Running")]
            Running,
            
            /// <summary>
            /// Enum Completed for "Completed"
            /// </summary>
            [EnumMember(Value = "Completed")]
            Completed,
            
            /// <summary>
            /// Enum Failed for "Failed"
            /// </summary>
            [EnumMember(Value = "Failed")]
            Failed
        }
        /// <summary>
        /// Gets or Sets EntityType
        /// </summary>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum EntityTypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Topic for "TOPIC"
            /// </summary>
            [EnumMember(Value = "TOPIC")]
            Topic,
            
            /// <summary>
            /// Enum Program for "PROGRAM"
            /// </summary>
            [EnumMember(Value = "PROGRAM")]
            Program,
            
            /// <summary>
            /// Enum ProgramTopicLink for "PROGRAM_TOPIC_LINK"
            /// </summary>
            [EnumMember(Value = "PROGRAM_TOPIC_LINK")]
            ProgramTopicLink,
            
            /// <summary>
            /// Enum TopicPhrase for "TOPIC_PHRASE"
            /// </summary>
            [EnumMember(Value = "TOPIC_PHRASE")]
            TopicPhrase
        }
        /// <summary>
        /// Gets or Sets State
        /// </summary>
        [DataMember(Name="state", EmitDefaultValue=false)]
        public StateEnum? State { get; set; }
        /// <summary>
        /// Gets or Sets EntityType
        /// </summary>
        [DataMember(Name="entityType", EmitDefaultValue=false)]
        public EntityTypeEnum? EntityType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="TestTopicPhraseJobs" /> class.
        /// </summary>
        /// <param name="State">State.</param>
        /// <param name="CreatedBy">CreatedBy.</param>
        /// <param name="DateCreated">Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="DateModified">Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="ProcessedTranscriptsCount">Total count of transcripts processed. 0 until the job is completed.</param>
        /// <param name="MatchedTranscriptsCount">Count of transcripts that matched the phrase. 0 until the job is completed.</param>
        /// <param name="Action">Action.</param>
        /// <param name="EntityType">EntityType.</param>
        public TestTopicPhraseJobs(StateEnum? State = null, AddressableEntityRef CreatedBy = null, DateTime? DateCreated = null, DateTime? DateModified = null, int? ProcessedTranscriptsCount = null, int? MatchedTranscriptsCount = null, string Action = null, EntityTypeEnum? EntityType = null)
        {
            this.State = State;
            this.CreatedBy = CreatedBy;
            this.DateCreated = DateCreated;
            this.DateModified = DateModified;
            this.ProcessedTranscriptsCount = ProcessedTranscriptsCount;
            this.MatchedTranscriptsCount = MatchedTranscriptsCount;
            this.Action = Action;
            this.EntityType = EntityType;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; private set; }





        /// <summary>
        /// Gets or Sets CreatedBy
        /// </summary>
        [DataMember(Name="createdBy", EmitDefaultValue=false)]
        public AddressableEntityRef CreatedBy { get; set; }



        /// <summary>
        /// Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateCreated", EmitDefaultValue=false)]
        public DateTime? DateCreated { get; set; }



        /// <summary>
        /// Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateModified", EmitDefaultValue=false)]
        public DateTime? DateModified { get; set; }



        /// <summary>
        /// Total count of transcripts processed. 0 until the job is completed
        /// </summary>
        /// <value>Total count of transcripts processed. 0 until the job is completed</value>
        [DataMember(Name="processedTranscriptsCount", EmitDefaultValue=false)]
        public int? ProcessedTranscriptsCount { get; set; }



        /// <summary>
        /// Count of transcripts that matched the phrase. 0 until the job is completed
        /// </summary>
        /// <value>Count of transcripts that matched the phrase. 0 until the job is completed</value>
        [DataMember(Name="matchedTranscriptsCount", EmitDefaultValue=false)]
        public int? MatchedTranscriptsCount { get; set; }



        /// <summary>
        /// Gets or Sets Action
        /// </summary>
        [DataMember(Name="action", EmitDefaultValue=false)]
        public string Action { get; set; }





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
            sb.Append("class TestTopicPhraseJobs {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  CreatedBy: ").Append(CreatedBy).Append("\n");
            sb.Append("  DateCreated: ").Append(DateCreated).Append("\n");
            sb.Append("  DateModified: ").Append(DateModified).Append("\n");
            sb.Append("  ProcessedTranscriptsCount: ").Append(ProcessedTranscriptsCount).Append("\n");
            sb.Append("  MatchedTranscriptsCount: ").Append(MatchedTranscriptsCount).Append("\n");
            sb.Append("  Action: ").Append(Action).Append("\n");
            sb.Append("  EntityType: ").Append(EntityType).Append("\n");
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
            return this.Equals(obj as TestTopicPhraseJobs);
        }

        /// <summary>
        /// Returns true if TestTopicPhraseJobs instances are equal
        /// </summary>
        /// <param name="other">Instance of TestTopicPhraseJobs to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TestTopicPhraseJobs other)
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
                    this.State == other.State ||
                    this.State != null &&
                    this.State.Equals(other.State)
                ) &&
                (
                    this.CreatedBy == other.CreatedBy ||
                    this.CreatedBy != null &&
                    this.CreatedBy.Equals(other.CreatedBy)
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
                    this.ProcessedTranscriptsCount == other.ProcessedTranscriptsCount ||
                    this.ProcessedTranscriptsCount != null &&
                    this.ProcessedTranscriptsCount.Equals(other.ProcessedTranscriptsCount)
                ) &&
                (
                    this.MatchedTranscriptsCount == other.MatchedTranscriptsCount ||
                    this.MatchedTranscriptsCount != null &&
                    this.MatchedTranscriptsCount.Equals(other.MatchedTranscriptsCount)
                ) &&
                (
                    this.Action == other.Action ||
                    this.Action != null &&
                    this.Action.Equals(other.Action)
                ) &&
                (
                    this.EntityType == other.EntityType ||
                    this.EntityType != null &&
                    this.EntityType.Equals(other.EntityType)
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

                if (this.State != null)
                    hash = hash * 59 + this.State.GetHashCode();

                if (this.CreatedBy != null)
                    hash = hash * 59 + this.CreatedBy.GetHashCode();

                if (this.DateCreated != null)
                    hash = hash * 59 + this.DateCreated.GetHashCode();

                if (this.DateModified != null)
                    hash = hash * 59 + this.DateModified.GetHashCode();

                if (this.ProcessedTranscriptsCount != null)
                    hash = hash * 59 + this.ProcessedTranscriptsCount.GetHashCode();

                if (this.MatchedTranscriptsCount != null)
                    hash = hash * 59 + this.MatchedTranscriptsCount.GetHashCode();

                if (this.Action != null)
                    hash = hash * 59 + this.Action.GetHashCode();

                if (this.EntityType != null)
                    hash = hash * 59 + this.EntityType.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
