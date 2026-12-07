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
    /// DataExtractionFileUrl
    /// </summary>
    [DataContract]
    public partial class DataExtractionFileUrl :  IEquatable<DataExtractionFileUrl>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataExtractionFileUrl" /> class.
        /// </summary>
        /// <param name="Id">The unique identifier for the file.</param>
        /// <param name="SignedUrl">Cloudfront URL for the file.</param>
        public DataExtractionFileUrl(string Id = null, string SignedUrl = null)
        {
            this.Id = Id;
            this.SignedUrl = SignedUrl;
            
        }
        


        /// <summary>
        /// The unique identifier for the file
        /// </summary>
        /// <value>The unique identifier for the file</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// Cloudfront URL for the file
        /// </summary>
        /// <value>Cloudfront URL for the file</value>
        [DataMember(Name="signedUrl", EmitDefaultValue=false)]
        public string SignedUrl { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class DataExtractionFileUrl {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  SignedUrl: ").Append(SignedUrl).Append("\n");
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
            return this.Equals(obj as DataExtractionFileUrl);
        }

        /// <summary>
        /// Returns true if DataExtractionFileUrl instances are equal
        /// </summary>
        /// <param name="other">Instance of DataExtractionFileUrl to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(DataExtractionFileUrl other)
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
                    this.SignedUrl == other.SignedUrl ||
                    this.SignedUrl != null &&
                    this.SignedUrl.Equals(other.SignedUrl)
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

                if (this.SignedUrl != null)
                    hash = hash * 59 + this.SignedUrl.GetHashCode();

                return hash;
            }
        }
    }

}
