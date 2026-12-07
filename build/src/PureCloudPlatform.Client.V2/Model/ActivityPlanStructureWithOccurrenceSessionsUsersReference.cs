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
    /// ActivityPlanStructureWithOccurrenceSessionsUsersReference
    /// </summary>
    [DataContract]
    public partial class ActivityPlanStructureWithOccurrenceSessionsUsersReference :  IEquatable<ActivityPlanStructureWithOccurrenceSessionsUsersReference>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityPlanStructureWithOccurrenceSessionsUsersReference" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ActivityPlanStructureWithOccurrenceSessionsUsersReference() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityPlanStructureWithOccurrenceSessionsUsersReference" /> class.
        /// </summary>
        /// <param name="Id">The globally unique identifier for the object. (required).</param>
        /// <param name="Occurrences">The occurrences to delete from this activity plan (required).</param>
        public ActivityPlanStructureWithOccurrenceSessionsUsersReference(string Id = null, List<ActivityPlanOccurrenceSessionsUsersStructureReference> Occurrences = null)
        {
            this.Id = Id;
            this.Occurrences = Occurrences;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// The occurrences to delete from this activity plan
        /// </summary>
        /// <value>The occurrences to delete from this activity plan</value>
        [DataMember(Name="occurrences", EmitDefaultValue=false)]
        public List<ActivityPlanOccurrenceSessionsUsersStructureReference> Occurrences { get; set; }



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
            sb.Append("class ActivityPlanStructureWithOccurrenceSessionsUsersReference {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Occurrences: ").Append(Occurrences).Append("\n");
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
            return this.Equals(obj as ActivityPlanStructureWithOccurrenceSessionsUsersReference);
        }

        /// <summary>
        /// Returns true if ActivityPlanStructureWithOccurrenceSessionsUsersReference instances are equal
        /// </summary>
        /// <param name="other">Instance of ActivityPlanStructureWithOccurrenceSessionsUsersReference to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ActivityPlanStructureWithOccurrenceSessionsUsersReference other)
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
                    this.Occurrences == other.Occurrences ||
                    this.Occurrences != null &&
                    this.Occurrences.SequenceEqual(other.Occurrences)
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

                if (this.Occurrences != null)
                    hash = hash * 59 + this.Occurrences.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
