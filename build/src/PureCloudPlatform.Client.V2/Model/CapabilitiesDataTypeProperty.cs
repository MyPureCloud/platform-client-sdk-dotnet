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
    /// CapabilitiesDataTypeProperty
    /// </summary>
    [DataContract]
    public partial class CapabilitiesDataTypeProperty :  IEquatable<CapabilitiesDataTypeProperty>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesDataTypeProperty" /> class.
        /// </summary>
        /// <param name="Availability">Availability.</param>
        /// <param name="DataTypeId">DataTypeId.</param>
        /// <param name="Description">Description.</param>
        /// <param name="EnumGroup">EnumGroup.</param>
        /// <param name="Facets">Facets.</param>
        /// <param name="Id">Id.</param>
        /// <param name="IsCollection">IsCollection.</param>
        /// <param name="IsComputed">IsComputed.</param>
        /// <param name="Name">Name.</param>
        public CapabilitiesDataTypeProperty(CapabilitiesAvailability Availability = null, string DataTypeId = null, string Description = null, string EnumGroup = null, CapabilitiesDataTypeFacetsModel Facets = null, string Id = null, bool? IsCollection = null, bool? IsComputed = null, string Name = null)
        {
            this.Availability = Availability;
            this.DataTypeId = DataTypeId;
            this.Description = Description;
            this.EnumGroup = EnumGroup;
            this.Facets = Facets;
            this.Id = Id;
            this.IsCollection = IsCollection;
            this.IsComputed = IsComputed;
            this.Name = Name;
            
        }
        


        /// <summary>
        /// Gets or Sets Availability
        /// </summary>
        [DataMember(Name="availability", EmitDefaultValue=false)]
        public CapabilitiesAvailability Availability { get; set; }



        /// <summary>
        /// Gets or Sets DataTypeId
        /// </summary>
        [DataMember(Name="dataTypeId", EmitDefaultValue=false)]
        public string DataTypeId { get; set; }



        /// <summary>
        /// Gets or Sets Description
        /// </summary>
        [DataMember(Name="description", EmitDefaultValue=false)]
        public string Description { get; set; }



        /// <summary>
        /// Gets or Sets EnumGroup
        /// </summary>
        [DataMember(Name="enumGroup", EmitDefaultValue=false)]
        public string EnumGroup { get; set; }



        /// <summary>
        /// Gets or Sets Facets
        /// </summary>
        [DataMember(Name="facets", EmitDefaultValue=false)]
        public CapabilitiesDataTypeFacetsModel Facets { get; set; }



        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// Gets or Sets IsCollection
        /// </summary>
        [DataMember(Name="isCollection", EmitDefaultValue=false)]
        public bool? IsCollection { get; set; }



        /// <summary>
        /// Gets or Sets IsComputed
        /// </summary>
        [DataMember(Name="isComputed", EmitDefaultValue=false)]
        public bool? IsComputed { get; set; }



        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesDataTypeProperty {\n");

            sb.Append("  Availability: ").Append(Availability).Append("\n");
            sb.Append("  DataTypeId: ").Append(DataTypeId).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  EnumGroup: ").Append(EnumGroup).Append("\n");
            sb.Append("  Facets: ").Append(Facets).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  IsCollection: ").Append(IsCollection).Append("\n");
            sb.Append("  IsComputed: ").Append(IsComputed).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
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
            return this.Equals(obj as CapabilitiesDataTypeProperty);
        }

        /// <summary>
        /// Returns true if CapabilitiesDataTypeProperty instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesDataTypeProperty to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesDataTypeProperty other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Availability == other.Availability ||
                    this.Availability != null &&
                    this.Availability.Equals(other.Availability)
                ) &&
                (
                    this.DataTypeId == other.DataTypeId ||
                    this.DataTypeId != null &&
                    this.DataTypeId.Equals(other.DataTypeId)
                ) &&
                (
                    this.Description == other.Description ||
                    this.Description != null &&
                    this.Description.Equals(other.Description)
                ) &&
                (
                    this.EnumGroup == other.EnumGroup ||
                    this.EnumGroup != null &&
                    this.EnumGroup.Equals(other.EnumGroup)
                ) &&
                (
                    this.Facets == other.Facets ||
                    this.Facets != null &&
                    this.Facets.Equals(other.Facets)
                ) &&
                (
                    this.Id == other.Id ||
                    this.Id != null &&
                    this.Id.Equals(other.Id)
                ) &&
                (
                    this.IsCollection == other.IsCollection ||
                    this.IsCollection != null &&
                    this.IsCollection.Equals(other.IsCollection)
                ) &&
                (
                    this.IsComputed == other.IsComputed ||
                    this.IsComputed != null &&
                    this.IsComputed.Equals(other.IsComputed)
                ) &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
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
                if (this.Availability != null)
                    hash = hash * 59 + this.Availability.GetHashCode();

                if (this.DataTypeId != null)
                    hash = hash * 59 + this.DataTypeId.GetHashCode();

                if (this.Description != null)
                    hash = hash * 59 + this.Description.GetHashCode();

                if (this.EnumGroup != null)
                    hash = hash * 59 + this.EnumGroup.GetHashCode();

                if (this.Facets != null)
                    hash = hash * 59 + this.Facets.GetHashCode();

                if (this.Id != null)
                    hash = hash * 59 + this.Id.GetHashCode();

                if (this.IsCollection != null)
                    hash = hash * 59 + this.IsCollection.GetHashCode();

                if (this.IsComputed != null)
                    hash = hash * 59 + this.IsComputed.GetHashCode();

                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                return hash;
            }
        }
    }

}
