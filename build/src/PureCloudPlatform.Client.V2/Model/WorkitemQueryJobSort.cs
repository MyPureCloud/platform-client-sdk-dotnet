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
    /// WorkitemQueryJobSort
    /// </summary>
    [DataContract]
    public partial class WorkitemQueryJobSort :  IEquatable<WorkitemQueryJobSort>
    {
        /// <summary>
        /// Specify an attribute for sorting. Use 'customFields' to sort by a custom field, in which case the customField property is required.
        /// </summary>
        /// <value>Specify an attribute for sorting. Use 'customFields' to sort by a custom field, in which case the customField property is required.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum NameEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Datedue for "dateDue"
            /// </summary>
            [EnumMember(Value = "dateDue")]
            Datedue,
            
            /// <summary>
            /// Enum Datecreated for "dateCreated"
            /// </summary>
            [EnumMember(Value = "dateCreated")]
            Datecreated,
            
            /// <summary>
            /// Enum Priority for "priority"
            /// </summary>
            [EnumMember(Value = "priority")]
            Priority,
            
            /// <summary>
            /// Enum Customfields for "customFields"
            /// </summary>
            [EnumMember(Value = "customFields")]
            Customfields
        }
        /// <summary>
        /// Specify an attribute for sorting. Use 'customFields' to sort by a custom field, in which case the customField property is required.
        /// </summary>
        /// <value>Specify an attribute for sorting. Use 'customFields' to sort by a custom field, in which case the customField property is required.</value>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public NameEnum? Name { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="WorkitemQueryJobSort" /> class.
        /// </summary>
        /// <param name="Name">Specify an attribute for sorting. Use &#39;customFields&#39; to sort by a custom field, in which case the customField property is required..</param>
        /// <param name="Ascending">Sort Ascending.</param>
        /// <param name="CustomField">The key of the custom field to sort by. Required when name is &#39;customFields&#39; and must not be set otherwise..</param>
        public WorkitemQueryJobSort(NameEnum? Name = null, bool? Ascending = null, string CustomField = null)
        {
            this.Name = Name;
            this.Ascending = Ascending;
            this.CustomField = CustomField;
            
        }
        




        /// <summary>
        /// Sort Ascending
        /// </summary>
        /// <value>Sort Ascending</value>
        [DataMember(Name="ascending", EmitDefaultValue=false)]
        public bool? Ascending { get; set; }



        /// <summary>
        /// The key of the custom field to sort by. Required when name is &#39;customFields&#39; and must not be set otherwise.
        /// </summary>
        /// <value>The key of the custom field to sort by. Required when name is &#39;customFields&#39; and must not be set otherwise.</value>
        [DataMember(Name="customField", EmitDefaultValue=false)]
        public string CustomField { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class WorkitemQueryJobSort {\n");

            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Ascending: ").Append(Ascending).Append("\n");
            sb.Append("  CustomField: ").Append(CustomField).Append("\n");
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
            return this.Equals(obj as WorkitemQueryJobSort);
        }

        /// <summary>
        /// Returns true if WorkitemQueryJobSort instances are equal
        /// </summary>
        /// <param name="other">Instance of WorkitemQueryJobSort to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WorkitemQueryJobSort other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
                ) &&
                (
                    this.Ascending == other.Ascending ||
                    this.Ascending != null &&
                    this.Ascending.Equals(other.Ascending)
                ) &&
                (
                    this.CustomField == other.CustomField ||
                    this.CustomField != null &&
                    this.CustomField.Equals(other.CustomField)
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
                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                if (this.Ascending != null)
                    hash = hash * 59 + this.Ascending.GetHashCode();

                if (this.CustomField != null)
                    hash = hash * 59 + this.CustomField.GetHashCode();

                return hash;
            }
        }
    }

}
