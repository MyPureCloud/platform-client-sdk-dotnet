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
    /// EvaluateTimeOffJobResponse
    /// </summary>
    [DataContract]
    public partial class EvaluateTimeOffJobResponse :  IEquatable<EvaluateTimeOffJobResponse>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluateTimeOffJobResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected EvaluateTimeOffJobResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluateTimeOffJobResponse" /> class.
        /// </summary>
        /// <param name="Job">The asynchronous job handling the evaluate request (required).</param>
        public EvaluateTimeOffJobResponse(EvaluateTimeOffJobReference Job = null)
        {
            this.Job = Job;
            
        }
        


        /// <summary>
        /// The asynchronous job handling the evaluate request
        /// </summary>
        /// <value>The asynchronous job handling the evaluate request</value>
        [DataMember(Name="job", EmitDefaultValue=false)]
        public EvaluateTimeOffJobReference Job { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EvaluateTimeOffJobResponse {\n");

            sb.Append("  Job: ").Append(Job).Append("\n");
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
            return this.Equals(obj as EvaluateTimeOffJobResponse);
        }

        /// <summary>
        /// Returns true if EvaluateTimeOffJobResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of EvaluateTimeOffJobResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EvaluateTimeOffJobResponse other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Job == other.Job ||
                    this.Job != null &&
                    this.Job.Equals(other.Job)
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
                if (this.Job != null)
                    hash = hash * 59 + this.Job.GetHashCode();

                return hash;
            }
        }
    }

}
