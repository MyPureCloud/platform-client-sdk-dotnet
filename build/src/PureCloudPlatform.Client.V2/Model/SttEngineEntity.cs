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
    /// SttEngineEntity
    /// </summary>
    [DataContract]
    public partial class SttEngineEntity :  IEquatable<SttEngineEntity>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SttEngineEntity" /> class.
        /// </summary>
        /// <param name="Name">Name.</param>
        /// <param name="GrammarBased">The STT engine is intended to be used for Grammars.</param>
        /// <param name="ReplacedBy">If this STT engine has been deprecated, the STT engine that should be used as a replacement.</param>
        public SttEngineEntity(string Name = null, bool? GrammarBased = null, AddressableEntityRef ReplacedBy = null)
        {
            this.Name = Name;
            this.GrammarBased = GrammarBased;
            this.ReplacedBy = ReplacedBy;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; private set; }



        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// The STT engine is intended to be used for Grammars
        /// </summary>
        /// <value>The STT engine is intended to be used for Grammars</value>
        [DataMember(Name="grammarBased", EmitDefaultValue=false)]
        public bool? GrammarBased { get; set; }



        /// <summary>
        /// If this STT engine has been deprecated, the STT engine that should be used as a replacement
        /// </summary>
        /// <value>If this STT engine has been deprecated, the STT engine that should be used as a replacement</value>
        [DataMember(Name="replacedBy", EmitDefaultValue=false)]
        public AddressableEntityRef ReplacedBy { get; set; }



        /// <summary>
        /// The URI for this object
        /// </summary>
        /// <value>The URI for this object</value>
        [DataMember(Name="selfUri", EmitDefaultValue=false)]
        public string SelfUri { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class SttEngineEntity {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  GrammarBased: ").Append(GrammarBased).Append("\n");
            sb.Append("  ReplacedBy: ").Append(ReplacedBy).Append("\n");
            sb.Append("  SelfUri: ").Append(SelfUri).Append("\n");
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
            return this.Equals(obj as SttEngineEntity);
        }

        /// <summary>
        /// Returns true if SttEngineEntity instances are equal
        /// </summary>
        /// <param name="other">Instance of SttEngineEntity to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(SttEngineEntity other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Id == other.Id ||
                    this.Id != null &&
                    this.Id.Equals(other.Id)
                ) &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
                ) &&
                (
                    this.GrammarBased == other.GrammarBased ||
                    this.GrammarBased != null &&
                    this.GrammarBased.Equals(other.GrammarBased)
                ) &&
                (
                    this.ReplacedBy == other.ReplacedBy ||
                    this.ReplacedBy != null &&
                    this.ReplacedBy.Equals(other.ReplacedBy)
                ) &&
                (
                    this.SelfUri == other.SelfUri ||
                    this.SelfUri != null &&
                    this.SelfUri.Equals(other.SelfUri)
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
                if (this.Id != null)
                    hash = hash * 59 + this.Id.GetHashCode();

                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                if (this.GrammarBased != null)
                    hash = hash * 59 + this.GrammarBased.GetHashCode();

                if (this.ReplacedBy != null)
                    hash = hash * 59 + this.ReplacedBy.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
