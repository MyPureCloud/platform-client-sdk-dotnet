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
    /// NluDetectionResponse
    /// </summary>
    [DataContract]
    public partial class NluDetectionResponse :  IEquatable<NluDetectionResponse>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NluDetectionResponse" /> class.
        /// </summary>
        /// <param name="Input">Input.</param>
        /// <param name="Output">Output.</param>
        public NluDetectionResponse(NluDetectionInput Input = null, NluDetectionOutput Output = null)
        {
            this.Input = Input;
            this.Output = Output;
            
        }
        


        /// <summary>
        /// The NLU domain version which performed the detection.
        /// </summary>
        /// <value>The NLU domain version which performed the detection.</value>
        [DataMember(Name="version", EmitDefaultValue=false)]
        public NluDomainVersion Version { get; private set; }



        /// <summary>
        /// Gets or Sets Input
        /// </summary>
        [DataMember(Name="input", EmitDefaultValue=false)]
        public NluDetectionInput Input { get; set; }



        /// <summary>
        /// Gets or Sets Output
        /// </summary>
        [DataMember(Name="output", EmitDefaultValue=false)]
        public NluDetectionOutput Output { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NluDetectionResponse {\n");

            sb.Append("  Version: ").Append(Version).Append("\n");
            sb.Append("  Input: ").Append(Input).Append("\n");
            sb.Append("  Output: ").Append(Output).Append("\n");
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
            return this.Equals(obj as NluDetectionResponse);
        }

        /// <summary>
        /// Returns true if NluDetectionResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of NluDetectionResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NluDetectionResponse other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Version == other.Version ||
                    this.Version != null &&
                    this.Version.Equals(other.Version)
                ) &&
                (
                    this.Input == other.Input ||
                    this.Input != null &&
                    this.Input.Equals(other.Input)
                ) &&
                (
                    this.Output == other.Output ||
                    this.Output != null &&
                    this.Output.Equals(other.Output)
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
                if (this.Version != null)
                    hash = hash * 59 + this.Version.GetHashCode();

                if (this.Input != null)
                    hash = hash * 59 + this.Input.GetHashCode();

                if (this.Output != null)
                    hash = hash * 59 + this.Output.GetHashCode();

                return hash;
            }
        }
    }

}
