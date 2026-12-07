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
    /// CreateDraftRequest
    /// </summary>
    [DataContract]
    public partial class CreateDraftRequest :  IEquatable<CreateDraftRequest>
    {
        /// <summary>
        /// The kind of draft to create (Reply, ReplyAll, Forward).
        /// </summary>
        /// <value>The kind of draft to create (Reply, ReplyAll, Forward).</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum DraftTypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Reply for "Reply"
            /// </summary>
            [EnumMember(Value = "Reply")]
            Reply,
            
            /// <summary>
            /// Enum Replyall for "ReplyAll"
            /// </summary>
            [EnumMember(Value = "ReplyAll")]
            Replyall,
            
            /// <summary>
            /// Enum Forward for "Forward"
            /// </summary>
            [EnumMember(Value = "Forward")]
            Forward
        }
        /// <summary>
        /// The kind of draft to create (Reply, ReplyAll, Forward).
        /// </summary>
        /// <value>The kind of draft to create (Reply, ReplyAll, Forward).</value>
        [DataMember(Name="draftType", EmitDefaultValue=false)]
        public DraftTypeEnum? DraftType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDraftRequest" /> class.
        /// </summary>
        /// <param name="DraftType">The kind of draft to create (Reply, ReplyAll, Forward)..</param>
        /// <param name="Translation">A set of definitions to translate email attributes and correctly display date and time, for a given language..</param>
        public CreateDraftRequest(DraftTypeEnum? DraftType = null, HistoryHeadersTranslation Translation = null)
        {
            this.DraftType = DraftType;
            this.Translation = Translation;
            
        }
        




        /// <summary>
        /// A set of definitions to translate email attributes and correctly display date and time, for a given language.
        /// </summary>
        /// <value>A set of definitions to translate email attributes and correctly display date and time, for a given language.</value>
        [DataMember(Name="translation", EmitDefaultValue=false)]
        public HistoryHeadersTranslation Translation { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CreateDraftRequest {\n");

            sb.Append("  DraftType: ").Append(DraftType).Append("\n");
            sb.Append("  Translation: ").Append(Translation).Append("\n");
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
            return this.Equals(obj as CreateDraftRequest);
        }

        /// <summary>
        /// Returns true if CreateDraftRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of CreateDraftRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CreateDraftRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.DraftType == other.DraftType ||
                    this.DraftType != null &&
                    this.DraftType.Equals(other.DraftType)
                ) &&
                (
                    this.Translation == other.Translation ||
                    this.Translation != null &&
                    this.Translation.Equals(other.Translation)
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
                if (this.DraftType != null)
                    hash = hash * 59 + this.DraftType.GetHashCode();

                if (this.Translation != null)
                    hash = hash * 59 + this.Translation.GetHashCode();

                return hash;
            }
        }
    }

}
