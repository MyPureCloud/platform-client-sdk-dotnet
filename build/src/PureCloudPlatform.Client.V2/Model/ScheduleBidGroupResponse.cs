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
    /// ScheduleBidGroupResponse
    /// </summary>
    [DataContract]
    public partial class ScheduleBidGroupResponse :  IEquatable<ScheduleBidGroupResponse>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="ScheduleBidGroupResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ScheduleBidGroupResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ScheduleBidGroupResponse" /> class.
        /// </summary>
        /// <param name="Id">The globally unique identifier for the object. (required).</param>
        /// <param name="ScheduleBidGroup">The schedule bid group (required).</param>
        /// <param name="Metadata">The metadata of the bid group (required).</param>
        public ScheduleBidGroupResponse(string Id = null, ScheduleBidGroup ScheduleBidGroup = null, WorkPlanBidMetadata Metadata = null)
        {
            this.Id = Id;
            this.ScheduleBidGroup = ScheduleBidGroup;
            this.Metadata = Metadata;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// The schedule bid group
        /// </summary>
        /// <value>The schedule bid group</value>
        [DataMember(Name="scheduleBidGroup", EmitDefaultValue=false)]
        public ScheduleBidGroup ScheduleBidGroup { get; set; }



        /// <summary>
        /// The metadata of the bid group
        /// </summary>
        /// <value>The metadata of the bid group</value>
        [DataMember(Name="metadata", EmitDefaultValue=false)]
        public WorkPlanBidMetadata Metadata { get; set; }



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
            sb.Append("class ScheduleBidGroupResponse {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  ScheduleBidGroup: ").Append(ScheduleBidGroup).Append("\n");
            sb.Append("  Metadata: ").Append(Metadata).Append("\n");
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
            return this.Equals(obj as ScheduleBidGroupResponse);
        }

        /// <summary>
        /// Returns true if ScheduleBidGroupResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of ScheduleBidGroupResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ScheduleBidGroupResponse other)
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
                    this.ScheduleBidGroup == other.ScheduleBidGroup ||
                    this.ScheduleBidGroup != null &&
                    this.ScheduleBidGroup.Equals(other.ScheduleBidGroup)
                ) &&
                (
                    this.Metadata == other.Metadata ||
                    this.Metadata != null &&
                    this.Metadata.Equals(other.Metadata)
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

                if (this.ScheduleBidGroup != null)
                    hash = hash * 59 + this.ScheduleBidGroup.GetHashCode();

                if (this.Metadata != null)
                    hash = hash * 59 + this.Metadata.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
