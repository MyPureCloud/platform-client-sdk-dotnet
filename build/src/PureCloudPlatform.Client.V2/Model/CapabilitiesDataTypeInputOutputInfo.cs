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
    /// CapabilitiesDataTypeInputOutputInfo
    /// </summary>
    [DataContract]
    public partial class CapabilitiesDataTypeInputOutputInfo :  IEquatable<CapabilitiesDataTypeInputOutputInfo>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesDataTypeInputOutputInfo" /> class.
        /// </summary>
        /// <param name="InputAny">InputAny.</param>
        /// <param name="InputColl">InputColl.</param>
        /// <param name="InputOne">InputOne.</param>
        /// <param name="InputOutputAny">InputOutputAny.</param>
        /// <param name="InputOutputColl">InputOutputColl.</param>
        /// <param name="InputOutputOne">InputOutputOne.</param>
        /// <param name="OutputAny">OutputAny.</param>
        /// <param name="OutputColl">OutputColl.</param>
        /// <param name="OutputOne">OutputOne.</param>
        public CapabilitiesDataTypeInputOutputInfo(Dictionary<string, CapabilitiesAvailability> InputAny = null, Dictionary<string, CapabilitiesAvailability> InputColl = null, Dictionary<string, CapabilitiesAvailability> InputOne = null, Dictionary<string, CapabilitiesAvailability> InputOutputAny = null, Dictionary<string, CapabilitiesAvailability> InputOutputColl = null, Dictionary<string, CapabilitiesAvailability> InputOutputOne = null, Dictionary<string, CapabilitiesAvailability> OutputAny = null, Dictionary<string, CapabilitiesAvailability> OutputColl = null, Dictionary<string, CapabilitiesAvailability> OutputOne = null)
        {
            this.InputAny = InputAny;
            this.InputColl = InputColl;
            this.InputOne = InputOne;
            this.InputOutputAny = InputOutputAny;
            this.InputOutputColl = InputOutputColl;
            this.InputOutputOne = InputOutputOne;
            this.OutputAny = OutputAny;
            this.OutputColl = OutputColl;
            this.OutputOne = OutputOne;
            
        }
        


        /// <summary>
        /// Gets or Sets InputAny
        /// </summary>
        [DataMember(Name="inputAny", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> InputAny { get; set; }



        /// <summary>
        /// Gets or Sets InputColl
        /// </summary>
        [DataMember(Name="inputColl", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> InputColl { get; set; }



        /// <summary>
        /// Gets or Sets InputOne
        /// </summary>
        [DataMember(Name="inputOne", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> InputOne { get; set; }



        /// <summary>
        /// Gets or Sets InputOutputAny
        /// </summary>
        [DataMember(Name="inputOutputAny", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> InputOutputAny { get; set; }



        /// <summary>
        /// Gets or Sets InputOutputColl
        /// </summary>
        [DataMember(Name="inputOutputColl", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> InputOutputColl { get; set; }



        /// <summary>
        /// Gets or Sets InputOutputOne
        /// </summary>
        [DataMember(Name="inputOutputOne", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> InputOutputOne { get; set; }



        /// <summary>
        /// Gets or Sets OutputAny
        /// </summary>
        [DataMember(Name="outputAny", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> OutputAny { get; set; }



        /// <summary>
        /// Gets or Sets OutputColl
        /// </summary>
        [DataMember(Name="outputColl", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> OutputColl { get; set; }



        /// <summary>
        /// Gets or Sets OutputOne
        /// </summary>
        [DataMember(Name="outputOne", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> OutputOne { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesDataTypeInputOutputInfo {\n");

            sb.Append("  InputAny: ").Append(InputAny).Append("\n");
            sb.Append("  InputColl: ").Append(InputColl).Append("\n");
            sb.Append("  InputOne: ").Append(InputOne).Append("\n");
            sb.Append("  InputOutputAny: ").Append(InputOutputAny).Append("\n");
            sb.Append("  InputOutputColl: ").Append(InputOutputColl).Append("\n");
            sb.Append("  InputOutputOne: ").Append(InputOutputOne).Append("\n");
            sb.Append("  OutputAny: ").Append(OutputAny).Append("\n");
            sb.Append("  OutputColl: ").Append(OutputColl).Append("\n");
            sb.Append("  OutputOne: ").Append(OutputOne).Append("\n");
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
            return this.Equals(obj as CapabilitiesDataTypeInputOutputInfo);
        }

        /// <summary>
        /// Returns true if CapabilitiesDataTypeInputOutputInfo instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesDataTypeInputOutputInfo to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesDataTypeInputOutputInfo other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.InputAny == other.InputAny ||
                    this.InputAny != null &&
                    this.InputAny.SequenceEqual(other.InputAny)
                ) &&
                (
                    this.InputColl == other.InputColl ||
                    this.InputColl != null &&
                    this.InputColl.SequenceEqual(other.InputColl)
                ) &&
                (
                    this.InputOne == other.InputOne ||
                    this.InputOne != null &&
                    this.InputOne.SequenceEqual(other.InputOne)
                ) &&
                (
                    this.InputOutputAny == other.InputOutputAny ||
                    this.InputOutputAny != null &&
                    this.InputOutputAny.SequenceEqual(other.InputOutputAny)
                ) &&
                (
                    this.InputOutputColl == other.InputOutputColl ||
                    this.InputOutputColl != null &&
                    this.InputOutputColl.SequenceEqual(other.InputOutputColl)
                ) &&
                (
                    this.InputOutputOne == other.InputOutputOne ||
                    this.InputOutputOne != null &&
                    this.InputOutputOne.SequenceEqual(other.InputOutputOne)
                ) &&
                (
                    this.OutputAny == other.OutputAny ||
                    this.OutputAny != null &&
                    this.OutputAny.SequenceEqual(other.OutputAny)
                ) &&
                (
                    this.OutputColl == other.OutputColl ||
                    this.OutputColl != null &&
                    this.OutputColl.SequenceEqual(other.OutputColl)
                ) &&
                (
                    this.OutputOne == other.OutputOne ||
                    this.OutputOne != null &&
                    this.OutputOne.SequenceEqual(other.OutputOne)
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
                if (this.InputAny != null)
                    hash = hash * 59 + this.InputAny.GetHashCode();

                if (this.InputColl != null)
                    hash = hash * 59 + this.InputColl.GetHashCode();

                if (this.InputOne != null)
                    hash = hash * 59 + this.InputOne.GetHashCode();

                if (this.InputOutputAny != null)
                    hash = hash * 59 + this.InputOutputAny.GetHashCode();

                if (this.InputOutputColl != null)
                    hash = hash * 59 + this.InputOutputColl.GetHashCode();

                if (this.InputOutputOne != null)
                    hash = hash * 59 + this.InputOutputOne.GetHashCode();

                if (this.OutputAny != null)
                    hash = hash * 59 + this.OutputAny.GetHashCode();

                if (this.OutputColl != null)
                    hash = hash * 59 + this.OutputColl.GetHashCode();

                if (this.OutputOne != null)
                    hash = hash * 59 + this.OutputOne.GetHashCode();

                return hash;
            }
        }
    }

}
