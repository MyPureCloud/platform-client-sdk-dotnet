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
    /// CapabilitiesFuncOpOverloadIdModel
    /// </summary>
    [DataContract]
    public partial class CapabilitiesFuncOpOverloadIdModel :  IEquatable<CapabilitiesFuncOpOverloadIdModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesFuncOpOverloadIdModel" /> class.
        /// </summary>
        /// <param name="FuncOp">FuncOp.</param>
        /// <param name="OverloadId">OverloadId.</param>
        public CapabilitiesFuncOpOverloadIdModel(string FuncOp = null, string OverloadId = null)
        {
            this.FuncOp = FuncOp;
            this.OverloadId = OverloadId;
            
        }
        


        /// <summary>
        /// Gets or Sets FuncOp
        /// </summary>
        [DataMember(Name="funcOp", EmitDefaultValue=false)]
        public string FuncOp { get; set; }



        /// <summary>
        /// Gets or Sets OverloadId
        /// </summary>
        [DataMember(Name="overloadId", EmitDefaultValue=false)]
        public string OverloadId { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesFuncOpOverloadIdModel {\n");

            sb.Append("  FuncOp: ").Append(FuncOp).Append("\n");
            sb.Append("  OverloadId: ").Append(OverloadId).Append("\n");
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
            return this.Equals(obj as CapabilitiesFuncOpOverloadIdModel);
        }

        /// <summary>
        /// Returns true if CapabilitiesFuncOpOverloadIdModel instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesFuncOpOverloadIdModel to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesFuncOpOverloadIdModel other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.FuncOp == other.FuncOp ||
                    this.FuncOp != null &&
                    this.FuncOp.Equals(other.FuncOp)
                ) &&
                (
                    this.OverloadId == other.OverloadId ||
                    this.OverloadId != null &&
                    this.OverloadId.Equals(other.OverloadId)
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
                if (this.FuncOp != null)
                    hash = hash * 59 + this.FuncOp.GetHashCode();

                if (this.OverloadId != null)
                    hash = hash * 59 + this.OverloadId.GetHashCode();

                return hash;
            }
        }
    }

}
