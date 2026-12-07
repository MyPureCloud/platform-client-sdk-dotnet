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
    /// Form page object.
    /// </summary>
    [DataContract]
    public partial class ConversationFormPage :  IEquatable<ConversationFormPage>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationFormPage" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ConversationFormPage() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationFormPage" /> class.
        /// </summary>
        /// <param name="Title">Text to show in the title. (required).</param>
        /// <param name="Subtitle">Text to show in the subtitle. (required).</param>
        /// <param name="PageComponents">Page components in this form page..</param>
        public ConversationFormPage(string Title = null, string Subtitle = null, List<ConversationFormPageComponent> PageComponents = null)
        {
            this.Title = Title;
            this.Subtitle = Subtitle;
            this.PageComponents = PageComponents;
            
        }
        


        /// <summary>
        /// Text to show in the title.
        /// </summary>
        /// <value>Text to show in the title.</value>
        [DataMember(Name="title", EmitDefaultValue=false)]
        public string Title { get; set; }



        /// <summary>
        /// Text to show in the subtitle.
        /// </summary>
        /// <value>Text to show in the subtitle.</value>
        [DataMember(Name="subtitle", EmitDefaultValue=false)]
        public string Subtitle { get; set; }



        /// <summary>
        /// Page components in this form page.
        /// </summary>
        /// <value>Page components in this form page.</value>
        [DataMember(Name="pageComponents", EmitDefaultValue=false)]
        public List<ConversationFormPageComponent> PageComponents { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ConversationFormPage {\n");

            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Subtitle: ").Append(Subtitle).Append("\n");
            sb.Append("  PageComponents: ").Append(PageComponents).Append("\n");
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
            return this.Equals(obj as ConversationFormPage);
        }

        /// <summary>
        /// Returns true if ConversationFormPage instances are equal
        /// </summary>
        /// <param name="other">Instance of ConversationFormPage to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ConversationFormPage other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Title == other.Title ||
                    this.Title != null &&
                    this.Title.Equals(other.Title)
                ) &&
                (
                    this.Subtitle == other.Subtitle ||
                    this.Subtitle != null &&
                    this.Subtitle.Equals(other.Subtitle)
                ) &&
                (
                    this.PageComponents == other.PageComponents ||
                    this.PageComponents != null &&
                    this.PageComponents.SequenceEqual(other.PageComponents)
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
                if (this.Title != null)
                    hash = hash * 59 + this.Title.GetHashCode();

                if (this.Subtitle != null)
                    hash = hash * 59 + this.Subtitle.GetHashCode();

                if (this.PageComponents != null)
                    hash = hash * 59 + this.PageComponents.GetHashCode();

                return hash;
            }
        }
    }

}
