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
    /// CapabilitiesWorkitemsSupport
    /// </summary>
    [DataContract]
    public partial class CapabilitiesWorkitemsSupport :  IEquatable<CapabilitiesWorkitemsSupport>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesWorkitemsSupport" /> class.
        /// </summary>
        /// <param name="Events">Events.</param>
        public CapabilitiesWorkitemsSupport(List<CapabilitiesWorkitemEvent> Events = null)
        {
            this.Events = Events;
            
        }
        


        /// <summary>
        /// Gets or Sets Events
        /// </summary>
        [DataMember(Name="events", EmitDefaultValue=false)]
        public List<CapabilitiesWorkitemEvent> Events { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesWorkitemsSupport {\n");

            sb.Append("  Events: ").Append(Events).Append("\n");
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
            return this.Equals(obj as CapabilitiesWorkitemsSupport);
        }

        /// <summary>
        /// Returns true if CapabilitiesWorkitemsSupport instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesWorkitemsSupport to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesWorkitemsSupport other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Events == other.Events ||
                    this.Events != null &&
                    this.Events.SequenceEqual(other.Events)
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
                if (this.Events != null)
                    hash = hash * 59 + this.Events.GetHashCode();

                return hash;
            }
        }
    }

}
