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
    /// AutomatedAnswer
    /// </summary>
    [DataContract]
    public partial class AutomatedAnswer :  IEquatable<AutomatedAnswer>
    {
        /// <summary>
        /// Answer type automatically selected by the system
        /// </summary>
        /// <value>Answer type automatically selected by the system</value>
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
            /// Enum Highestscoring for "HighestScoring"
            /// </summary>
            [EnumMember(Value = "HighestScoring")]
            Highestscoring,
            
            /// <summary>
            /// Enum Notapplicable for "NotApplicable"
            /// </summary>
            [EnumMember(Value = "NotApplicable")]
            Notapplicable,
            
            /// <summary>
            /// Enum Aiscoring for "AiScoring"
            /// </summary>
            [EnumMember(Value = "AiScoring")]
            Aiscoring,
            
            /// <summary>
            /// Enum Evaluationassistance for "EvaluationAssistance"
            /// </summary>
            [EnumMember(Value = "EvaluationAssistance")]
            Evaluationassistance,
            
            /// <summary>
            /// Enum Lowestscoring for "LowestScoring"
            /// </summary>
            [EnumMember(Value = "LowestScoring")]
            Lowestscoring,
            
            /// <summary>
            /// Enum Userdefined for "UserDefined"
            /// </summary>
            [EnumMember(Value = "UserDefined")]
            Userdefined
        }
        /// <summary>
        /// Answer type automatically selected by the system
        /// </summary>
        /// <value>Answer type automatically selected by the system</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        public TypeEnum? Type { get; private set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="AutomatedAnswer" /> class.
        /// </summary>
        public AutomatedAnswer()
        {
            
        }
        


        /// <summary>
        /// Answer ID automatically selected by the system
        /// </summary>
        /// <value>Answer ID automatically selected by the system</value>
        [DataMember(Name="answerId", EmitDefaultValue=false)]
        public string AnswerId { get; private set; }




        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AutomatedAnswer {\n");

            sb.Append("  AnswerId: ").Append(AnswerId).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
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
            return this.Equals(obj as AutomatedAnswer);
        }

        /// <summary>
        /// Returns true if AutomatedAnswer instances are equal
        /// </summary>
        /// <param name="other">Instance of AutomatedAnswer to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AutomatedAnswer other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.AnswerId == other.AnswerId ||
                    this.AnswerId != null &&
                    this.AnswerId.Equals(other.AnswerId)
                ) &&
                (
                    this.Type == other.Type ||
                    this.Type != null &&
                    this.Type.Equals(other.Type)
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
                if (this.AnswerId != null)
                    hash = hash * 59 + this.AnswerId.GetHashCode();

                if (this.Type != null)
                    hash = hash * 59 + this.Type.GetHashCode();

                return hash;
            }
        }
    }

}
