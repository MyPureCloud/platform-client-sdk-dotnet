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
    /// WorkitemSettings
    /// </summary>
    [DataContract]
    public partial class WorkitemSettings :  IEquatable<WorkitemSettings>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WorkitemSettings" /> class.
        /// </summary>
        /// <param name="WorktypeId">The UUID of the Worktype..</param>
        public WorkitemSettings(string WorktypeId = null)
        {
            this.WorktypeId = WorktypeId;
            
        }
        


        /// <summary>
        /// The UUID of the Worktype.
        /// </summary>
        /// <value>The UUID of the Worktype.</value>
        [DataMember(Name="worktypeId", EmitDefaultValue=false)]
        public string WorktypeId { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class WorkitemSettings {\n");

            sb.Append("  WorktypeId: ").Append(WorktypeId).Append("\n");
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
            return this.Equals(obj as WorkitemSettings);
        }

        /// <summary>
        /// Returns true if WorkitemSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of WorkitemSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WorkitemSettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.WorktypeId == other.WorktypeId ||
                    this.WorktypeId != null &&
                    this.WorktypeId.Equals(other.WorktypeId)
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
                if (this.WorktypeId != null)
                    hash = hash * 59 + this.WorktypeId.GetHashCode();

                return hash;
            }
        }
    }

}
