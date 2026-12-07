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
    /// TimeOffRequestBulkEvaluateResult
    /// </summary>
    [DataContract]
    public partial class TimeOffRequestBulkEvaluateResult :  IEquatable<TimeOffRequestBulkEvaluateResult>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="TimeOffRequestBulkEvaluateResult" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected TimeOffRequestBulkEvaluateResult() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="TimeOffRequestBulkEvaluateResult" /> class.
        /// </summary>
        /// <param name="Entities">Entities.</param>
        /// <param name="ManagementUnit">The management unit to which the time-off requests belong (required).</param>
        public TimeOffRequestBulkEvaluateResult(List<TimeOffRequestBulkEvaluateTemplateItem> Entities = null, ManagementUnitReference ManagementUnit = null)
        {
            this.Entities = Entities;
            this.ManagementUnit = ManagementUnit;
            
        }
        


        /// <summary>
        /// Gets or Sets Entities
        /// </summary>
        [DataMember(Name="entities", EmitDefaultValue=false)]
        public List<TimeOffRequestBulkEvaluateTemplateItem> Entities { get; set; }



        /// <summary>
        /// The management unit to which the time-off requests belong
        /// </summary>
        /// <value>The management unit to which the time-off requests belong</value>
        [DataMember(Name="managementUnit", EmitDefaultValue=false)]
        public ManagementUnitReference ManagementUnit { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class TimeOffRequestBulkEvaluateResult {\n");

            sb.Append("  Entities: ").Append(Entities).Append("\n");
            sb.Append("  ManagementUnit: ").Append(ManagementUnit).Append("\n");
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
            return this.Equals(obj as TimeOffRequestBulkEvaluateResult);
        }

        /// <summary>
        /// Returns true if TimeOffRequestBulkEvaluateResult instances are equal
        /// </summary>
        /// <param name="other">Instance of TimeOffRequestBulkEvaluateResult to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TimeOffRequestBulkEvaluateResult other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Entities == other.Entities ||
                    this.Entities != null &&
                    this.Entities.SequenceEqual(other.Entities)
                ) &&
                (
                    this.ManagementUnit == other.ManagementUnit ||
                    this.ManagementUnit != null &&
                    this.ManagementUnit.Equals(other.ManagementUnit)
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
                if (this.Entities != null)
                    hash = hash * 59 + this.Entities.GetHashCode();

                if (this.ManagementUnit != null)
                    hash = hash * 59 + this.ManagementUnit.GetHashCode();

                return hash;
            }
        }
    }

}
