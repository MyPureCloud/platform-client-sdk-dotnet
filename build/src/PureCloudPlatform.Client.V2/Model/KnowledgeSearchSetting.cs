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
    /// KnowledgeSearchSetting
    /// </summary>
    [DataContract]
    public partial class KnowledgeSearchSetting :  IEquatable<KnowledgeSearchSetting>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="KnowledgeSearchSetting" /> class.
        /// </summary>
        /// <param name="ConfidenceThreshold">Minimum confidenceThreshold a search result must have to be returned. Valid range is 0.0 to 1.0. The default is 0.0, which returns results without applying a confidence filter..</param>
        public KnowledgeSearchSetting(float? ConfidenceThreshold = null)
        {
            this.ConfidenceThreshold = ConfidenceThreshold;
            
        }
        


        /// <summary>
        /// Minimum confidenceThreshold a search result must have to be returned. Valid range is 0.0 to 1.0. The default is 0.0, which returns results without applying a confidence filter.
        /// </summary>
        /// <value>Minimum confidenceThreshold a search result must have to be returned. Valid range is 0.0 to 1.0. The default is 0.0, which returns results without applying a confidence filter.</value>
        [DataMember(Name="confidenceThreshold", EmitDefaultValue=false)]
        public float? ConfidenceThreshold { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class KnowledgeSearchSetting {\n");

            sb.Append("  ConfidenceThreshold: ").Append(ConfidenceThreshold).Append("\n");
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
            return this.Equals(obj as KnowledgeSearchSetting);
        }

        /// <summary>
        /// Returns true if KnowledgeSearchSetting instances are equal
        /// </summary>
        /// <param name="other">Instance of KnowledgeSearchSetting to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(KnowledgeSearchSetting other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.ConfidenceThreshold == other.ConfidenceThreshold ||
                    this.ConfidenceThreshold != null &&
                    this.ConfidenceThreshold.Equals(other.ConfidenceThreshold)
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
                if (this.ConfidenceThreshold != null)
                    hash = hash * 59 + this.ConfidenceThreshold.GetHashCode();

                return hash;
            }
        }
    }

}
