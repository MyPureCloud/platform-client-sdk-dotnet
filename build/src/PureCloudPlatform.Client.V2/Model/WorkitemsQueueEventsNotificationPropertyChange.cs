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
    /// WorkitemsQueueEventsNotificationPropertyChange
    /// </summary>
    [DataContract]
    public partial class WorkitemsQueueEventsNotificationPropertyChange :  IEquatable<WorkitemsQueueEventsNotificationPropertyChange>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WorkitemsQueueEventsNotificationPropertyChange" /> class.
        /// </summary>
        /// <param name="Property">Property.</param>
        /// <param name="OldValues">OldValues.</param>
        /// <param name="NewValues">NewValues.</param>
        public WorkitemsQueueEventsNotificationPropertyChange(string Property = null, List<string> OldValues = null, List<string> NewValues = null)
        {
            this.Property = Property;
            this.OldValues = OldValues;
            this.NewValues = NewValues;
            
        }
        


        /// <summary>
        /// Gets or Sets Property
        /// </summary>
        [DataMember(Name="property", EmitDefaultValue=false)]
        public string Property { get; set; }



        /// <summary>
        /// Gets or Sets OldValues
        /// </summary>
        [DataMember(Name="oldValues", EmitDefaultValue=false)]
        public List<string> OldValues { get; set; }



        /// <summary>
        /// Gets or Sets NewValues
        /// </summary>
        [DataMember(Name="newValues", EmitDefaultValue=false)]
        public List<string> NewValues { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class WorkitemsQueueEventsNotificationPropertyChange {\n");

            sb.Append("  Property: ").Append(Property).Append("\n");
            sb.Append("  OldValues: ").Append(OldValues).Append("\n");
            sb.Append("  NewValues: ").Append(NewValues).Append("\n");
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
            return this.Equals(obj as WorkitemsQueueEventsNotificationPropertyChange);
        }

        /// <summary>
        /// Returns true if WorkitemsQueueEventsNotificationPropertyChange instances are equal
        /// </summary>
        /// <param name="other">Instance of WorkitemsQueueEventsNotificationPropertyChange to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WorkitemsQueueEventsNotificationPropertyChange other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Property == other.Property ||
                    this.Property != null &&
                    this.Property.Equals(other.Property)
                ) &&
                (
                    this.OldValues == other.OldValues ||
                    this.OldValues != null &&
                    this.OldValues.SequenceEqual(other.OldValues)
                ) &&
                (
                    this.NewValues == other.NewValues ||
                    this.NewValues != null &&
                    this.NewValues.SequenceEqual(other.NewValues)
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
                if (this.Property != null)
                    hash = hash * 59 + this.Property.GetHashCode();

                if (this.OldValues != null)
                    hash = hash * 59 + this.OldValues.GetHashCode();

                if (this.NewValues != null)
                    hash = hash * 59 + this.NewValues.GetHashCode();

                return hash;
            }
        }
    }

}
