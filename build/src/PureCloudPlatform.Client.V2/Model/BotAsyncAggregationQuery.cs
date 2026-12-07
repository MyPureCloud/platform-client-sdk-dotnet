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
    /// BotAsyncAggregationQuery
    /// </summary>
    [DataContract]
    public partial class BotAsyncAggregationQuery :  IEquatable<BotAsyncAggregationQuery>
    {
        /// <summary>
        /// Gets or Sets GroupBy
        /// </summary>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum GroupByEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Askactionid for "askActionId"
            /// </summary>
            [EnumMember(Value = "askActionId")]
            Askactionid,
            
            /// <summary>
            /// Enum Askactionresult for "askActionResult"
            /// </summary>
            [EnumMember(Value = "askActionResult")]
            Askactionresult,
            
            /// <summary>
            /// Enum Askactiontype for "askActionType"
            /// </summary>
            [EnumMember(Value = "askActionType")]
            Askactiontype,
            
            /// <summary>
            /// Enum Botfinalintent for "botFinalIntent"
            /// </summary>
            [EnumMember(Value = "botFinalIntent")]
            Botfinalintent,
            
            /// <summary>
            /// Enum Botflowsubtype for "botFlowSubType"
            /// </summary>
            [EnumMember(Value = "botFlowSubType")]
            Botflowsubtype,
            
            /// <summary>
            /// Enum Botflowtype for "botFlowType"
            /// </summary>
            [EnumMember(Value = "botFlowType")]
            Botflowtype,
            
            /// <summary>
            /// Enum Botid for "botId"
            /// </summary>
            [EnumMember(Value = "botId")]
            Botid,
            
            /// <summary>
            /// Enum Botintent for "botIntent"
            /// </summary>
            [EnumMember(Value = "botIntent")]
            Botintent,
            
            /// <summary>
            /// Enum Botname for "botName"
            /// </summary>
            [EnumMember(Value = "botName")]
            Botname,
            
            /// <summary>
            /// Enum Botproduct for "botProduct"
            /// </summary>
            [EnumMember(Value = "botProduct")]
            Botproduct,
            
            /// <summary>
            /// Enum Botprovider for "botProvider"
            /// </summary>
            [EnumMember(Value = "botProvider")]
            Botprovider,
            
            /// <summary>
            /// Enum Botrecognitionfailurereason for "botRecognitionFailureReason"
            /// </summary>
            [EnumMember(Value = "botRecognitionFailureReason")]
            Botrecognitionfailurereason,
            
            /// <summary>
            /// Enum Botresult for "botResult"
            /// </summary>
            [EnumMember(Value = "botResult")]
            Botresult,
            
            /// <summary>
            /// Enum Botsessionid for "botSessionId"
            /// </summary>
            [EnumMember(Value = "botSessionId")]
            Botsessionid,
            
            /// <summary>
            /// Enum Botslot for "botSlot"
            /// </summary>
            [EnumMember(Value = "botSlot")]
            Botslot,
            
            /// <summary>
            /// Enum Botslotmechanism for "botSlotMechanism"
            /// </summary>
            [EnumMember(Value = "botSlotMechanism")]
            Botslotmechanism,
            
            /// <summary>
            /// Enum Botversion for "botVersion"
            /// </summary>
            [EnumMember(Value = "botVersion")]
            Botversion,
            
            /// <summary>
            /// Enum Conversationid for "conversationId"
            /// </summary>
            [EnumMember(Value = "conversationId")]
            Conversationid,
            
            /// <summary>
            /// Enum Externalcontactid for "externalContactId"
            /// </summary>
            [EnumMember(Value = "externalContactId")]
            Externalcontactid,
            
            /// <summary>
            /// Enum Intermediateintentname for "intermediateIntentName"
            /// </summary>
            [EnumMember(Value = "intermediateIntentName")]
            Intermediateintentname,
            
            /// <summary>
            /// Enum Knowledgebaseid for "knowledgeBaseId"
            /// </summary>
            [EnumMember(Value = "knowledgeBaseId")]
            Knowledgebaseid,
            
            /// <summary>
            /// Enum Languagecode for "languageCode"
            /// </summary>
            [EnumMember(Value = "languageCode")]
            Languagecode,
            
            /// <summary>
            /// Enum Lastactionid for "lastActionId"
            /// </summary>
            [EnumMember(Value = "lastActionId")]
            Lastactionid,
            
            /// <summary>
            /// Enum Lastinputactionid for "lastInputActionId"
            /// </summary>
            [EnumMember(Value = "lastInputActionId")]
            Lastinputactionid,
            
            /// <summary>
            /// Enum Mediatype for "mediaType"
            /// </summary>
            [EnumMember(Value = "mediaType")]
            Mediatype,
            
            /// <summary>
            /// Enum Messagetype for "messageType"
            /// </summary>
            [EnumMember(Value = "messageType")]
            Messagetype,
            
            /// <summary>
            /// Enum Previewmode for "previewMode"
            /// </summary>
            [EnumMember(Value = "previewMode")]
            Previewmode,
            
            /// <summary>
            /// Enum Selfserved for "selfServed"
            /// </summary>
            [EnumMember(Value = "selfServed")]
            Selfserved
        }
        /// <summary>
        /// Gets or Sets Metrics
        /// </summary>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum MetricsEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Nbotsessionturns for "nBotSessionTurns"
            /// </summary>
            [EnumMember(Value = "nBotSessionTurns")]
            Nbotsessionturns,
            
            /// <summary>
            /// Enum Nbotsessions for "nBotSessions"
            /// </summary>
            [EnumMember(Value = "nBotSessions")]
            Nbotsessions,
            
            /// <summary>
            /// Enum Obotintent for "oBotIntent"
            /// </summary>
            [EnumMember(Value = "oBotIntent")]
            Obotintent,
            
            /// <summary>
            /// Enum Obotsessioncollection for "oBotSessionCollection"
            /// </summary>
            [EnumMember(Value = "oBotSessionCollection")]
            Obotsessioncollection,
            
            /// <summary>
            /// Enum Obotsessioncollectionselfserved for "oBotSessionCollectionSelfServed"
            /// </summary>
            [EnumMember(Value = "oBotSessionCollectionSelfServed")]
            Obotsessioncollectionselfserved,
            
            /// <summary>
            /// Enum Obotsessionquery for "oBotSessionQuery"
            /// </summary>
            [EnumMember(Value = "oBotSessionQuery")]
            Obotsessionquery,
            
            /// <summary>
            /// Enum Obotsessionqueryselfserved for "oBotSessionQuerySelfServed"
            /// </summary>
            [EnumMember(Value = "oBotSessionQuerySelfServed")]
            Obotsessionqueryselfserved,
            
            /// <summary>
            /// Enum Obotsessionturn for "oBotSessionTurn"
            /// </summary>
            [EnumMember(Value = "oBotSessionTurn")]
            Obotsessionturn,
            
            /// <summary>
            /// Enum Obotslot for "oBotSlot"
            /// </summary>
            [EnumMember(Value = "oBotSlot")]
            Obotslot,
            
            /// <summary>
            /// Enum Tbotdisconnect for "tBotDisconnect"
            /// </summary>
            [EnumMember(Value = "tBotDisconnect")]
            Tbotdisconnect,
            
            /// <summary>
            /// Enum Tbotexit for "tBotExit"
            /// </summary>
            [EnumMember(Value = "tBotExit")]
            Tbotexit,
            
            /// <summary>
            /// Enum Tbotrecognitionfailure for "tBotRecognitionFailure"
            /// </summary>
            [EnumMember(Value = "tBotRecognitionFailure")]
            Tbotrecognitionfailure,
            
            /// <summary>
            /// Enum Tbotsession for "tBotSession"
            /// </summary>
            [EnumMember(Value = "tBotSession")]
            Tbotsession
        }
        /// <summary>
        /// Dimension to use as the alternative timestamp for data in the aggregate.  Choosing \"eventTime\" uses the actual time of the data event.
        /// </summary>
        /// <value>Dimension to use as the alternative timestamp for data in the aggregate.  Choosing \"eventTime\" uses the actual time of the data event.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum AlternateTimeDimensionEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Eventtime for "eventTime"
            /// </summary>
            [EnumMember(Value = "eventTime")]
            Eventtime
        }
        /// <summary>
        /// Query type to use. Use groupBy for all matching results, and topN/bottomN for N results ordered by the sortMetric. Default is groupBy.
        /// </summary>
        /// <value>Query type to use. Use groupBy for all matching results, and topN/bottomN for N results ordered by the sortMetric. Default is groupBy.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum QueryTypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Bottomn for "bottomN"
            /// </summary>
            [EnumMember(Value = "bottomN")]
            Bottomn,
            
            /// <summary>
            /// Enum Groupby for "groupBy"
            /// </summary>
            [EnumMember(Value = "groupBy")]
            Groupby,
            
            /// <summary>
            /// Enum Topn for "topN"
            /// </summary>
            [EnumMember(Value = "topN")]
            Topn
        }
        /// <summary>
        /// Dimension to use as the alternative timestamp for data in the aggregate.  Choosing \"eventTime\" uses the actual time of the data event.
        /// </summary>
        /// <value>Dimension to use as the alternative timestamp for data in the aggregate.  Choosing \"eventTime\" uses the actual time of the data event.</value>
        [DataMember(Name="alternateTimeDimension", EmitDefaultValue=false)]
        public AlternateTimeDimensionEnum? AlternateTimeDimension { get; set; }
        /// <summary>
        /// Query type to use. Use groupBy for all matching results, and topN/bottomN for N results ordered by the sortMetric. Default is groupBy.
        /// </summary>
        /// <value>Query type to use. Use groupBy for all matching results, and topN/bottomN for N results ordered by the sortMetric. Default is groupBy.</value>
        [DataMember(Name="queryType", EmitDefaultValue=false)]
        public QueryTypeEnum? QueryType { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="BotAsyncAggregationQuery" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected BotAsyncAggregationQuery() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="BotAsyncAggregationQuery" /> class.
        /// </summary>
        /// <param name="Interval">Behaves like one clause in a SQL WHERE. Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss (required).</param>
        /// <param name="Granularity">Granularity aggregates metrics into subpartitions within the time interval specified. The default granularity is the same duration as the interval. Periods are represented as an ISO-8601 string. For example: P1D or P1DT12H.</param>
        /// <param name="TimeZone">Time zone context used to calculate response intervals (this allows resolving DST changes). The interval offset is used even when timeZone is specified. Default is UTC. Time zones are represented as a string of the zone name as found in the IANA time zone database. For example: UTC, Etc/UTC, or Europe/London.</param>
        /// <param name="GroupBy">Behaves like a SQL GROUPBY. Allows for multiple levels of grouping as a list of dimensions. Partitions resulting aggregate computations into distinct named subgroups rather than across the entire result set as if it were one group..</param>
        /// <param name="Filter">Behaves like a SQL WHERE clause. This is ANDed with the interval parameter. Expresses boolean logical predicates as well as dimensional filters.</param>
        /// <param name="Metrics">Behaves like a SQL SELECT clause. Only named metrics will be retrieved. (required).</param>
        /// <param name="FlattenMultivaluedDimensions">Flattens any multivalued dimensions used in response groups (e.g. [&#39;a&#39;,&#39;b&#39;,&#39;c&#39;]-&gt;&#39;a,b,c&#39;).</param>
        /// <param name="Views">Custom derived metric views.</param>
        /// <param name="AlternateTimeDimension">Dimension to use as the alternative timestamp for data in the aggregate.  Choosing \&quot;eventTime\&quot; uses the actual time of the data event..</param>
        /// <param name="QueryType">Query type to use. Use groupBy for all matching results, and topN/bottomN for N results ordered by the sortMetric. Default is groupBy..</param>
        /// <param name="SortMetric">Required when requesting multiple metrics. Only applicable for topN/bottomN query type..</param>
        /// <param name="Limit">How many results you want in an ordered list. Only applicable for topN/bottomN query type..</param>
        /// <param name="PageSize">The number of results per page.</param>
        public BotAsyncAggregationQuery(string Interval = null, string Granularity = null, string TimeZone = null, List<GroupByEnum> GroupBy = null, BotAggregateQueryFilter Filter = null, List<MetricsEnum> Metrics = null, bool? FlattenMultivaluedDimensions = null, List<BotAggregationView> Views = null, AlternateTimeDimensionEnum? AlternateTimeDimension = null, QueryTypeEnum? QueryType = null, BotAggregationSort SortMetric = null, int? Limit = null, int? PageSize = null)
        {
            this.Interval = Interval;
            this.Granularity = Granularity;
            this.TimeZone = TimeZone;
            this.GroupBy = GroupBy;
            this.Filter = Filter;
            this.Metrics = Metrics;
            this.FlattenMultivaluedDimensions = FlattenMultivaluedDimensions;
            this.Views = Views;
            this.AlternateTimeDimension = AlternateTimeDimension;
            this.QueryType = QueryType;
            this.SortMetric = SortMetric;
            this.Limit = Limit;
            this.PageSize = PageSize;
            
        }
        


        /// <summary>
        /// Behaves like one clause in a SQL WHERE. Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss
        /// </summary>
        /// <value>Behaves like one clause in a SQL WHERE. Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss</value>
        [DataMember(Name="interval", EmitDefaultValue=false)]
        public string Interval { get; set; }



        /// <summary>
        /// Granularity aggregates metrics into subpartitions within the time interval specified. The default granularity is the same duration as the interval. Periods are represented as an ISO-8601 string. For example: P1D or P1DT12H
        /// </summary>
        /// <value>Granularity aggregates metrics into subpartitions within the time interval specified. The default granularity is the same duration as the interval. Periods are represented as an ISO-8601 string. For example: P1D or P1DT12H</value>
        [DataMember(Name="granularity", EmitDefaultValue=false)]
        public string Granularity { get; set; }



        /// <summary>
        /// Time zone context used to calculate response intervals (this allows resolving DST changes). The interval offset is used even when timeZone is specified. Default is UTC. Time zones are represented as a string of the zone name as found in the IANA time zone database. For example: UTC, Etc/UTC, or Europe/London
        /// </summary>
        /// <value>Time zone context used to calculate response intervals (this allows resolving DST changes). The interval offset is used even when timeZone is specified. Default is UTC. Time zones are represented as a string of the zone name as found in the IANA time zone database. For example: UTC, Etc/UTC, or Europe/London</value>
        [DataMember(Name="timeZone", EmitDefaultValue=false)]
        public string TimeZone { get; set; }



        /// <summary>
        /// Behaves like a SQL GROUPBY. Allows for multiple levels of grouping as a list of dimensions. Partitions resulting aggregate computations into distinct named subgroups rather than across the entire result set as if it were one group.
        /// </summary>
        /// <value>Behaves like a SQL GROUPBY. Allows for multiple levels of grouping as a list of dimensions. Partitions resulting aggregate computations into distinct named subgroups rather than across the entire result set as if it were one group.</value>
        [DataMember(Name="groupBy", EmitDefaultValue=false)]
        public List<GroupByEnum> GroupBy { get; set; }



        /// <summary>
        /// Behaves like a SQL WHERE clause. This is ANDed with the interval parameter. Expresses boolean logical predicates as well as dimensional filters
        /// </summary>
        /// <value>Behaves like a SQL WHERE clause. This is ANDed with the interval parameter. Expresses boolean logical predicates as well as dimensional filters</value>
        [DataMember(Name="filter", EmitDefaultValue=false)]
        public BotAggregateQueryFilter Filter { get; set; }



        /// <summary>
        /// Behaves like a SQL SELECT clause. Only named metrics will be retrieved.
        /// </summary>
        /// <value>Behaves like a SQL SELECT clause. Only named metrics will be retrieved.</value>
        [DataMember(Name="metrics", EmitDefaultValue=false)]
        public List<MetricsEnum> Metrics { get; set; }



        /// <summary>
        /// Flattens any multivalued dimensions used in response groups (e.g. [&#39;a&#39;,&#39;b&#39;,&#39;c&#39;]-&gt;&#39;a,b,c&#39;)
        /// </summary>
        /// <value>Flattens any multivalued dimensions used in response groups (e.g. [&#39;a&#39;,&#39;b&#39;,&#39;c&#39;]-&gt;&#39;a,b,c&#39;)</value>
        [DataMember(Name="flattenMultivaluedDimensions", EmitDefaultValue=false)]
        public bool? FlattenMultivaluedDimensions { get; set; }



        /// <summary>
        /// Custom derived metric views
        /// </summary>
        /// <value>Custom derived metric views</value>
        [DataMember(Name="views", EmitDefaultValue=false)]
        public List<BotAggregationView> Views { get; set; }







        /// <summary>
        /// Required when requesting multiple metrics. Only applicable for topN/bottomN query type.
        /// </summary>
        /// <value>Required when requesting multiple metrics. Only applicable for topN/bottomN query type.</value>
        [DataMember(Name="sortMetric", EmitDefaultValue=false)]
        public BotAggregationSort SortMetric { get; set; }



        /// <summary>
        /// How many results you want in an ordered list. Only applicable for topN/bottomN query type.
        /// </summary>
        /// <value>How many results you want in an ordered list. Only applicable for topN/bottomN query type.</value>
        [DataMember(Name="limit", EmitDefaultValue=false)]
        public int? Limit { get; set; }



        /// <summary>
        /// The number of results per page
        /// </summary>
        /// <value>The number of results per page</value>
        [DataMember(Name="pageSize", EmitDefaultValue=false)]
        public int? PageSize { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BotAsyncAggregationQuery {\n");

            sb.Append("  Interval: ").Append(Interval).Append("\n");
            sb.Append("  Granularity: ").Append(Granularity).Append("\n");
            sb.Append("  TimeZone: ").Append(TimeZone).Append("\n");
            sb.Append("  GroupBy: ").Append(GroupBy).Append("\n");
            sb.Append("  Filter: ").Append(Filter).Append("\n");
            sb.Append("  Metrics: ").Append(Metrics).Append("\n");
            sb.Append("  FlattenMultivaluedDimensions: ").Append(FlattenMultivaluedDimensions).Append("\n");
            sb.Append("  Views: ").Append(Views).Append("\n");
            sb.Append("  AlternateTimeDimension: ").Append(AlternateTimeDimension).Append("\n");
            sb.Append("  QueryType: ").Append(QueryType).Append("\n");
            sb.Append("  SortMetric: ").Append(SortMetric).Append("\n");
            sb.Append("  Limit: ").Append(Limit).Append("\n");
            sb.Append("  PageSize: ").Append(PageSize).Append("\n");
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
            return this.Equals(obj as BotAsyncAggregationQuery);
        }

        /// <summary>
        /// Returns true if BotAsyncAggregationQuery instances are equal
        /// </summary>
        /// <param name="other">Instance of BotAsyncAggregationQuery to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(BotAsyncAggregationQuery other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Interval == other.Interval ||
                    this.Interval != null &&
                    this.Interval.Equals(other.Interval)
                ) &&
                (
                    this.Granularity == other.Granularity ||
                    this.Granularity != null &&
                    this.Granularity.Equals(other.Granularity)
                ) &&
                (
                    this.TimeZone == other.TimeZone ||
                    this.TimeZone != null &&
                    this.TimeZone.Equals(other.TimeZone)
                ) &&
                (
                    this.GroupBy == other.GroupBy ||
                    this.GroupBy != null &&
                    this.GroupBy.SequenceEqual(other.GroupBy)
                ) &&
                (
                    this.Filter == other.Filter ||
                    this.Filter != null &&
                    this.Filter.Equals(other.Filter)
                ) &&
                (
                    this.Metrics == other.Metrics ||
                    this.Metrics != null &&
                    this.Metrics.SequenceEqual(other.Metrics)
                ) &&
                (
                    this.FlattenMultivaluedDimensions == other.FlattenMultivaluedDimensions ||
                    this.FlattenMultivaluedDimensions != null &&
                    this.FlattenMultivaluedDimensions.Equals(other.FlattenMultivaluedDimensions)
                ) &&
                (
                    this.Views == other.Views ||
                    this.Views != null &&
                    this.Views.SequenceEqual(other.Views)
                ) &&
                (
                    this.AlternateTimeDimension == other.AlternateTimeDimension ||
                    this.AlternateTimeDimension != null &&
                    this.AlternateTimeDimension.Equals(other.AlternateTimeDimension)
                ) &&
                (
                    this.QueryType == other.QueryType ||
                    this.QueryType != null &&
                    this.QueryType.Equals(other.QueryType)
                ) &&
                (
                    this.SortMetric == other.SortMetric ||
                    this.SortMetric != null &&
                    this.SortMetric.Equals(other.SortMetric)
                ) &&
                (
                    this.Limit == other.Limit ||
                    this.Limit != null &&
                    this.Limit.Equals(other.Limit)
                ) &&
                (
                    this.PageSize == other.PageSize ||
                    this.PageSize != null &&
                    this.PageSize.Equals(other.PageSize)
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
                if (this.Interval != null)
                    hash = hash * 59 + this.Interval.GetHashCode();

                if (this.Granularity != null)
                    hash = hash * 59 + this.Granularity.GetHashCode();

                if (this.TimeZone != null)
                    hash = hash * 59 + this.TimeZone.GetHashCode();

                if (this.GroupBy != null)
                    hash = hash * 59 + this.GroupBy.GetHashCode();

                if (this.Filter != null)
                    hash = hash * 59 + this.Filter.GetHashCode();

                if (this.Metrics != null)
                    hash = hash * 59 + this.Metrics.GetHashCode();

                if (this.FlattenMultivaluedDimensions != null)
                    hash = hash * 59 + this.FlattenMultivaluedDimensions.GetHashCode();

                if (this.Views != null)
                    hash = hash * 59 + this.Views.GetHashCode();

                if (this.AlternateTimeDimension != null)
                    hash = hash * 59 + this.AlternateTimeDimension.GetHashCode();

                if (this.QueryType != null)
                    hash = hash * 59 + this.QueryType.GetHashCode();

                if (this.SortMetric != null)
                    hash = hash * 59 + this.SortMetric.GetHashCode();

                if (this.Limit != null)
                    hash = hash * 59 + this.Limit.GetHashCode();

                if (this.PageSize != null)
                    hash = hash * 59 + this.PageSize.GetHashCode();

                return hash;
            }
        }
    }

}
