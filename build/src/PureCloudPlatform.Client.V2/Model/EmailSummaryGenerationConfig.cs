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
    /// EmailSummaryGenerationConfig
    /// </summary>
    [DataContract]
    public partial class EmailSummaryGenerationConfig :  IEquatable<EmailSummaryGenerationConfig>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailSummaryGenerationConfig" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected EmailSummaryGenerationConfig() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="EmailSummaryGenerationConfig" /> class.
        /// </summary>
        /// <param name="Enabled">Email summary is enabled. (required).</param>
        /// <param name="SummarySetting">Configured summary setting object..</param>
        public EmailSummaryGenerationConfig(bool? Enabled = null, EmailSummarySettingsEntity SummarySetting = null)
        {
            this.Enabled = Enabled;
            this.SummarySetting = SummarySetting;
            
        }
        


        /// <summary>
        /// Email summary is enabled.
        /// </summary>
        /// <value>Email summary is enabled.</value>
        [DataMember(Name="enabled", EmitDefaultValue=false)]
        public bool? Enabled { get; set; }



        /// <summary>
        /// Configured summary setting object.
        /// </summary>
        /// <value>Configured summary setting object.</value>
        [DataMember(Name="summarySetting", EmitDefaultValue=false)]
        public EmailSummarySettingsEntity SummarySetting { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EmailSummaryGenerationConfig {\n");

            sb.Append("  Enabled: ").Append(Enabled).Append("\n");
            sb.Append("  SummarySetting: ").Append(SummarySetting).Append("\n");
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
            return this.Equals(obj as EmailSummaryGenerationConfig);
        }

        /// <summary>
        /// Returns true if EmailSummaryGenerationConfig instances are equal
        /// </summary>
        /// <param name="other">Instance of EmailSummaryGenerationConfig to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EmailSummaryGenerationConfig other)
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
                    this.SummarySetting == other.SummarySetting ||
                    this.SummarySetting != null &&
                    this.SummarySetting.Equals(other.SummarySetting)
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

                if (this.SummarySetting != null)
                    hash = hash * 59 + this.SummarySetting.GetHashCode();

                return hash;
            }
        }
    }

}
