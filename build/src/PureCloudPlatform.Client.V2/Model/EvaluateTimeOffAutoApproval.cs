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
    /// EvaluateTimeOffAutoApproval
    /// </summary>
    [DataContract]
    public partial class EvaluateTimeOffAutoApproval :  IEquatable<EvaluateTimeOffAutoApproval>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluateTimeOffAutoApproval" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected EvaluateTimeOffAutoApproval() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluateTimeOffAutoApproval" /> class.
        /// </summary>
        /// <param name="TimeOffRequestId">The unique identifier of the time-off request to evaluate (required).</param>
        /// <param name="UserId">The unique identifier of the user associated with the time-off request (required).</param>
        /// <param name="Metadata">The version metadata of the time-off request (required).</param>
        public EvaluateTimeOffAutoApproval(string TimeOffRequestId = null, string UserId = null, WfmVersionedEntityMetadata Metadata = null)
        {
            this.TimeOffRequestId = TimeOffRequestId;
            this.UserId = UserId;
            this.Metadata = Metadata;
            
        }
        


        /// <summary>
        /// The unique identifier of the time-off request to evaluate
        /// </summary>
        /// <value>The unique identifier of the time-off request to evaluate</value>
        [DataMember(Name="timeOffRequestId", EmitDefaultValue=false)]
        public string TimeOffRequestId { get; set; }



        /// <summary>
        /// The unique identifier of the user associated with the time-off request
        /// </summary>
        /// <value>The unique identifier of the user associated with the time-off request</value>
        [DataMember(Name="userId", EmitDefaultValue=false)]
        public string UserId { get; set; }



        /// <summary>
        /// The version metadata of the time-off request
        /// </summary>
        /// <value>The version metadata of the time-off request</value>
        [DataMember(Name="metadata", EmitDefaultValue=false)]
        public WfmVersionedEntityMetadata Metadata { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EvaluateTimeOffAutoApproval {\n");

            sb.Append("  TimeOffRequestId: ").Append(TimeOffRequestId).Append("\n");
            sb.Append("  UserId: ").Append(UserId).Append("\n");
            sb.Append("  Metadata: ").Append(Metadata).Append("\n");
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
            return this.Equals(obj as EvaluateTimeOffAutoApproval);
        }

        /// <summary>
        /// Returns true if EvaluateTimeOffAutoApproval instances are equal
        /// </summary>
        /// <param name="other">Instance of EvaluateTimeOffAutoApproval to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EvaluateTimeOffAutoApproval other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.TimeOffRequestId == other.TimeOffRequestId ||
                    this.TimeOffRequestId != null &&
                    this.TimeOffRequestId.Equals(other.TimeOffRequestId)
                ) &&
                (
                    this.UserId == other.UserId ||
                    this.UserId != null &&
                    this.UserId.Equals(other.UserId)
                ) &&
                (
                    this.Metadata == other.Metadata ||
                    this.Metadata != null &&
                    this.Metadata.Equals(other.Metadata)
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
                if (this.TimeOffRequestId != null)
                    hash = hash * 59 + this.TimeOffRequestId.GetHashCode();

                if (this.UserId != null)
                    hash = hash * 59 + this.UserId.GetHashCode();

                if (this.Metadata != null)
                    hash = hash * 59 + this.Metadata.GetHashCode();

                return hash;
            }
        }
    }

}
