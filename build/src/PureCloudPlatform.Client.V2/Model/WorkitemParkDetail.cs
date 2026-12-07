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
    /// WorkitemParkDetail
    /// </summary>
    [DataContract]
    public partial class WorkitemParkDetail :  IEquatable<WorkitemParkDetail>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WorkitemParkDetail" /> class.
        /// </summary>
        /// <param name="DateUnpark">The date and time the Workitem will be unparked. It is set only when the Workitem is Parked with Timer. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="DateParked">The date and time the Workitem was parked. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z.</param>
        /// <param name="ParkedBy">The user who parked the Workitem..</param>
        public WorkitemParkDetail(DateTime? DateUnpark = null, DateTime? DateParked = null, UserReference ParkedBy = null)
        {
            this.DateUnpark = DateUnpark;
            this.DateParked = DateParked;
            this.ParkedBy = ParkedBy;
            
        }
        


        /// <summary>
        /// The date and time the Workitem will be unparked. It is set only when the Workitem is Parked with Timer. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>The date and time the Workitem will be unparked. It is set only when the Workitem is Parked with Timer. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateUnpark", EmitDefaultValue=false)]
        public DateTime? DateUnpark { get; set; }



        /// <summary>
        /// The date and time the Workitem was parked. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>The date and time the Workitem was parked. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateParked", EmitDefaultValue=false)]
        public DateTime? DateParked { get; set; }



        /// <summary>
        /// The user who parked the Workitem.
        /// </summary>
        /// <value>The user who parked the Workitem.</value>
        [DataMember(Name="parkedBy", EmitDefaultValue=false)]
        public UserReference ParkedBy { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class WorkitemParkDetail {\n");

            sb.Append("  DateUnpark: ").Append(DateUnpark).Append("\n");
            sb.Append("  DateParked: ").Append(DateParked).Append("\n");
            sb.Append("  ParkedBy: ").Append(ParkedBy).Append("\n");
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
            return this.Equals(obj as WorkitemParkDetail);
        }

        /// <summary>
        /// Returns true if WorkitemParkDetail instances are equal
        /// </summary>
        /// <param name="other">Instance of WorkitemParkDetail to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WorkitemParkDetail other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.DateUnpark == other.DateUnpark ||
                    this.DateUnpark != null &&
                    this.DateUnpark.Equals(other.DateUnpark)
                ) &&
                (
                    this.DateParked == other.DateParked ||
                    this.DateParked != null &&
                    this.DateParked.Equals(other.DateParked)
                ) &&
                (
                    this.ParkedBy == other.ParkedBy ||
                    this.ParkedBy != null &&
                    this.ParkedBy.Equals(other.ParkedBy)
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
                if (this.DateUnpark != null)
                    hash = hash * 59 + this.DateUnpark.GetHashCode();

                if (this.DateParked != null)
                    hash = hash * 59 + this.DateParked.GetHashCode();

                if (this.ParkedBy != null)
                    hash = hash * 59 + this.ParkedBy.GetHashCode();

                return hash;
            }
        }
    }

}
