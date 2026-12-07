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
    /// ActivityPlanOccurrenceListing
    /// </summary>
    [DataContract]
    public partial class ActivityPlanOccurrenceListing :  IEquatable<ActivityPlanOccurrenceListing>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityPlanOccurrenceListing" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ActivityPlanOccurrenceListing() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityPlanOccurrenceListing" /> class.
        /// </summary>
        /// <param name="Entities">Entities.</param>
        /// <param name="Schedules">A list of schedules to which the sessions are attached. Reference this by index to resolve the schedule for a particular session (required).</param>
        public ActivityPlanOccurrenceListing(List<ActivityPlanOccurrenceListItem> Entities = null, List<BuScheduleSummary> Schedules = null)
        {
            this.Entities = Entities;
            this.Schedules = Schedules;
            
        }
        


        /// <summary>
        /// Gets or Sets Entities
        /// </summary>
        [DataMember(Name="entities", EmitDefaultValue=false)]
        public List<ActivityPlanOccurrenceListItem> Entities { get; set; }



        /// <summary>
        /// A list of schedules to which the sessions are attached. Reference this by index to resolve the schedule for a particular session
        /// </summary>
        /// <value>A list of schedules to which the sessions are attached. Reference this by index to resolve the schedule for a particular session</value>
        [DataMember(Name="schedules", EmitDefaultValue=false)]
        public List<BuScheduleSummary> Schedules { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ActivityPlanOccurrenceListing {\n");

            sb.Append("  Entities: ").Append(Entities).Append("\n");
            sb.Append("  Schedules: ").Append(Schedules).Append("\n");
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
            return this.Equals(obj as ActivityPlanOccurrenceListing);
        }

        /// <summary>
        /// Returns true if ActivityPlanOccurrenceListing instances are equal
        /// </summary>
        /// <param name="other">Instance of ActivityPlanOccurrenceListing to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ActivityPlanOccurrenceListing other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Entities == other.Entities ||
                    this.Entities != null &&
                    this.Entities.SequenceEqual(other.Entities)
                ) &&
                (
                    this.Schedules == other.Schedules ||
                    this.Schedules != null &&
                    this.Schedules.SequenceEqual(other.Schedules)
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
                if (this.Entities != null)
                    hash = hash * 59 + this.Entities.GetHashCode();

                if (this.Schedules != null)
                    hash = hash * 59 + this.Schedules.GetHashCode();

                return hash;
            }
        }
    }

}
