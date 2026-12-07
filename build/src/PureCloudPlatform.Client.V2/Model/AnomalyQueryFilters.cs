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
    /// AnomalyQueryFilters
    /// </summary>
    [DataContract]
    public partial class AnomalyQueryFilters :  IEquatable<AnomalyQueryFilters>
    {
        /// <summary>
        /// Boolean operation to apply to the provided predicates and clauses
        /// </summary>
        /// <value>Boolean operation to apply to the provided predicates and clauses</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum OperatorEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum And for "And"
            /// </summary>
            [EnumMember(Value = "And")]
            And,
            
            /// <summary>
            /// Enum Or for "Or"
            /// </summary>
            [EnumMember(Value = "Or")]
            Or
        }
        /// <summary>
        /// Boolean operation to apply to the provided predicates and clauses
        /// </summary>
        /// <value>Boolean operation to apply to the provided predicates and clauses</value>
        [DataMember(Name="operator", EmitDefaultValue=false)]
        public OperatorEnum? Operator { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyQueryFilters" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyQueryFilters() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyQueryFilters" /> class.
        /// </summary>
        /// <param name="Operator">Boolean operation to apply to the provided predicates and clauses (required).</param>
        /// <param name="Clauses">Boolean &#39;And/Or&#39; logic with up to two levels of nesting. At least one of clauses or predicates is required.</param>
        /// <param name="Predicates">Predicates to include data in the resulting query. At least one of clauses or predicates is required.</param>
        public AnomalyQueryFilters(OperatorEnum? Operator = null, List<AnomalyQueryClause> Clauses = null, List<AnomalyQueryPredicate> Predicates = null)
        {
            this.Operator = Operator;
            this.Clauses = Clauses;
            this.Predicates = Predicates;
            
        }
        




        /// <summary>
        /// Boolean &#39;And/Or&#39; logic with up to two levels of nesting. At least one of clauses or predicates is required
        /// </summary>
        /// <value>Boolean &#39;And/Or&#39; logic with up to two levels of nesting. At least one of clauses or predicates is required</value>
        [DataMember(Name="clauses", EmitDefaultValue=false)]
        public List<AnomalyQueryClause> Clauses { get; set; }



        /// <summary>
        /// Predicates to include data in the resulting query. At least one of clauses or predicates is required
        /// </summary>
        /// <value>Predicates to include data in the resulting query. At least one of clauses or predicates is required</value>
        [DataMember(Name="predicates", EmitDefaultValue=false)]
        public List<AnomalyQueryPredicate> Predicates { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalyQueryFilters {\n");

            sb.Append("  Operator: ").Append(Operator).Append("\n");
            sb.Append("  Clauses: ").Append(Clauses).Append("\n");
            sb.Append("  Predicates: ").Append(Predicates).Append("\n");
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
            return this.Equals(obj as AnomalyQueryFilters);
        }

        /// <summary>
        /// Returns true if AnomalyQueryFilters instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyQueryFilters to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyQueryFilters other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Operator == other.Operator ||
                    this.Operator != null &&
                    this.Operator.Equals(other.Operator)
                ) &&
                (
                    this.Clauses == other.Clauses ||
                    this.Clauses != null &&
                    this.Clauses.SequenceEqual(other.Clauses)
                ) &&
                (
                    this.Predicates == other.Predicates ||
                    this.Predicates != null &&
                    this.Predicates.SequenceEqual(other.Predicates)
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
                if (this.Operator != null)
                    hash = hash * 59 + this.Operator.GetHashCode();

                if (this.Clauses != null)
                    hash = hash * 59 + this.Clauses.GetHashCode();

                if (this.Predicates != null)
                    hash = hash * 59 + this.Predicates.GetHashCode();

                return hash;
            }
        }
    }

}
