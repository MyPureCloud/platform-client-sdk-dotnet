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
    /// CapabilitiesDataType
    /// </summary>
    [DataContract]
    public partial class CapabilitiesDataType :  IEquatable<CapabilitiesDataType>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesDataType" /> class.
        /// </summary>
        /// <param name="FlowTypes">FlowTypes.</param>
        /// <param name="AllowCollection">AllowCollection.</param>
        /// <param name="Characteristics">Characteristics.</param>
        /// <param name="Direction">Direction.</param>
        /// <param name="Facets">Facets.</param>
        /// <param name="Id">Id.</param>
        /// <param name="IsAbstract">IsAbstract.</param>
        /// <param name="IsAnAnyType">IsAnAnyType.</param>
        /// <param name="IsComplex">IsComplex.</param>
        /// <param name="IsEnum">IsEnum.</param>
        /// <param name="IsEnumContainer">IsEnumContainer.</param>
        /// <param name="Name">Name.</param>
        /// <param name="Properties">Properties.</param>
        /// <param name="UserCreatable">UserCreatable.</param>
        public CapabilitiesDataType(Dictionary<string, CapabilitiesAvailability> FlowTypes = null, bool? AllowCollection = null, CapabilitiesDataTypeCharacteristicsModel Characteristics = null, CapabilitiesDataTypeDirectionByObject Direction = null, CapabilitiesDataTypeFacetsModel Facets = null, string Id = null, bool? IsAbstract = null, CapabilitiesAvailability IsAnAnyType = null, bool? IsComplex = null, bool? IsEnum = null, bool? IsEnumContainer = null, string Name = null, List<CapabilitiesDataTypeProperty> Properties = null, CapabilitiesAvailability UserCreatable = null)
        {
            this.FlowTypes = FlowTypes;
            this.AllowCollection = AllowCollection;
            this.Characteristics = Characteristics;
            this.Direction = Direction;
            this.Facets = Facets;
            this.Id = Id;
            this.IsAbstract = IsAbstract;
            this.IsAnAnyType = IsAnAnyType;
            this.IsComplex = IsComplex;
            this.IsEnum = IsEnum;
            this.IsEnumContainer = IsEnumContainer;
            this.Name = Name;
            this.Properties = Properties;
            this.UserCreatable = UserCreatable;
            
        }
        


        /// <summary>
        /// Gets or Sets FlowTypes
        /// </summary>
        [DataMember(Name="flowTypes", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> FlowTypes { get; set; }



        /// <summary>
        /// Gets or Sets AllowCollection
        /// </summary>
        [DataMember(Name="allowCollection", EmitDefaultValue=false)]
        public bool? AllowCollection { get; set; }



        /// <summary>
        /// Gets or Sets Characteristics
        /// </summary>
        [DataMember(Name="characteristics", EmitDefaultValue=false)]
        public CapabilitiesDataTypeCharacteristicsModel Characteristics { get; set; }



        /// <summary>
        /// Gets or Sets Direction
        /// </summary>
        [DataMember(Name="direction", EmitDefaultValue=false)]
        public CapabilitiesDataTypeDirectionByObject Direction { get; set; }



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
        /// Gets or Sets IsAbstract
        /// </summary>
        [DataMember(Name="isAbstract", EmitDefaultValue=false)]
        public bool? IsAbstract { get; set; }



        /// <summary>
        /// Gets or Sets IsAnAnyType
        /// </summary>
        [DataMember(Name="isAnAnyType", EmitDefaultValue=false)]
        public CapabilitiesAvailability IsAnAnyType { get; set; }



        /// <summary>
        /// Gets or Sets IsComplex
        /// </summary>
        [DataMember(Name="isComplex", EmitDefaultValue=false)]
        public bool? IsComplex { get; set; }



        /// <summary>
        /// Gets or Sets IsEnum
        /// </summary>
        [DataMember(Name="isEnum", EmitDefaultValue=false)]
        public bool? IsEnum { get; set; }



        /// <summary>
        /// Gets or Sets IsEnumContainer
        /// </summary>
        [DataMember(Name="isEnumContainer", EmitDefaultValue=false)]
        public bool? IsEnumContainer { get; set; }



        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// Gets or Sets Properties
        /// </summary>
        [DataMember(Name="properties", EmitDefaultValue=false)]
        public List<CapabilitiesDataTypeProperty> Properties { get; set; }



        /// <summary>
        /// Gets or Sets UserCreatable
        /// </summary>
        [DataMember(Name="userCreatable", EmitDefaultValue=false)]
        public CapabilitiesAvailability UserCreatable { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesDataType {\n");

            sb.Append("  FlowTypes: ").Append(FlowTypes).Append("\n");
            sb.Append("  AllowCollection: ").Append(AllowCollection).Append("\n");
            sb.Append("  Characteristics: ").Append(Characteristics).Append("\n");
            sb.Append("  Direction: ").Append(Direction).Append("\n");
            sb.Append("  Facets: ").Append(Facets).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  IsAbstract: ").Append(IsAbstract).Append("\n");
            sb.Append("  IsAnAnyType: ").Append(IsAnAnyType).Append("\n");
            sb.Append("  IsComplex: ").Append(IsComplex).Append("\n");
            sb.Append("  IsEnum: ").Append(IsEnum).Append("\n");
            sb.Append("  IsEnumContainer: ").Append(IsEnumContainer).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Properties: ").Append(Properties).Append("\n");
            sb.Append("  UserCreatable: ").Append(UserCreatable).Append("\n");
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
            return this.Equals(obj as CapabilitiesDataType);
        }

        /// <summary>
        /// Returns true if CapabilitiesDataType instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesDataType to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesDataType other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.FlowTypes == other.FlowTypes ||
                    this.FlowTypes != null &&
                    this.FlowTypes.SequenceEqual(other.FlowTypes)
                ) &&
                (
                    this.AllowCollection == other.AllowCollection ||
                    this.AllowCollection != null &&
                    this.AllowCollection.Equals(other.AllowCollection)
                ) &&
                (
                    this.Characteristics == other.Characteristics ||
                    this.Characteristics != null &&
                    this.Characteristics.Equals(other.Characteristics)
                ) &&
                (
                    this.Direction == other.Direction ||
                    this.Direction != null &&
                    this.Direction.Equals(other.Direction)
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
                    this.IsAbstract == other.IsAbstract ||
                    this.IsAbstract != null &&
                    this.IsAbstract.Equals(other.IsAbstract)
                ) &&
                (
                    this.IsAnAnyType == other.IsAnAnyType ||
                    this.IsAnAnyType != null &&
                    this.IsAnAnyType.Equals(other.IsAnAnyType)
                ) &&
                (
                    this.IsComplex == other.IsComplex ||
                    this.IsComplex != null &&
                    this.IsComplex.Equals(other.IsComplex)
                ) &&
                (
                    this.IsEnum == other.IsEnum ||
                    this.IsEnum != null &&
                    this.IsEnum.Equals(other.IsEnum)
                ) &&
                (
                    this.IsEnumContainer == other.IsEnumContainer ||
                    this.IsEnumContainer != null &&
                    this.IsEnumContainer.Equals(other.IsEnumContainer)
                ) &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
                ) &&
                (
                    this.Properties == other.Properties ||
                    this.Properties != null &&
                    this.Properties.SequenceEqual(other.Properties)
                ) &&
                (
                    this.UserCreatable == other.UserCreatable ||
                    this.UserCreatable != null &&
                    this.UserCreatable.Equals(other.UserCreatable)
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
                if (this.FlowTypes != null)
                    hash = hash * 59 + this.FlowTypes.GetHashCode();

                if (this.AllowCollection != null)
                    hash = hash * 59 + this.AllowCollection.GetHashCode();

                if (this.Characteristics != null)
                    hash = hash * 59 + this.Characteristics.GetHashCode();

                if (this.Direction != null)
                    hash = hash * 59 + this.Direction.GetHashCode();

                if (this.Facets != null)
                    hash = hash * 59 + this.Facets.GetHashCode();

                if (this.Id != null)
                    hash = hash * 59 + this.Id.GetHashCode();

                if (this.IsAbstract != null)
                    hash = hash * 59 + this.IsAbstract.GetHashCode();

                if (this.IsAnAnyType != null)
                    hash = hash * 59 + this.IsAnAnyType.GetHashCode();

                if (this.IsComplex != null)
                    hash = hash * 59 + this.IsComplex.GetHashCode();

                if (this.IsEnum != null)
                    hash = hash * 59 + this.IsEnum.GetHashCode();

                if (this.IsEnumContainer != null)
                    hash = hash * 59 + this.IsEnumContainer.GetHashCode();

                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                if (this.Properties != null)
                    hash = hash * 59 + this.Properties.GetHashCode();

                if (this.UserCreatable != null)
                    hash = hash * 59 + this.UserCreatable.GetHashCode();

                return hash;
            }
        }
    }

}
