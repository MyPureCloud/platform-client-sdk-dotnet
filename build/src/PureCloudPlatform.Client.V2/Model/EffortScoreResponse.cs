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
    /// Effort score data
    /// </summary>
    [DataContract]
    public partial class EffortScoreResponse :  IEquatable<EffortScoreResponse>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EffortScoreResponse" /> class.
        /// </summary>
        /// <param name="EffortScore">Average effort score for the filtered window.</param>
        /// <param name="Change">Comparison of the current effort score against the prior window.</param>
        /// <param name="ConversationCount">Conversation count after filters are applied.</param>
        /// <param name="CustomerCount">Distinct customer count after filters are applied.</param>
        /// <param name="CustomerBandRatio">Percentage (0-100) of customers in the filtered band relative to all customers for the time range.</param>
        /// <param name="Bands">Effort score band cutoffs for the org.</param>
        /// <param name="Trends">Per-day effort score trends for the filtered window.</param>
        /// <param name="Contributors">Effort driver contribution percentages that sum to 100.</param>
        /// <param name="DateWindowStart">Inclusive start date of the filtered window. Dates are represented as an ISO-8601 string. For example: yyyy-MM-dd.</param>
        /// <param name="DateWindowEnd">Inclusive end date of the filtered window. Dates are represented as an ISO-8601 string. For example: yyyy-MM-dd.</param>
        /// <param name="TopFlowsByConversation">Top flows for the filtered window ranked by distinct conversations.</param>
        /// <param name="TopFlowsByCustomer">Top flows for the filtered window ranked by distinct customers.</param>
        public EffortScoreResponse(int? EffortScore = null, EffortScoreChange Change = null, int? ConversationCount = null, int? CustomerCount = null, double? CustomerBandRatio = null, EffortScoreBands Bands = null, EffortScoreTrends Trends = null, EffortScoreContributors Contributors = null, String DateWindowStart = null, String DateWindowEnd = null, EffortScoreTopFlows TopFlowsByConversation = null, EffortScoreTopFlows TopFlowsByCustomer = null)
        {
            this.EffortScore = EffortScore;
            this.Change = Change;
            this.ConversationCount = ConversationCount;
            this.CustomerCount = CustomerCount;
            this.CustomerBandRatio = CustomerBandRatio;
            this.Bands = Bands;
            this.Trends = Trends;
            this.Contributors = Contributors;
            this.DateWindowStart = DateWindowStart;
            this.DateWindowEnd = DateWindowEnd;
            this.TopFlowsByConversation = TopFlowsByConversation;
            this.TopFlowsByCustomer = TopFlowsByCustomer;
            
        }
        


        /// <summary>
        /// Average effort score for the filtered window
        /// </summary>
        /// <value>Average effort score for the filtered window</value>
        [DataMember(Name="effortScore", EmitDefaultValue=false)]
        public int? EffortScore { get; set; }



        /// <summary>
        /// Comparison of the current effort score against the prior window
        /// </summary>
        /// <value>Comparison of the current effort score against the prior window</value>
        [DataMember(Name="change", EmitDefaultValue=false)]
        public EffortScoreChange Change { get; set; }



        /// <summary>
        /// Conversation count after filters are applied
        /// </summary>
        /// <value>Conversation count after filters are applied</value>
        [DataMember(Name="conversationCount", EmitDefaultValue=false)]
        public int? ConversationCount { get; set; }



        /// <summary>
        /// Distinct customer count after filters are applied
        /// </summary>
        /// <value>Distinct customer count after filters are applied</value>
        [DataMember(Name="customerCount", EmitDefaultValue=false)]
        public int? CustomerCount { get; set; }



        /// <summary>
        /// Percentage (0-100) of customers in the filtered band relative to all customers for the time range
        /// </summary>
        /// <value>Percentage (0-100) of customers in the filtered band relative to all customers for the time range</value>
        [DataMember(Name="customerBandRatio", EmitDefaultValue=false)]
        public double? CustomerBandRatio { get; set; }



        /// <summary>
        /// Effort score band cutoffs for the org
        /// </summary>
        /// <value>Effort score band cutoffs for the org</value>
        [DataMember(Name="bands", EmitDefaultValue=false)]
        public EffortScoreBands Bands { get; set; }



        /// <summary>
        /// Per-day effort score trends for the filtered window
        /// </summary>
        /// <value>Per-day effort score trends for the filtered window</value>
        [DataMember(Name="trends", EmitDefaultValue=false)]
        public EffortScoreTrends Trends { get; set; }



        /// <summary>
        /// Effort driver contribution percentages that sum to 100
        /// </summary>
        /// <value>Effort driver contribution percentages that sum to 100</value>
        [DataMember(Name="contributors", EmitDefaultValue=false)]
        public EffortScoreContributors Contributors { get; set; }



        /// <summary>
        /// Inclusive start date of the filtered window. Dates are represented as an ISO-8601 string. For example: yyyy-MM-dd
        /// </summary>
        /// <value>Inclusive start date of the filtered window. Dates are represented as an ISO-8601 string. For example: yyyy-MM-dd</value>
        [DataMember(Name="dateWindowStart", EmitDefaultValue=false)]
        public String DateWindowStart { get; set; }



        /// <summary>
        /// Inclusive end date of the filtered window. Dates are represented as an ISO-8601 string. For example: yyyy-MM-dd
        /// </summary>
        /// <value>Inclusive end date of the filtered window. Dates are represented as an ISO-8601 string. For example: yyyy-MM-dd</value>
        [DataMember(Name="dateWindowEnd", EmitDefaultValue=false)]
        public String DateWindowEnd { get; set; }



        /// <summary>
        /// Top flows for the filtered window ranked by distinct conversations
        /// </summary>
        /// <value>Top flows for the filtered window ranked by distinct conversations</value>
        [DataMember(Name="topFlowsByConversation", EmitDefaultValue=false)]
        public EffortScoreTopFlows TopFlowsByConversation { get; set; }



        /// <summary>
        /// Top flows for the filtered window ranked by distinct customers
        /// </summary>
        /// <value>Top flows for the filtered window ranked by distinct customers</value>
        [DataMember(Name="topFlowsByCustomer", EmitDefaultValue=false)]
        public EffortScoreTopFlows TopFlowsByCustomer { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EffortScoreResponse {\n");

            sb.Append("  EffortScore: ").Append(EffortScore).Append("\n");
            sb.Append("  Change: ").Append(Change).Append("\n");
            sb.Append("  ConversationCount: ").Append(ConversationCount).Append("\n");
            sb.Append("  CustomerCount: ").Append(CustomerCount).Append("\n");
            sb.Append("  CustomerBandRatio: ").Append(CustomerBandRatio).Append("\n");
            sb.Append("  Bands: ").Append(Bands).Append("\n");
            sb.Append("  Trends: ").Append(Trends).Append("\n");
            sb.Append("  Contributors: ").Append(Contributors).Append("\n");
            sb.Append("  DateWindowStart: ").Append(DateWindowStart).Append("\n");
            sb.Append("  DateWindowEnd: ").Append(DateWindowEnd).Append("\n");
            sb.Append("  TopFlowsByConversation: ").Append(TopFlowsByConversation).Append("\n");
            sb.Append("  TopFlowsByCustomer: ").Append(TopFlowsByCustomer).Append("\n");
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
            return this.Equals(obj as EffortScoreResponse);
        }

        /// <summary>
        /// Returns true if EffortScoreResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of EffortScoreResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EffortScoreResponse other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.EffortScore == other.EffortScore ||
                    this.EffortScore != null &&
                    this.EffortScore.Equals(other.EffortScore)
                ) &&
                (
                    this.Change == other.Change ||
                    this.Change != null &&
                    this.Change.Equals(other.Change)
                ) &&
                (
                    this.ConversationCount == other.ConversationCount ||
                    this.ConversationCount != null &&
                    this.ConversationCount.Equals(other.ConversationCount)
                ) &&
                (
                    this.CustomerCount == other.CustomerCount ||
                    this.CustomerCount != null &&
                    this.CustomerCount.Equals(other.CustomerCount)
                ) &&
                (
                    this.CustomerBandRatio == other.CustomerBandRatio ||
                    this.CustomerBandRatio != null &&
                    this.CustomerBandRatio.Equals(other.CustomerBandRatio)
                ) &&
                (
                    this.Bands == other.Bands ||
                    this.Bands != null &&
                    this.Bands.Equals(other.Bands)
                ) &&
                (
                    this.Trends == other.Trends ||
                    this.Trends != null &&
                    this.Trends.Equals(other.Trends)
                ) &&
                (
                    this.Contributors == other.Contributors ||
                    this.Contributors != null &&
                    this.Contributors.Equals(other.Contributors)
                ) &&
                (
                    this.DateWindowStart == other.DateWindowStart ||
                    this.DateWindowStart != null &&
                    this.DateWindowStart.Equals(other.DateWindowStart)
                ) &&
                (
                    this.DateWindowEnd == other.DateWindowEnd ||
                    this.DateWindowEnd != null &&
                    this.DateWindowEnd.Equals(other.DateWindowEnd)
                ) &&
                (
                    this.TopFlowsByConversation == other.TopFlowsByConversation ||
                    this.TopFlowsByConversation != null &&
                    this.TopFlowsByConversation.Equals(other.TopFlowsByConversation)
                ) &&
                (
                    this.TopFlowsByCustomer == other.TopFlowsByCustomer ||
                    this.TopFlowsByCustomer != null &&
                    this.TopFlowsByCustomer.Equals(other.TopFlowsByCustomer)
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
                if (this.EffortScore != null)
                    hash = hash * 59 + this.EffortScore.GetHashCode();

                if (this.Change != null)
                    hash = hash * 59 + this.Change.GetHashCode();

                if (this.ConversationCount != null)
                    hash = hash * 59 + this.ConversationCount.GetHashCode();

                if (this.CustomerCount != null)
                    hash = hash * 59 + this.CustomerCount.GetHashCode();

                if (this.CustomerBandRatio != null)
                    hash = hash * 59 + this.CustomerBandRatio.GetHashCode();

                if (this.Bands != null)
                    hash = hash * 59 + this.Bands.GetHashCode();

                if (this.Trends != null)
                    hash = hash * 59 + this.Trends.GetHashCode();

                if (this.Contributors != null)
                    hash = hash * 59 + this.Contributors.GetHashCode();

                if (this.DateWindowStart != null)
                    hash = hash * 59 + this.DateWindowStart.GetHashCode();

                if (this.DateWindowEnd != null)
                    hash = hash * 59 + this.DateWindowEnd.GetHashCode();

                if (this.TopFlowsByConversation != null)
                    hash = hash * 59 + this.TopFlowsByConversation.GetHashCode();

                if (this.TopFlowsByCustomer != null)
                    hash = hash * 59 + this.TopFlowsByCustomer.GetHashCode();

                return hash;
            }
        }
    }

}
