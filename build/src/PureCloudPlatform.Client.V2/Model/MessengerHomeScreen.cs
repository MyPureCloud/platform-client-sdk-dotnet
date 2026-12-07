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
    /// MessengerHomeScreen
    /// </summary>
    [DataContract]
    public partial class MessengerHomeScreen :  IEquatable<MessengerHomeScreen>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MessengerHomeScreen" /> class.
        /// </summary>
        /// <param name="Enabled">whether or not homescreen is enabled.</param>
        /// <param name="LogoUrl">to capture uploaded company logoUrl.</param>
        public MessengerHomeScreen(bool? Enabled = null, string LogoUrl = null)
        {
            this.Enabled = Enabled;
            this.LogoUrl = LogoUrl;
            
        }
        


        /// <summary>
        /// whether or not homescreen is enabled
        /// </summary>
        /// <value>whether or not homescreen is enabled</value>
        [DataMember(Name="enabled", EmitDefaultValue=false)]
        public bool? Enabled { get; set; }



        /// <summary>
        /// to capture uploaded company logoUrl
        /// </summary>
        /// <value>to capture uploaded company logoUrl</value>
        [DataMember(Name="logoUrl", EmitDefaultValue=false)]
        public string LogoUrl { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class MessengerHomeScreen {\n");

            sb.Append("  Enabled: ").Append(Enabled).Append("\n");
            sb.Append("  LogoUrl: ").Append(LogoUrl).Append("\n");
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
            return this.Equals(obj as MessengerHomeScreen);
        }

        /// <summary>
        /// Returns true if MessengerHomeScreen instances are equal
        /// </summary>
        /// <param name="other">Instance of MessengerHomeScreen to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(MessengerHomeScreen other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Enabled == other.Enabled ||
                    this.Enabled != null &&
                    this.Enabled.Equals(other.Enabled)
                ) &&
                (
                    this.LogoUrl == other.LogoUrl ||
                    this.LogoUrl != null &&
                    this.LogoUrl.Equals(other.LogoUrl)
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
                if (this.Enabled != null)
                    hash = hash * 59 + this.Enabled.GetHashCode();

                if (this.LogoUrl != null)
                    hash = hash * 59 + this.LogoUrl.GetHashCode();

                return hash;
            }
        }
    }

}
