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
    /// SentimentItemDuration
    /// </summary>
    [DataContract]
    public partial class SentimentItemDuration :  IEquatable<SentimentItemDuration>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SentimentItemDuration" /> class.
        /// </summary>
        /// <param name="Milliseconds">The duration of the phrase in milliseconds.</param>
        /// <param name="WordCount">The words count of the phrase.</param>
        /// <param name="CharacterCount">The characters count of the phrase.</param>
        public SentimentItemDuration(int? Milliseconds = null, int? WordCount = null, int? CharacterCount = null)
        {
            this.Milliseconds = Milliseconds;
            this.WordCount = WordCount;
            this.CharacterCount = CharacterCount;
            
        }
        


        /// <summary>
        /// The duration of the phrase in milliseconds
        /// </summary>
        /// <value>The duration of the phrase in milliseconds</value>
        [DataMember(Name="milliseconds", EmitDefaultValue=false)]
        public int? Milliseconds { get; set; }



        /// <summary>
        /// The words count of the phrase
        /// </summary>
        /// <value>The words count of the phrase</value>
        [DataMember(Name="wordCount", EmitDefaultValue=false)]
        public int? WordCount { get; set; }



        /// <summary>
        /// The characters count of the phrase
        /// </summary>
        /// <value>The characters count of the phrase</value>
        [DataMember(Name="characterCount", EmitDefaultValue=false)]
        public int? CharacterCount { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class SentimentItemDuration {\n");

            sb.Append("  Milliseconds: ").Append(Milliseconds).Append("\n");
            sb.Append("  WordCount: ").Append(WordCount).Append("\n");
            sb.Append("  CharacterCount: ").Append(CharacterCount).Append("\n");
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
            return this.Equals(obj as SentimentItemDuration);
        }

        /// <summary>
        /// Returns true if SentimentItemDuration instances are equal
        /// </summary>
        /// <param name="other">Instance of SentimentItemDuration to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(SentimentItemDuration other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Milliseconds == other.Milliseconds ||
                    this.Milliseconds != null &&
                    this.Milliseconds.Equals(other.Milliseconds)
                ) &&
                (
                    this.WordCount == other.WordCount ||
                    this.WordCount != null &&
                    this.WordCount.Equals(other.WordCount)
                ) &&
                (
                    this.CharacterCount == other.CharacterCount ||
                    this.CharacterCount != null &&
                    this.CharacterCount.Equals(other.CharacterCount)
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
                if (this.Milliseconds != null)
                    hash = hash * 59 + this.Milliseconds.GetHashCode();

                if (this.WordCount != null)
                    hash = hash * 59 + this.WordCount.GetHashCode();

                if (this.CharacterCount != null)
                    hash = hash * 59 + this.CharacterCount.GetHashCode();

                return hash;
            }
        }
    }

}
