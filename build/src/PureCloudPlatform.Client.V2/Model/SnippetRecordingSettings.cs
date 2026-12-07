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
    /// SnippetRecordingSettings
    /// </summary>
    [DataContract]
    public partial class SnippetRecordingSettings :  IEquatable<SnippetRecordingSettings>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SnippetRecordingSettings" /> class.
        /// </summary>
        /// <param name="DaysToArchive">The number of days after a snippet recording has ended before it is archived. Use -1 to never archive, or a positive number.</param>
        /// <param name="DaysToDelete">The number of days after a snippet recording has ended before it is deleted. Use -1 to retain indefinitely, or a positive number.</param>
        /// <param name="ExportIntegration">The aws-s3-recording-bulk-actions-integration used for snippet recording exports..</param>
        public SnippetRecordingSettings(int? DaysToArchive = null, int? DaysToDelete = null, DomainEntityRef ExportIntegration = null)
        {
            this.DaysToArchive = DaysToArchive;
            this.DaysToDelete = DaysToDelete;
            this.ExportIntegration = ExportIntegration;
            
        }
        


        /// <summary>
        /// The number of days after a snippet recording has ended before it is archived. Use -1 to never archive, or a positive number
        /// </summary>
        /// <value>The number of days after a snippet recording has ended before it is archived. Use -1 to never archive, or a positive number</value>
        [DataMember(Name="daysToArchive", EmitDefaultValue=false)]
        public int? DaysToArchive { get; set; }



        /// <summary>
        /// The number of days after a snippet recording has ended before it is deleted. Use -1 to retain indefinitely, or a positive number
        /// </summary>
        /// <value>The number of days after a snippet recording has ended before it is deleted. Use -1 to retain indefinitely, or a positive number</value>
        [DataMember(Name="daysToDelete", EmitDefaultValue=false)]
        public int? DaysToDelete { get; set; }



        /// <summary>
        /// The aws-s3-recording-bulk-actions-integration used for snippet recording exports.
        /// </summary>
        /// <value>The aws-s3-recording-bulk-actions-integration used for snippet recording exports.</value>
        [DataMember(Name="exportIntegration", EmitDefaultValue=false)]
        public DomainEntityRef ExportIntegration { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class SnippetRecordingSettings {\n");

            sb.Append("  DaysToArchive: ").Append(DaysToArchive).Append("\n");
            sb.Append("  DaysToDelete: ").Append(DaysToDelete).Append("\n");
            sb.Append("  ExportIntegration: ").Append(ExportIntegration).Append("\n");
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
            return this.Equals(obj as SnippetRecordingSettings);
        }

        /// <summary>
        /// Returns true if SnippetRecordingSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of SnippetRecordingSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(SnippetRecordingSettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.DaysToArchive == other.DaysToArchive ||
                    this.DaysToArchive != null &&
                    this.DaysToArchive.Equals(other.DaysToArchive)
                ) &&
                (
                    this.DaysToDelete == other.DaysToDelete ||
                    this.DaysToDelete != null &&
                    this.DaysToDelete.Equals(other.DaysToDelete)
                ) &&
                (
                    this.ExportIntegration == other.ExportIntegration ||
                    this.ExportIntegration != null &&
                    this.ExportIntegration.Equals(other.ExportIntegration)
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
                if (this.DaysToArchive != null)
                    hash = hash * 59 + this.DaysToArchive.GetHashCode();

                if (this.DaysToDelete != null)
                    hash = hash * 59 + this.DaysToDelete.GetHashCode();

                if (this.ExportIntegration != null)
                    hash = hash * 59 + this.ExportIntegration.GetHashCode();

                return hash;
            }
        }
    }

}
