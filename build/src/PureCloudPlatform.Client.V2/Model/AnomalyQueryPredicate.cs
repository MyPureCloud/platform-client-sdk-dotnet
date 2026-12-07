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
    /// AnomalyQueryPredicate
    /// </summary>
    [DataContract]
    public partial class AnomalyQueryPredicate :  IEquatable<AnomalyQueryPredicate>
    {
        /// <summary>
        /// The dimension on which to filter
        /// </summary>
        /// <value>The dimension on which to filter</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum DimensionEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Anomalyscorepercent for "AnomalyScorePercent"
            /// </summary>
            [EnumMember(Value = "AnomalyScorePercent")]
            Anomalyscorepercent,
            
            /// <summary>
            /// Enum Dateintervalstart for "DateIntervalStart"
            /// </summary>
            [EnumMember(Value = "DateIntervalStart")]
            Dateintervalstart,
            
            /// <summary>
            /// Enum Divisionid for "DivisionId"
            /// </summary>
            [EnumMember(Value = "DivisionId")]
            Divisionid,
            
            /// <summary>
            /// Enum Falsepositive for "FalsePositive"
            /// </summary>
            [EnumMember(Value = "FalsePositive")]
            Falsepositive,
            
            /// <summary>
            /// Enum Mediatype for "MediaType"
            /// </summary>
            [EnumMember(Value = "MediaType")]
            Mediatype,
            
            /// <summary>
            /// Enum Metric for "Metric"
            /// </summary>
            [EnumMember(Value = "Metric")]
            Metric,
            
            /// <summary>
            /// Enum Queueid for "QueueId"
            /// </summary>
            [EnumMember(Value = "QueueId")]
            Queueid
        }
        /// <summary>
        /// The operator to use for the predicate
        /// </summary>
        /// <value>The operator to use for the predicate</value>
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
            /// Enum Equals for "Equals"
            /// </summary>
            [EnumMember(Value = "Equals")]
            Equals,
            
            /// <summary>
            /// Enum Greaterthan for "GreaterThan"
            /// </summary>
            [EnumMember(Value = "GreaterThan")]
            Greaterthan,
            
            /// <summary>
            /// Enum Greaterthanorequals for "GreaterThanOrEquals"
            /// </summary>
            [EnumMember(Value = "GreaterThanOrEquals")]
            Greaterthanorequals,
            
            /// <summary>
            /// Enum Lessthan for "LessThan"
            /// </summary>
            [EnumMember(Value = "LessThan")]
            Lessthan,
            
            /// <summary>
            /// Enum Lessthanorequals for "LessThanOrEquals"
            /// </summary>
            [EnumMember(Value = "LessThanOrEquals")]
            Lessthanorequals
        }
        /// <summary>
        /// The dimension on which to filter
        /// </summary>
        /// <value>The dimension on which to filter</value>
        [DataMember(Name="dimension", EmitDefaultValue=false)]
        public DimensionEnum? Dimension { get; set; }
        /// <summary>
        /// The operator to use for the predicate
        /// </summary>
        /// <value>The operator to use for the predicate</value>
        [DataMember(Name="operator", EmitDefaultValue=false)]
        public OperatorEnum? Operator { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyQueryPredicate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyQueryPredicate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyQueryPredicate" /> class.
        /// </summary>
        /// <param name="Dimension">The dimension on which to filter (required).</param>
        /// <param name="Operator">The operator to use for the predicate (required).</param>
        /// <param name="Value">The value against which to compare (required).</param>
        public AnomalyQueryPredicate(DimensionEnum? Dimension = null, OperatorEnum? Operator = null, Object Value = null)
        {
            this.Dimension = Dimension;
            this.Operator = Operator;
            this.Value = Value;
            
        }
        






        /// <summary>
        /// The value against which to compare
        /// </summary>
        /// <value>The value against which to compare</value>
        [DataMember(Name="value", EmitDefaultValue=false)]
        public Object Value { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalyQueryPredicate {\n");

            sb.Append("  Dimension: ").Append(Dimension).Append("\n");
            sb.Append("  Operator: ").Append(Operator).Append("\n");
            sb.Append("  Value: ").Append(Value).Append("\n");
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
            return this.Equals(obj as AnomalyQueryPredicate);
        }

        /// <summary>
        /// Returns true if AnomalyQueryPredicate instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyQueryPredicate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyQueryPredicate other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Dimension == other.Dimension ||
                    this.Dimension != null &&
                    this.Dimension.Equals(other.Dimension)
                ) &&
                (
                    this.Operator == other.Operator ||
                    this.Operator != null &&
                    this.Operator.Equals(other.Operator)
                ) &&
                (
                    this.Value == other.Value ||
                    this.Value != null &&
                    this.Value.Equals(other.Value)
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
                if (this.Dimension != null)
                    hash = hash * 59 + this.Dimension.GetHashCode();

                if (this.Operator != null)
                    hash = hash * 59 + this.Operator.GetHashCode();

                if (this.Value != null)
                    hash = hash * 59 + this.Value.GetHashCode();

                return hash;
            }
        }
    }

}
