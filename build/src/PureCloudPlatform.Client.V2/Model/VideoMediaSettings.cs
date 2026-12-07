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
    /// VideoMediaSettings
    /// </summary>
    [DataContract]
    public partial class VideoMediaSettings :  IEquatable<VideoMediaSettings>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMediaSettings" /> class.
        /// </summary>
        /// <param name="Deployment">The web messaging deployment that video sessions for this queue originate from..</param>
        public VideoMediaSettings(AddressableEntityRef Deployment = null)
        {
            this.Deployment = Deployment;
            
        }
        


        /// <summary>
        /// The web messaging deployment that video sessions for this queue originate from.
        /// </summary>
        /// <value>The web messaging deployment that video sessions for this queue originate from.</value>
        [DataMember(Name="deployment", EmitDefaultValue=false)]
        public AddressableEntityRef Deployment { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class VideoMediaSettings {\n");

            sb.Append("  Deployment: ").Append(Deployment).Append("\n");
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
            return this.Equals(obj as VideoMediaSettings);
        }

        /// <summary>
        /// Returns true if VideoMediaSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of VideoMediaSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(VideoMediaSettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Deployment == other.Deployment ||
                    this.Deployment != null &&
                    this.Deployment.Equals(other.Deployment)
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
                if (this.Deployment != null)
                    hash = hash * 59 + this.Deployment.GetHashCode();

                return hash;
            }
        }
    }

}
