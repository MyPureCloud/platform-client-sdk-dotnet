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
    /// Capabilities
    /// </summary>
    [DataContract]
    public partial class Capabilities :  IEquatable<Capabilities>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Capabilities" /> class.
        /// </summary>
        /// <param name="Actions">Architect flow actions, mapped by action ID.</param>
        /// <param name="DataTypes">Architect flow data types, mapped by data type ID.</param>
        /// <param name="DependencyTypes">Architect dependency types, mapped by dependency type ID.</param>
        /// <param name="Expansions">Expansion metadata. e.g. flowType all to a list of all of the flow types.</param>
        /// <param name="Features">Architect features status, mapped by feature ID.</param>
        /// <param name="FeatureSupport">Architect features metadata.</param>
        /// <param name="FlowTypes">Architect flow types, mapped by flow type ID.</param>
        /// <param name="Functions">Architect functions, mapped by function ID.</param>
        /// <param name="Languages">Architect languages, mapped by language ID.</param>
        /// <param name="Organization">Information about the organization. e.g. list of available products.</param>
        /// <param name="ETag">ETag.</param>
        public Capabilities(Dictionary<string, CapabilitiesAction> Actions = null, Dictionary<string, CapabilitiesDataType> DataTypes = null, Dictionary<string, CapabilitiesDependencyType> DependencyTypes = null, Dictionary<string, Dictionary<string, List<string>>> Expansions = null, Dictionary<string, CapabilitiesAvailability> Features = null, CapabilitiesFeatureSupport FeatureSupport = null, Dictionary<string, CapabilitiesFlowType> FlowTypes = null, Dictionary<string, CapabilitiesFunction> Functions = null, Dictionary<string, CapabilitiesLanguage> Languages = null, CapabilitiesOrganization Organization = null, string ETag = null)
        {
            this.Actions = Actions;
            this.DataTypes = DataTypes;
            this.DependencyTypes = DependencyTypes;
            this.Expansions = Expansions;
            this.Features = Features;
            this.FeatureSupport = FeatureSupport;
            this.FlowTypes = FlowTypes;
            this.Functions = Functions;
            this.Languages = Languages;
            this.Organization = Organization;
            this.ETag = ETag;
            
        }
        


        /// <summary>
        /// Architect flow actions, mapped by action ID
        /// </summary>
        /// <value>Architect flow actions, mapped by action ID</value>
        [DataMember(Name="actions", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAction> Actions { get; set; }



        /// <summary>
        /// Architect flow data types, mapped by data type ID
        /// </summary>
        /// <value>Architect flow data types, mapped by data type ID</value>
        [DataMember(Name="dataTypes", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesDataType> DataTypes { get; set; }



        /// <summary>
        /// Architect dependency types, mapped by dependency type ID
        /// </summary>
        /// <value>Architect dependency types, mapped by dependency type ID</value>
        [DataMember(Name="dependencyTypes", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesDependencyType> DependencyTypes { get; set; }



        /// <summary>
        /// Expansion metadata. e.g. flowType all to a list of all of the flow types
        /// </summary>
        /// <value>Expansion metadata. e.g. flowType all to a list of all of the flow types</value>
        [DataMember(Name="expansions", EmitDefaultValue=false)]
        public Dictionary<string, Dictionary<string, List<string>>> Expansions { get; set; }



        /// <summary>
        /// Architect features status, mapped by feature ID
        /// </summary>
        /// <value>Architect features status, mapped by feature ID</value>
        [DataMember(Name="features", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> Features { get; set; }



        /// <summary>
        /// Architect features metadata
        /// </summary>
        /// <value>Architect features metadata</value>
        [DataMember(Name="featureSupport", EmitDefaultValue=false)]
        public CapabilitiesFeatureSupport FeatureSupport { get; set; }



        /// <summary>
        /// Architect flow types, mapped by flow type ID
        /// </summary>
        /// <value>Architect flow types, mapped by flow type ID</value>
        [DataMember(Name="flowTypes", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesFlowType> FlowTypes { get; set; }



        /// <summary>
        /// Architect functions, mapped by function ID
        /// </summary>
        /// <value>Architect functions, mapped by function ID</value>
        [DataMember(Name="functions", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesFunction> Functions { get; set; }



        /// <summary>
        /// Architect languages, mapped by language ID
        /// </summary>
        /// <value>Architect languages, mapped by language ID</value>
        [DataMember(Name="languages", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesLanguage> Languages { get; set; }



        /// <summary>
        /// Information about the organization. e.g. list of available products
        /// </summary>
        /// <value>Information about the organization. e.g. list of available products</value>
        [DataMember(Name="organization", EmitDefaultValue=false)]
        public CapabilitiesOrganization Organization { get; set; }



        /// <summary>
        /// Gets or Sets ETag
        /// </summary>
        [DataMember(Name="eTag", EmitDefaultValue=false)]
        public string ETag { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class Capabilities {\n");

            sb.Append("  Actions: ").Append(Actions).Append("\n");
            sb.Append("  DataTypes: ").Append(DataTypes).Append("\n");
            sb.Append("  DependencyTypes: ").Append(DependencyTypes).Append("\n");
            sb.Append("  Expansions: ").Append(Expansions).Append("\n");
            sb.Append("  Features: ").Append(Features).Append("\n");
            sb.Append("  FeatureSupport: ").Append(FeatureSupport).Append("\n");
            sb.Append("  FlowTypes: ").Append(FlowTypes).Append("\n");
            sb.Append("  Functions: ").Append(Functions).Append("\n");
            sb.Append("  Languages: ").Append(Languages).Append("\n");
            sb.Append("  Organization: ").Append(Organization).Append("\n");
            sb.Append("  ETag: ").Append(ETag).Append("\n");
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
            return this.Equals(obj as Capabilities);
        }

        /// <summary>
        /// Returns true if Capabilities instances are equal
        /// </summary>
        /// <param name="other">Instance of Capabilities to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(Capabilities other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Actions == other.Actions ||
                    this.Actions != null &&
                    this.Actions.SequenceEqual(other.Actions)
                ) &&
                (
                    this.DataTypes == other.DataTypes ||
                    this.DataTypes != null &&
                    this.DataTypes.SequenceEqual(other.DataTypes)
                ) &&
                (
                    this.DependencyTypes == other.DependencyTypes ||
                    this.DependencyTypes != null &&
                    this.DependencyTypes.SequenceEqual(other.DependencyTypes)
                ) &&
                (
                    this.Expansions == other.Expansions ||
                    this.Expansions != null &&
                    this.Expansions.SequenceEqual(other.Expansions)
                ) &&
                (
                    this.Features == other.Features ||
                    this.Features != null &&
                    this.Features.SequenceEqual(other.Features)
                ) &&
                (
                    this.FeatureSupport == other.FeatureSupport ||
                    this.FeatureSupport != null &&
                    this.FeatureSupport.Equals(other.FeatureSupport)
                ) &&
                (
                    this.FlowTypes == other.FlowTypes ||
                    this.FlowTypes != null &&
                    this.FlowTypes.SequenceEqual(other.FlowTypes)
                ) &&
                (
                    this.Functions == other.Functions ||
                    this.Functions != null &&
                    this.Functions.SequenceEqual(other.Functions)
                ) &&
                (
                    this.Languages == other.Languages ||
                    this.Languages != null &&
                    this.Languages.SequenceEqual(other.Languages)
                ) &&
                (
                    this.Organization == other.Organization ||
                    this.Organization != null &&
                    this.Organization.Equals(other.Organization)
                ) &&
                (
                    this.ETag == other.ETag ||
                    this.ETag != null &&
                    this.ETag.Equals(other.ETag)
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
                if (this.Actions != null)
                    hash = hash * 59 + this.Actions.GetHashCode();

                if (this.DataTypes != null)
                    hash = hash * 59 + this.DataTypes.GetHashCode();

                if (this.DependencyTypes != null)
                    hash = hash * 59 + this.DependencyTypes.GetHashCode();

                if (this.Expansions != null)
                    hash = hash * 59 + this.Expansions.GetHashCode();

                if (this.Features != null)
                    hash = hash * 59 + this.Features.GetHashCode();

                if (this.FeatureSupport != null)
                    hash = hash * 59 + this.FeatureSupport.GetHashCode();

                if (this.FlowTypes != null)
                    hash = hash * 59 + this.FlowTypes.GetHashCode();

                if (this.Functions != null)
                    hash = hash * 59 + this.Functions.GetHashCode();

                if (this.Languages != null)
                    hash = hash * 59 + this.Languages.GetHashCode();

                if (this.Organization != null)
                    hash = hash * 59 + this.Organization.GetHashCode();

                if (this.ETag != null)
                    hash = hash * 59 + this.ETag.GetHashCode();

                return hash;
            }
        }
    }

}
