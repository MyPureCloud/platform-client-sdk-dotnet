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
    /// A filter on an element within a journey view
    /// </summary>
    [DataContract]
    public partial class JourneyViewElementFilterPredicate :  IEquatable<JourneyViewElementFilterPredicate>
    {
        /// <summary>
        /// Optional operator, default is Matches. Valid values: Matches, NotMatches
        /// </summary>
        /// <value>Optional operator, default is Matches. Valid values: Matches, NotMatches</value>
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
            /// Enum Matches for "Matches"
            /// </summary>
            [EnumMember(Value = "Matches")]
            Matches,
            
            /// <summary>
            /// Enum Notmatches for "NotMatches"
            /// </summary>
            [EnumMember(Value = "NotMatches")]
            Notmatches
        }
        /// <summary>
        /// Optional operator on how to match array attributes, default is MatchAny. Valid values: MatchAny, MatchAll, MatchOnly
        /// </summary>
        /// <value>Optional operator on how to match array attributes, default is MatchAny. Valid values: MatchAny, MatchAll, MatchOnly</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum ArrayOperatorEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Matchany for "MatchAny"
            /// </summary>
            [EnumMember(Value = "MatchAny")]
            Matchany,
            
            /// <summary>
            /// Enum Matchall for "MatchAll"
            /// </summary>
            [EnumMember(Value = "MatchAll")]
            Matchall,
            
            /// <summary>
            /// Enum Matchonly for "MatchOnly"
            /// </summary>
            [EnumMember(Value = "MatchOnly")]
            Matchonly
        }
        /// <summary>
        /// Optional operator, default is Matches. Valid values: Matches, NotMatches
        /// </summary>
        /// <value>Optional operator, default is Matches. Valid values: Matches, NotMatches</value>
        [DataMember(Name="operator", EmitDefaultValue=false)]
        public OperatorEnum? Operator { get; set; }
        /// <summary>
        /// Optional operator on how to match array attributes, default is MatchAny. Valid values: MatchAny, MatchAll, MatchOnly
        /// </summary>
        /// <value>Optional operator on how to match array attributes, default is MatchAny. Valid values: MatchAny, MatchAll, MatchOnly</value>
        [DataMember(Name="arrayOperator", EmitDefaultValue=false)]
        public ArrayOperatorEnum? ArrayOperator { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="JourneyViewElementFilterPredicate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected JourneyViewElementFilterPredicate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="JourneyViewElementFilterPredicate" /> class.
        /// </summary>
        /// <param name="Dimension">the element&#39;s attribute being filtered on (required).</param>
        /// <param name="Values">the values of the attribute to filter on (required).</param>
        /// <param name="Operator">Optional operator, default is Matches. Valid values: Matches, NotMatches.</param>
        /// <param name="ArrayOperator">Optional operator on how to match array attributes, default is MatchAny. Valid values: MatchAny, MatchAll, MatchOnly.</param>
        /// <param name="NoValue">set this to true if no specific value to be considered.</param>
        public JourneyViewElementFilterPredicate(string Dimension = null, List<string> Values = null, OperatorEnum? Operator = null, ArrayOperatorEnum? ArrayOperator = null, bool? NoValue = null)
        {
            this.Dimension = Dimension;
            this.Values = Values;
            this.Operator = Operator;
            this.ArrayOperator = ArrayOperator;
            this.NoValue = NoValue;
            
        }
        


        /// <summary>
        /// the element&#39;s attribute being filtered on
        /// </summary>
        /// <value>the element&#39;s attribute being filtered on</value>
        [DataMember(Name="dimension", EmitDefaultValue=false)]
        public string Dimension { get; set; }



        /// <summary>
        /// the values of the attribute to filter on
        /// </summary>
        /// <value>the values of the attribute to filter on</value>
        [DataMember(Name="values", EmitDefaultValue=false)]
        public List<string> Values { get; set; }







        /// <summary>
        /// set this to true if no specific value to be considered
        /// </summary>
        /// <value>set this to true if no specific value to be considered</value>
        [DataMember(Name="noValue", EmitDefaultValue=false)]
        public bool? NoValue { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class JourneyViewElementFilterPredicate {\n");

            sb.Append("  Dimension: ").Append(Dimension).Append("\n");
            sb.Append("  Values: ").Append(Values).Append("\n");
            sb.Append("  Operator: ").Append(Operator).Append("\n");
            sb.Append("  ArrayOperator: ").Append(ArrayOperator).Append("\n");
            sb.Append("  NoValue: ").Append(NoValue).Append("\n");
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
            return this.Equals(obj as JourneyViewElementFilterPredicate);
        }

        /// <summary>
        /// Returns true if JourneyViewElementFilterPredicate instances are equal
        /// </summary>
        /// <param name="other">Instance of JourneyViewElementFilterPredicate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(JourneyViewElementFilterPredicate other)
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
                    this.Values == other.Values ||
                    this.Values != null &&
                    this.Values.SequenceEqual(other.Values)
                ) &&
                (
                    this.Operator == other.Operator ||
                    this.Operator != null &&
                    this.Operator.Equals(other.Operator)
                ) &&
                (
                    this.ArrayOperator == other.ArrayOperator ||
                    this.ArrayOperator != null &&
                    this.ArrayOperator.Equals(other.ArrayOperator)
                ) &&
                (
                    this.NoValue == other.NoValue ||
                    this.NoValue != null &&
                    this.NoValue.Equals(other.NoValue)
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

                if (this.Values != null)
                    hash = hash * 59 + this.Values.GetHashCode();

                if (this.Operator != null)
                    hash = hash * 59 + this.Operator.GetHashCode();

                if (this.ArrayOperator != null)
                    hash = hash * 59 + this.ArrayOperator.GetHashCode();

                if (this.NoValue != null)
                    hash = hash * 59 + this.NoValue.GetHashCode();

                return hash;
            }
        }
    }

}
