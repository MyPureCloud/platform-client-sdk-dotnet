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
    /// ReportingTurnRepetitionCheckEvent
    /// </summary>
    [DataContract]
    public partial class ReportingTurnRepetitionCheckEvent :  IEquatable<ReportingTurnRepetitionCheckEvent>
    {
        /// <summary>
        /// Whether the check compared the user's messages or the virtual agent's responses.
        /// </summary>
        /// <value>Whether the check compared the user's messages or the virtual agent's responses.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum TypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum User for "User"
            /// </summary>
            [EnumMember(Value = "User")]
            User,
            
            /// <summary>
            /// Enum Agent for "Agent"
            /// </summary>
            [EnumMember(Value = "Agent")]
            Agent,
            
            /// <summary>
            /// Enum Unknown for "Unknown"
            /// </summary>
            [EnumMember(Value = "Unknown")]
            Unknown
        }
        /// <summary>
        /// The configured similarity level of the check.
        /// </summary>
        /// <value>The configured similarity level of the check.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum SimilarityEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Veryloose for "VeryLoose"
            /// </summary>
            [EnumMember(Value = "VeryLoose")]
            Veryloose,
            
            /// <summary>
            /// Enum Loose for "Loose"
            /// </summary>
            [EnumMember(Value = "Loose")]
            Loose,
            
            /// <summary>
            /// Enum Moderate for "Moderate"
            /// </summary>
            [EnumMember(Value = "Moderate")]
            Moderate,
            
            /// <summary>
            /// Enum Strict for "Strict"
            /// </summary>
            [EnumMember(Value = "Strict")]
            Strict,
            
            /// <summary>
            /// Enum Verystrict for "VeryStrict"
            /// </summary>
            [EnumMember(Value = "VeryStrict")]
            Verystrict,
            
            /// <summary>
            /// Enum Unknown for "Unknown"
            /// </summary>
            [EnumMember(Value = "Unknown")]
            Unknown
        }
        /// <summary>
        /// The comparison method that scored the check.
        /// </summary>
        /// <value>The comparison method that scored the check.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum ComparisonMethodEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Text for "Text"
            /// </summary>
            [EnumMember(Value = "Text")]
            Text,
            
            /// <summary>
            /// Enum Semantic for "Semantic"
            /// </summary>
            [EnumMember(Value = "Semantic")]
            Semantic,
            
            /// <summary>
            /// Enum Unknown for "Unknown"
            /// </summary>
            [EnumMember(Value = "Unknown")]
            Unknown
        }
        /// <summary>
        /// Whether the check compared the user's messages or the virtual agent's responses.
        /// </summary>
        /// <value>Whether the check compared the user's messages or the virtual agent's responses.</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        public TypeEnum? Type { get; set; }
        /// <summary>
        /// The configured similarity level of the check.
        /// </summary>
        /// <value>The configured similarity level of the check.</value>
        [DataMember(Name="similarity", EmitDefaultValue=false)]
        public SimilarityEnum? Similarity { get; set; }
        /// <summary>
        /// The comparison method that scored the check.
        /// </summary>
        /// <value>The comparison method that scored the check.</value>
        [DataMember(Name="comparisonMethod", EmitDefaultValue=false)]
        public ComparisonMethodEnum? ComparisonMethod { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="ReportingTurnRepetitionCheckEvent" /> class.
        /// </summary>
        /// <param name="Type">Whether the check compared the user&#39;s messages or the virtual agent&#39;s responses..</param>
        /// <param name="Similarity">The configured similarity level of the check..</param>
        /// <param name="Instruction">The instruction added to the virtual agent&#39;s turn because the check fired..</param>
        /// <param name="ComparisonMethod">The comparison method that scored the check..</param>
        public ReportingTurnRepetitionCheckEvent(TypeEnum? Type = null, SimilarityEnum? Similarity = null, string Instruction = null, ComparisonMethodEnum? ComparisonMethod = null)
        {
            this.Type = Type;
            this.Similarity = Similarity;
            this.Instruction = Instruction;
            this.ComparisonMethod = ComparisonMethod;
            
        }
        






        /// <summary>
        /// The instruction added to the virtual agent&#39;s turn because the check fired.
        /// </summary>
        /// <value>The instruction added to the virtual agent&#39;s turn because the check fired.</value>
        [DataMember(Name="instruction", EmitDefaultValue=false)]
        public string Instruction { get; set; }




        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ReportingTurnRepetitionCheckEvent {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Similarity: ").Append(Similarity).Append("\n");
            sb.Append("  Instruction: ").Append(Instruction).Append("\n");
            sb.Append("  ComparisonMethod: ").Append(ComparisonMethod).Append("\n");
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
            return this.Equals(obj as ReportingTurnRepetitionCheckEvent);
        }

        /// <summary>
        /// Returns true if ReportingTurnRepetitionCheckEvent instances are equal
        /// </summary>
        /// <param name="other">Instance of ReportingTurnRepetitionCheckEvent to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ReportingTurnRepetitionCheckEvent other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Type == other.Type ||
                    this.Type != null &&
                    this.Type.Equals(other.Type)
                ) &&
                (
                    this.Similarity == other.Similarity ||
                    this.Similarity != null &&
                    this.Similarity.Equals(other.Similarity)
                ) &&
                (
                    this.Instruction == other.Instruction ||
                    this.Instruction != null &&
                    this.Instruction.Equals(other.Instruction)
                ) &&
                (
                    this.ComparisonMethod == other.ComparisonMethod ||
                    this.ComparisonMethod != null &&
                    this.ComparisonMethod.Equals(other.ComparisonMethod)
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
                if (this.Type != null)
                    hash = hash * 59 + this.Type.GetHashCode();

                if (this.Similarity != null)
                    hash = hash * 59 + this.Similarity.GetHashCode();

                if (this.Instruction != null)
                    hash = hash * 59 + this.Instruction.GetHashCode();

                if (this.ComparisonMethod != null)
                    hash = hash * 59 + this.ComparisonMethod.GetHashCode();

                return hash;
            }
        }
    }

}
