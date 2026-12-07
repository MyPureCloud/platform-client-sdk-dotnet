using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace PureCloudPlatform.Client.V2.Api
{

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IAnomalyDetectionApi : IApiAccessor
    {
        #region Synchronous Operations

        /// <summary>
        /// Get forecasted bounds and analysis for the specified queue
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queueId">The ID of the queue for which to retrieve anomaly analysis</param>
        /// <param name="metrics">The metrics by which to filter the analysis. When not specified, returns all metrics (optional)</param>
        /// <param name="mediaTypes">The media types by which to filter the analysis. When not specified, returns analysis for Email, Message, and Voice (optional)</param>
        /// <param name="startTime">The start of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours before the most recent UTC midnight (optional)</param>
        /// <param name="endTime">The end of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours after the most recent UTC midnight (optional)</param>
        /// <returns>AnomalyDetectionQueueAnalysisResponse</returns>
        
        AnomalyDetectionQueueAnalysisResponse GetSignalsAnomalydetectionQueueAnalysis (string queueId, List<string> metrics = null, List<string> mediaTypes = null, string startTime = null, string endTime = null);

        /// <summary>
        /// Get forecasted bounds and analysis for the specified queue
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queueId">The ID of the queue for which to retrieve anomaly analysis</param>
        /// <param name="metrics">The metrics by which to filter the analysis. When not specified, returns all metrics (optional)</param>
        /// <param name="mediaTypes">The media types by which to filter the analysis. When not specified, returns analysis for Email, Message, and Voice (optional)</param>
        /// <param name="startTime">The start of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours before the most recent UTC midnight (optional)</param>
        /// <param name="endTime">The end of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours after the most recent UTC midnight (optional)</param>
        /// <returns>ApiResponse of AnomalyDetectionQueueAnalysisResponse</returns>
        
        ApiResponse<AnomalyDetectionQueueAnalysisResponse> GetSignalsAnomalydetectionQueueAnalysisWithHttpInfo (string queueId, List<string> metrics = null, List<string> mediaTypes = null, string startTime = null, string endTime = null);

        /// <summary>
        /// Get status of the queue anomaly export job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">The ID of the anomaly export job</param>
        /// <returns>QueueAnomalyExportJob</returns>
        
        QueueAnomalyExportJob GetSignalsAnomalydetectionQueueAnomaliesExportsJob (string jobId);

        /// <summary>
        /// Get status of the queue anomaly export job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">The ID of the anomaly export job</param>
        /// <returns>ApiResponse of QueueAnomalyExportJob</returns>
        
        ApiResponse<QueueAnomalyExportJob> GetSignalsAnomalydetectionQueueAnomaliesExportsJobWithHttpInfo (string jobId);

        /// <summary>
        /// Get a queue anomaly by ID
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <returns>QueueAnomalyResponse</returns>
        
        QueueAnomalyResponse GetSignalsAnomalydetectionQueueAnomaly (string anomalyId);

        /// <summary>
        /// Get a queue anomaly by ID
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <returns>ApiResponse of QueueAnomalyResponse</returns>
        
        ApiResponse<QueueAnomalyResponse> GetSignalsAnomalydetectionQueueAnomalyWithHttpInfo (string anomalyId);

        /// <summary>
        /// Get queues available for anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageNumber">Page number (optional, default to 1)</param>
        /// <param name="pageSize">Page size. Max is 1000. (optional, default to 50)</param>
        /// <returns>AnomalyDetectionAvailableQueueListing</returns>
        
        AnomalyDetectionAvailableQueueListing GetSignalsAnomalydetectionQueuesAvailable (int? pageNumber = null, int? pageSize = null);

        /// <summary>
        /// Get queues available for anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageNumber">Page number (optional, default to 1)</param>
        /// <param name="pageSize">Page size. Max is 1000. (optional, default to 50)</param>
        /// <returns>ApiResponse of AnomalyDetectionAvailableQueueListing</returns>
        
        ApiResponse<AnomalyDetectionAvailableQueueListing> GetSignalsAnomalydetectionQueuesAvailableWithHttpInfo (int? pageNumber = null, int? pageSize = null);

        /// <summary>
        /// Get the list of queues currently enabled for anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>AnomalyDetectionMonitoredQueueListing</returns>
        
        AnomalyDetectionMonitoredQueueListing GetSignalsAnomalydetectionQueuesMonitored ();

        /// <summary>
        /// Get the list of queues currently enabled for anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of AnomalyDetectionMonitoredQueueListing</returns>
        
        ApiResponse<AnomalyDetectionMonitoredQueueListing> GetSignalsAnomalydetectionQueuesMonitoredWithHttpInfo ();

        /// <summary>
        /// Get organization specific anomaly settings
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>AnomalyDetectionSettingsResponse</returns>
        
        AnomalyDetectionSettingsResponse GetSignalsAnomalydetectionSettings ();

        /// <summary>
        /// Get organization specific anomaly settings
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of AnomalyDetectionSettingsResponse</returns>
        
        ApiResponse<AnomalyDetectionSettingsResponse> GetSignalsAnomalydetectionSettingsWithHttpInfo ();

        /// <summary>
        /// Update a queue anomaly by ID
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <param name="body">body</param>
        /// <returns>QueueAnomalyResponse</returns>
        
        QueueAnomalyResponse PatchSignalsAnomalydetectionQueueAnomaly (string anomalyId, QueueAnomalyUpdateRequest body);

        /// <summary>
        /// Update a queue anomaly by ID
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of QueueAnomalyResponse</returns>
        
        ApiResponse<QueueAnomalyResponse> PatchSignalsAnomalydetectionQueueAnomalyWithHttpInfo (string anomalyId, QueueAnomalyUpdateRequest body);

        /// <summary>
        /// Add or remove queues from anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>AnomalyDetectionMonitoredQueueListing</returns>
        
        AnomalyDetectionMonitoredQueueListing PatchSignalsAnomalydetectionQueuesMonitored (AnomalyDetectionMonitoredQueuesUpdateRequest body);

        /// <summary>
        /// Add or remove queues from anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of AnomalyDetectionMonitoredQueueListing</returns>
        
        ApiResponse<AnomalyDetectionMonitoredQueueListing> PatchSignalsAnomalydetectionQueuesMonitoredWithHttpInfo (AnomalyDetectionMonitoredQueuesUpdateRequest body);

        /// <summary>
        /// Create a queue anomaly export job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>QueueAnomalyExportJob</returns>
        
        QueueAnomalyExportJob PostSignalsAnomalydetectionQueueAnomaliesExportsJobs (AnomalyFilterRequest body);

        /// <summary>
        /// Create a queue anomaly export job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of QueueAnomalyExportJob</returns>
        
        ApiResponse<QueueAnomalyExportJob> PostSignalsAnomalydetectionQueueAnomaliesExportsJobsWithHttpInfo (AnomalyFilterRequest body);

        /// <summary>
        /// Query for queue anomalies
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>QueueAnomalyQueryListing</returns>
        
        QueueAnomalyQueryListing PostSignalsAnomalydetectionQueueAnomaliesQuery (AnomalyQueryRequest body);

        /// <summary>
        /// Query for queue anomalies
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of QueueAnomalyQueryListing</returns>
        
        ApiResponse<QueueAnomalyQueryListing> PostSignalsAnomalydetectionQueueAnomaliesQueryWithHttpInfo (AnomalyQueryRequest body);

        /// <summary>
        /// Get summary of queue anomalies
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>AnomalySummaryResponse</returns>
        
        AnomalySummaryResponse PostSignalsAnomalydetectionQueueAnomaliesSummary (AnomalySummaryRequest body);

        /// <summary>
        /// Get summary of queue anomalies
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of AnomalySummaryResponse</returns>
        
        ApiResponse<AnomalySummaryResponse> PostSignalsAnomalydetectionQueueAnomaliesSummaryWithHttpInfo (AnomalySummaryRequest body);

        /// <summary>
        /// Update organization specific anomaly settings
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>AnomalyDetectionSettingsResponse</returns>
        
        AnomalyDetectionSettingsResponse PutSignalsAnomalydetectionSettings (AnomalyDetectionSettingsRequest body);

        /// <summary>
        /// Update organization specific anomaly settings
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of AnomalyDetectionSettingsResponse</returns>
        
        ApiResponse<AnomalyDetectionSettingsResponse> PutSignalsAnomalydetectionSettingsWithHttpInfo (AnomalyDetectionSettingsRequest body);

        #endregion Synchronous Operations

        #region Asynchronous Operations

        /// <summary>
        /// Get forecasted bounds and analysis for the specified queue
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queueId">The ID of the queue for which to retrieve anomaly analysis</param>
        /// <param name="metrics">The metrics by which to filter the analysis. When not specified, returns all metrics (optional)</param>
        /// <param name="mediaTypes">The media types by which to filter the analysis. When not specified, returns analysis for Email, Message, and Voice (optional)</param>
        /// <param name="startTime">The start of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours before the most recent UTC midnight (optional)</param>
        /// <param name="endTime">The end of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours after the most recent UTC midnight (optional)</param>
        /// <returns>Task of AnomalyDetectionQueueAnalysisResponse</returns>
        
        System.Threading.Tasks.Task<AnomalyDetectionQueueAnalysisResponse> GetSignalsAnomalydetectionQueueAnalysisAsync (string queueId, List<string> metrics = null, List<string> mediaTypes = null, string startTime = null, string endTime = null);

        /// <summary>
        /// Get forecasted bounds and analysis for the specified queue
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queueId">The ID of the queue for which to retrieve anomaly analysis</param>
        /// <param name="metrics">The metrics by which to filter the analysis. When not specified, returns all metrics (optional)</param>
        /// <param name="mediaTypes">The media types by which to filter the analysis. When not specified, returns analysis for Email, Message, and Voice (optional)</param>
        /// <param name="startTime">The start of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours before the most recent UTC midnight (optional)</param>
        /// <param name="endTime">The end of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours after the most recent UTC midnight (optional)</param>
        /// <returns>Task of ApiResponse (AnomalyDetectionQueueAnalysisResponse)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionQueueAnalysisResponse>> GetSignalsAnomalydetectionQueueAnalysisAsyncWithHttpInfo (string queueId, List<string> metrics = null, List<string> mediaTypes = null, string startTime = null, string endTime = null);

        /// <summary>
        /// Get status of the queue anomaly export job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">The ID of the anomaly export job</param>
        /// <returns>Task of QueueAnomalyExportJob</returns>
        
        System.Threading.Tasks.Task<QueueAnomalyExportJob> GetSignalsAnomalydetectionQueueAnomaliesExportsJobAsync (string jobId);

        /// <summary>
        /// Get status of the queue anomaly export job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">The ID of the anomaly export job</param>
        /// <returns>Task of ApiResponse (QueueAnomalyExportJob)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<QueueAnomalyExportJob>> GetSignalsAnomalydetectionQueueAnomaliesExportsJobAsyncWithHttpInfo (string jobId);

        /// <summary>
        /// Get a queue anomaly by ID
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <returns>Task of QueueAnomalyResponse</returns>
        
        System.Threading.Tasks.Task<QueueAnomalyResponse> GetSignalsAnomalydetectionQueueAnomalyAsync (string anomalyId);

        /// <summary>
        /// Get a queue anomaly by ID
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <returns>Task of ApiResponse (QueueAnomalyResponse)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<QueueAnomalyResponse>> GetSignalsAnomalydetectionQueueAnomalyAsyncWithHttpInfo (string anomalyId);

        /// <summary>
        /// Get queues available for anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageNumber">Page number (optional, default to 1)</param>
        /// <param name="pageSize">Page size. Max is 1000. (optional, default to 50)</param>
        /// <returns>Task of AnomalyDetectionAvailableQueueListing</returns>
        
        System.Threading.Tasks.Task<AnomalyDetectionAvailableQueueListing> GetSignalsAnomalydetectionQueuesAvailableAsync (int? pageNumber = null, int? pageSize = null);

        /// <summary>
        /// Get queues available for anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageNumber">Page number (optional, default to 1)</param>
        /// <param name="pageSize">Page size. Max is 1000. (optional, default to 50)</param>
        /// <returns>Task of ApiResponse (AnomalyDetectionAvailableQueueListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionAvailableQueueListing>> GetSignalsAnomalydetectionQueuesAvailableAsyncWithHttpInfo (int? pageNumber = null, int? pageSize = null);

        /// <summary>
        /// Get the list of queues currently enabled for anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Task of AnomalyDetectionMonitoredQueueListing</returns>
        
        System.Threading.Tasks.Task<AnomalyDetectionMonitoredQueueListing> GetSignalsAnomalydetectionQueuesMonitoredAsync ();

        /// <summary>
        /// Get the list of queues currently enabled for anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Task of ApiResponse (AnomalyDetectionMonitoredQueueListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionMonitoredQueueListing>> GetSignalsAnomalydetectionQueuesMonitoredAsyncWithHttpInfo ();

        /// <summary>
        /// Get organization specific anomaly settings
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Task of AnomalyDetectionSettingsResponse</returns>
        
        System.Threading.Tasks.Task<AnomalyDetectionSettingsResponse> GetSignalsAnomalydetectionSettingsAsync ();

        /// <summary>
        /// Get organization specific anomaly settings
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Task of ApiResponse (AnomalyDetectionSettingsResponse)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionSettingsResponse>> GetSignalsAnomalydetectionSettingsAsyncWithHttpInfo ();

        /// <summary>
        /// Update a queue anomaly by ID
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <param name="body">body</param>
        /// <returns>Task of QueueAnomalyResponse</returns>
        
        System.Threading.Tasks.Task<QueueAnomalyResponse> PatchSignalsAnomalydetectionQueueAnomalyAsync (string anomalyId, QueueAnomalyUpdateRequest body);

        /// <summary>
        /// Update a queue anomaly by ID
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (QueueAnomalyResponse)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<QueueAnomalyResponse>> PatchSignalsAnomalydetectionQueueAnomalyAsyncWithHttpInfo (string anomalyId, QueueAnomalyUpdateRequest body);

        /// <summary>
        /// Add or remove queues from anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of AnomalyDetectionMonitoredQueueListing</returns>
        
        System.Threading.Tasks.Task<AnomalyDetectionMonitoredQueueListing> PatchSignalsAnomalydetectionQueuesMonitoredAsync (AnomalyDetectionMonitoredQueuesUpdateRequest body);

        /// <summary>
        /// Add or remove queues from anomaly detection monitoring
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (AnomalyDetectionMonitoredQueueListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionMonitoredQueueListing>> PatchSignalsAnomalydetectionQueuesMonitoredAsyncWithHttpInfo (AnomalyDetectionMonitoredQueuesUpdateRequest body);

        /// <summary>
        /// Create a queue anomaly export job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of QueueAnomalyExportJob</returns>
        
        System.Threading.Tasks.Task<QueueAnomalyExportJob> PostSignalsAnomalydetectionQueueAnomaliesExportsJobsAsync (AnomalyFilterRequest body);

        /// <summary>
        /// Create a queue anomaly export job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (QueueAnomalyExportJob)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<QueueAnomalyExportJob>> PostSignalsAnomalydetectionQueueAnomaliesExportsJobsAsyncWithHttpInfo (AnomalyFilterRequest body);

        /// <summary>
        /// Query for queue anomalies
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of QueueAnomalyQueryListing</returns>
        
        System.Threading.Tasks.Task<QueueAnomalyQueryListing> PostSignalsAnomalydetectionQueueAnomaliesQueryAsync (AnomalyQueryRequest body);

        /// <summary>
        /// Query for queue anomalies
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (QueueAnomalyQueryListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<QueueAnomalyQueryListing>> PostSignalsAnomalydetectionQueueAnomaliesQueryAsyncWithHttpInfo (AnomalyQueryRequest body);

        /// <summary>
        /// Get summary of queue anomalies
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of AnomalySummaryResponse</returns>
        
        System.Threading.Tasks.Task<AnomalySummaryResponse> PostSignalsAnomalydetectionQueueAnomaliesSummaryAsync (AnomalySummaryRequest body);

        /// <summary>
        /// Get summary of queue anomalies
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (AnomalySummaryResponse)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<AnomalySummaryResponse>> PostSignalsAnomalydetectionQueueAnomaliesSummaryAsyncWithHttpInfo (AnomalySummaryRequest body);

        /// <summary>
        /// Update organization specific anomaly settings
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of AnomalyDetectionSettingsResponse</returns>
        
        System.Threading.Tasks.Task<AnomalyDetectionSettingsResponse> PutSignalsAnomalydetectionSettingsAsync (AnomalyDetectionSettingsRequest body);

        /// <summary>
        /// Update organization specific anomaly settings
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (AnomalyDetectionSettingsResponse)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionSettingsResponse>> PutSignalsAnomalydetectionSettingsAsyncWithHttpInfo (AnomalyDetectionSettingsRequest body);

        #endregion Asynchronous Operations

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class AnomalyDetectionApi : IAnomalyDetectionApi
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionApi"/> class.
        /// </summary>
        /// <returns></returns>
        public AnomalyDetectionApi(String basePath)
        {
            this.Configuration = new PureCloudPlatform.Client.V2.Client.Configuration(new ApiClient(basePath));

            // ensure API client has configuration ready
            if (this.Configuration.ApiClient.Configuration == null)
            {
                this.Configuration.ApiClient.Configuration = this.Configuration;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionApi"/> class
        /// using Configuration object
        /// </summary>
        /// <param name="configuration">An instance of Configuration</param>
        /// <returns></returns>
        public AnomalyDetectionApi(PureCloudPlatform.Client.V2.Client.Configuration configuration = null)
        {
            if (configuration == null) // use the default one in Configuration
                this.Configuration = PureCloudPlatform.Client.V2.Client.Configuration.Default;
            else
                this.Configuration = configuration;

            // ensure API client has configuration ready
            if (this.Configuration.ApiClient.Configuration == null)
            {
                this.Configuration.ApiClient.Configuration = this.Configuration;
            }
        }

        /// <summary>
        /// Gets the base path of the API client.
        /// </summary>
        /// <value>The base path</value>
        public String GetBasePath()
        {
             return this.Configuration.ApiClient.ClientOptions.BaseUrl.ToString();
        }

        /// <summary>
        /// Sets the base path of the API client.
        /// </summary>
        /// <value>The base path</value>
        [Obsolete("SetBasePath is deprecated, please do 'this.Configuration.ApiClient = new ApiClient(\"http://new-path\")' instead.")]
        public void SetBasePath(String basePath)
        {
            // do nothing
        }

        /// <summary>
        /// Gets or sets the configuration object
        /// </summary>
        /// <value>An instance of the Configuration</value>
        public PureCloudPlatform.Client.V2.Client.Configuration Configuration {get; set;}

        /// <summary>
        /// Gets the default header.
        /// </summary>
        /// <returns>Dictionary of HTTP header</returns>
        [Obsolete("DefaultHeader is deprecated, please use this.Configuration.DefaultHeader instead.")]
        public Dictionary<String, String> DefaultHeader()
        {
            return this.Configuration.DefaultHeader;
        }

        /// <summary>
        /// Add default header.
        /// </summary>
        /// <param name="key">Header field name.</param>
        /// <param name="value">Header field value.</param>
        /// <returns></returns>
        [Obsolete("AddDefaultHeader is deprecated, please use this.Configuration.AddDefaultHeader instead.")]
        public void AddDefaultHeader(string key, string value)
        {
            this.Configuration.AddDefaultHeader(key, value);
        }


        /// <summary>
        /// Get forecasted bounds and analysis for the specified queue 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queueId">The ID of the queue for which to retrieve anomaly analysis</param>
        /// <param name="metrics">The metrics by which to filter the analysis. When not specified, returns all metrics (optional)</param>
        /// <param name="mediaTypes">The media types by which to filter the analysis. When not specified, returns analysis for Email, Message, and Voice (optional)</param>
        /// <param name="startTime">The start of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours before the most recent UTC midnight (optional)</param>
        /// <param name="endTime">The end of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours after the most recent UTC midnight (optional)</param>
        /// <returns>AnomalyDetectionQueueAnalysisResponse</returns>
        
        public AnomalyDetectionQueueAnalysisResponse GetSignalsAnomalydetectionQueueAnalysis (string queueId, List<string> metrics = null, List<string> mediaTypes = null, string startTime = null, string endTime = null)
        {
             ApiResponse<AnomalyDetectionQueueAnalysisResponse> localVarResponse = GetSignalsAnomalydetectionQueueAnalysisWithHttpInfo(queueId, metrics, mediaTypes, startTime, endTime);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get forecasted bounds and analysis for the specified queue 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queueId">The ID of the queue for which to retrieve anomaly analysis</param>
        /// <param name="metrics">The metrics by which to filter the analysis. When not specified, returns all metrics (optional)</param>
        /// <param name="mediaTypes">The media types by which to filter the analysis. When not specified, returns analysis for Email, Message, and Voice (optional)</param>
        /// <param name="startTime">The start of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours before the most recent UTC midnight (optional)</param>
        /// <param name="endTime">The end of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours after the most recent UTC midnight (optional)</param>
        /// <returns>ApiResponse of AnomalyDetectionQueueAnalysisResponse</returns>
        
        public ApiResponse< AnomalyDetectionQueueAnalysisResponse > GetSignalsAnomalydetectionQueueAnalysisWithHttpInfo (string queueId, List<string> metrics = null, List<string> mediaTypes = null, string startTime = null, string endTime = null)
        { 
            // verify the required parameter 'queueId' is set
            if (queueId == null)
                throw new ApiException(400, "Missing required parameter 'queueId' when calling AnomalyDetectionApi->GetSignalsAnomalydetectionQueueAnalysis");

            var localVarPath = "/api/v2/signals/anomalydetection/queues/{queueId}/analysis";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params
            if (queueId != null) localVarPathParams.Add("queueId", this.Configuration.ApiClient.ParameterToString(queueId));

            // Query params
            if (metrics != null) metrics.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("metrics", this.Configuration.ApiClient.ParameterToString(obj))); });
            if (mediaTypes != null) mediaTypes.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("mediaTypes", this.Configuration.ApiClient.ParameterToString(obj))); });
            if (startTime != null) localVarQueryParams.Add(new Tuple<string, string>("startTime", this.Configuration.ApiClient.ParameterToString(startTime)));
            if (endTime != null) localVarQueryParams.Add(new Tuple<string, string>("endTime", this.Configuration.ApiClient.ParameterToString(endTime)));

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnalysis: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionQueueAnalysis: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnalysis: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionQueueAnalysisResponse>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionQueueAnalysisResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionQueueAnalysisResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get forecasted bounds and analysis for the specified queue 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queueId">The ID of the queue for which to retrieve anomaly analysis</param>
        /// <param name="metrics">The metrics by which to filter the analysis. When not specified, returns all metrics (optional)</param>
        /// <param name="mediaTypes">The media types by which to filter the analysis. When not specified, returns analysis for Email, Message, and Voice (optional)</param>
        /// <param name="startTime">The start of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours before the most recent UTC midnight (optional)</param>
        /// <param name="endTime">The end of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours after the most recent UTC midnight (optional)</param>
        /// <returns>Task of AnomalyDetectionQueueAnalysisResponse</returns>
        
        public async System.Threading.Tasks.Task<AnomalyDetectionQueueAnalysisResponse> GetSignalsAnomalydetectionQueueAnalysisAsync (string queueId, List<string> metrics = null, List<string> mediaTypes = null, string startTime = null, string endTime = null)
        {
             ApiResponse<AnomalyDetectionQueueAnalysisResponse> localVarResponse = await GetSignalsAnomalydetectionQueueAnalysisAsyncWithHttpInfo(queueId, metrics, mediaTypes, startTime, endTime);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get forecasted bounds and analysis for the specified queue 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="queueId">The ID of the queue for which to retrieve anomaly analysis</param>
        /// <param name="metrics">The metrics by which to filter the analysis. When not specified, returns all metrics (optional)</param>
        /// <param name="mediaTypes">The media types by which to filter the analysis. When not specified, returns analysis for Email, Message, and Voice (optional)</param>
        /// <param name="startTime">The start of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours before the most recent UTC midnight (optional)</param>
        /// <param name="endTime">The end of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours after the most recent UTC midnight (optional)</param>
        /// <returns>Task of ApiResponse (AnomalyDetectionQueueAnalysisResponse)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionQueueAnalysisResponse>> GetSignalsAnomalydetectionQueueAnalysisAsyncWithHttpInfo (string queueId, List<string> metrics = null, List<string> mediaTypes = null, string startTime = null, string endTime = null)
        { 
            // verify the required parameter 'queueId' is set
            if (queueId == null)
                throw new ApiException(400, "Missing required parameter 'queueId' when calling AnomalyDetectionApi->GetSignalsAnomalydetectionQueueAnalysis");
            

            var localVarPath = "/api/v2/signals/anomalydetection/queues/{queueId}/analysis";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params
            if (queueId != null) localVarPathParams.Add("queueId", this.Configuration.ApiClient.ParameterToString(queueId));

            // Query params
            if (metrics != null) metrics.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("metrics", this.Configuration.ApiClient.ParameterToString(obj))); });
            if (mediaTypes != null) mediaTypes.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("mediaTypes", this.Configuration.ApiClient.ParameterToString(obj))); });
            if (startTime != null) localVarQueryParams.Add(new Tuple<string, string>("startTime", this.Configuration.ApiClient.ParameterToString(startTime)));
            if (endTime != null) localVarQueryParams.Add(new Tuple<string, string>("endTime", this.Configuration.ApiClient.ParameterToString(endTime)));

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnalysis: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionQueueAnalysis: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnalysis: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionQueueAnalysisResponse>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionQueueAnalysisResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionQueueAnalysisResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get status of the queue anomaly export job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">The ID of the anomaly export job</param>
        /// <returns>QueueAnomalyExportJob</returns>
        
        public QueueAnomalyExportJob GetSignalsAnomalydetectionQueueAnomaliesExportsJob (string jobId)
        {
             ApiResponse<QueueAnomalyExportJob> localVarResponse = GetSignalsAnomalydetectionQueueAnomaliesExportsJobWithHttpInfo(jobId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get status of the queue anomaly export job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">The ID of the anomaly export job</param>
        /// <returns>ApiResponse of QueueAnomalyExportJob</returns>
        
        public ApiResponse< QueueAnomalyExportJob > GetSignalsAnomalydetectionQueueAnomaliesExportsJobWithHttpInfo (string jobId)
        { 
            // verify the required parameter 'jobId' is set
            if (jobId == null)
                throw new ApiException(400, "Missing required parameter 'jobId' when calling AnomalyDetectionApi->GetSignalsAnomalydetectionQueueAnomaliesExportsJob");

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/exports/jobs/{jobId}";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params
            if (jobId != null) localVarPathParams.Add("jobId", this.Configuration.ApiClient.ParameterToString(jobId));

            // Query params

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnomaliesExportsJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionQueueAnomaliesExportsJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnomaliesExportsJob: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<QueueAnomalyExportJob>(localVarStatusCode,
                localVarHeaders,
                (QueueAnomalyExportJob) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(QueueAnomalyExportJob)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get status of the queue anomaly export job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">The ID of the anomaly export job</param>
        /// <returns>Task of QueueAnomalyExportJob</returns>
        
        public async System.Threading.Tasks.Task<QueueAnomalyExportJob> GetSignalsAnomalydetectionQueueAnomaliesExportsJobAsync (string jobId)
        {
             ApiResponse<QueueAnomalyExportJob> localVarResponse = await GetSignalsAnomalydetectionQueueAnomaliesExportsJobAsyncWithHttpInfo(jobId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get status of the queue anomaly export job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">The ID of the anomaly export job</param>
        /// <returns>Task of ApiResponse (QueueAnomalyExportJob)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<QueueAnomalyExportJob>> GetSignalsAnomalydetectionQueueAnomaliesExportsJobAsyncWithHttpInfo (string jobId)
        { 
            // verify the required parameter 'jobId' is set
            if (jobId == null)
                throw new ApiException(400, "Missing required parameter 'jobId' when calling AnomalyDetectionApi->GetSignalsAnomalydetectionQueueAnomaliesExportsJob");
            

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/exports/jobs/{jobId}";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params
            if (jobId != null) localVarPathParams.Add("jobId", this.Configuration.ApiClient.ParameterToString(jobId));

            // Query params

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnomaliesExportsJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionQueueAnomaliesExportsJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnomaliesExportsJob: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<QueueAnomalyExportJob>(localVarStatusCode,
                localVarHeaders,
                (QueueAnomalyExportJob) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(QueueAnomalyExportJob)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a queue anomaly by ID 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <returns>QueueAnomalyResponse</returns>
        
        public QueueAnomalyResponse GetSignalsAnomalydetectionQueueAnomaly (string anomalyId)
        {
             ApiResponse<QueueAnomalyResponse> localVarResponse = GetSignalsAnomalydetectionQueueAnomalyWithHttpInfo(anomalyId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a queue anomaly by ID 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <returns>ApiResponse of QueueAnomalyResponse</returns>
        
        public ApiResponse< QueueAnomalyResponse > GetSignalsAnomalydetectionQueueAnomalyWithHttpInfo (string anomalyId)
        { 
            // verify the required parameter 'anomalyId' is set
            if (anomalyId == null)
                throw new ApiException(400, "Missing required parameter 'anomalyId' when calling AnomalyDetectionApi->GetSignalsAnomalydetectionQueueAnomaly");

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/{anomalyId}";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params
            if (anomalyId != null) localVarPathParams.Add("anomalyId", this.Configuration.ApiClient.ParameterToString(anomalyId));

            // Query params

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<QueueAnomalyResponse>(localVarStatusCode,
                localVarHeaders,
                (QueueAnomalyResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(QueueAnomalyResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a queue anomaly by ID 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <returns>Task of QueueAnomalyResponse</returns>
        
        public async System.Threading.Tasks.Task<QueueAnomalyResponse> GetSignalsAnomalydetectionQueueAnomalyAsync (string anomalyId)
        {
             ApiResponse<QueueAnomalyResponse> localVarResponse = await GetSignalsAnomalydetectionQueueAnomalyAsyncWithHttpInfo(anomalyId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a queue anomaly by ID 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <returns>Task of ApiResponse (QueueAnomalyResponse)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<QueueAnomalyResponse>> GetSignalsAnomalydetectionQueueAnomalyAsyncWithHttpInfo (string anomalyId)
        { 
            // verify the required parameter 'anomalyId' is set
            if (anomalyId == null)
                throw new ApiException(400, "Missing required parameter 'anomalyId' when calling AnomalyDetectionApi->GetSignalsAnomalydetectionQueueAnomaly");
            

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/{anomalyId}";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params
            if (anomalyId != null) localVarPathParams.Add("anomalyId", this.Configuration.ApiClient.ParameterToString(anomalyId));

            // Query params

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<QueueAnomalyResponse>(localVarStatusCode,
                localVarHeaders,
                (QueueAnomalyResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(QueueAnomalyResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get queues available for anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageNumber">Page number (optional, default to 1)</param>
        /// <param name="pageSize">Page size. Max is 1000. (optional, default to 50)</param>
        /// <returns>AnomalyDetectionAvailableQueueListing</returns>
        
        public AnomalyDetectionAvailableQueueListing GetSignalsAnomalydetectionQueuesAvailable (int? pageNumber = null, int? pageSize = null)
        {
             ApiResponse<AnomalyDetectionAvailableQueueListing> localVarResponse = GetSignalsAnomalydetectionQueuesAvailableWithHttpInfo(pageNumber, pageSize);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get queues available for anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageNumber">Page number (optional, default to 1)</param>
        /// <param name="pageSize">Page size. Max is 1000. (optional, default to 50)</param>
        /// <returns>ApiResponse of AnomalyDetectionAvailableQueueListing</returns>
        
        public ApiResponse< AnomalyDetectionAvailableQueueListing > GetSignalsAnomalydetectionQueuesAvailableWithHttpInfo (int? pageNumber = null, int? pageSize = null)
        { 

            var localVarPath = "/api/v2/signals/anomalydetection/queues/available";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params
            if (pageNumber != null) localVarQueryParams.Add(new Tuple<string, string>("pageNumber", this.Configuration.ApiClient.ParameterToString(pageNumber)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueuesAvailable: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionQueuesAvailable: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueuesAvailable: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionAvailableQueueListing>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionAvailableQueueListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionAvailableQueueListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get queues available for anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageNumber">Page number (optional, default to 1)</param>
        /// <param name="pageSize">Page size. Max is 1000. (optional, default to 50)</param>
        /// <returns>Task of AnomalyDetectionAvailableQueueListing</returns>
        
        public async System.Threading.Tasks.Task<AnomalyDetectionAvailableQueueListing> GetSignalsAnomalydetectionQueuesAvailableAsync (int? pageNumber = null, int? pageSize = null)
        {
             ApiResponse<AnomalyDetectionAvailableQueueListing> localVarResponse = await GetSignalsAnomalydetectionQueuesAvailableAsyncWithHttpInfo(pageNumber, pageSize);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get queues available for anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="pageNumber">Page number (optional, default to 1)</param>
        /// <param name="pageSize">Page size. Max is 1000. (optional, default to 50)</param>
        /// <returns>Task of ApiResponse (AnomalyDetectionAvailableQueueListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionAvailableQueueListing>> GetSignalsAnomalydetectionQueuesAvailableAsyncWithHttpInfo (int? pageNumber = null, int? pageSize = null)
        { 

            var localVarPath = "/api/v2/signals/anomalydetection/queues/available";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params
            if (pageNumber != null) localVarQueryParams.Add(new Tuple<string, string>("pageNumber", this.Configuration.ApiClient.ParameterToString(pageNumber)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueuesAvailable: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionQueuesAvailable: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueuesAvailable: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionAvailableQueueListing>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionAvailableQueueListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionAvailableQueueListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get the list of queues currently enabled for anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>AnomalyDetectionMonitoredQueueListing</returns>
        
        public AnomalyDetectionMonitoredQueueListing GetSignalsAnomalydetectionQueuesMonitored ()
        {
             ApiResponse<AnomalyDetectionMonitoredQueueListing> localVarResponse = GetSignalsAnomalydetectionQueuesMonitoredWithHttpInfo();
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get the list of queues currently enabled for anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of AnomalyDetectionMonitoredQueueListing</returns>
        
        public ApiResponse< AnomalyDetectionMonitoredQueueListing > GetSignalsAnomalydetectionQueuesMonitoredWithHttpInfo ()
        { 

            var localVarPath = "/api/v2/signals/anomalydetection/queues/monitored";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionMonitoredQueueListing>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionMonitoredQueueListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionMonitoredQueueListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get the list of queues currently enabled for anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Task of AnomalyDetectionMonitoredQueueListing</returns>
        
        public async System.Threading.Tasks.Task<AnomalyDetectionMonitoredQueueListing> GetSignalsAnomalydetectionQueuesMonitoredAsync ()
        {
             ApiResponse<AnomalyDetectionMonitoredQueueListing> localVarResponse = await GetSignalsAnomalydetectionQueuesMonitoredAsyncWithHttpInfo();
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get the list of queues currently enabled for anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Task of ApiResponse (AnomalyDetectionMonitoredQueueListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionMonitoredQueueListing>> GetSignalsAnomalydetectionQueuesMonitoredAsyncWithHttpInfo ()
        { 

            var localVarPath = "/api/v2/signals/anomalydetection/queues/monitored";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionMonitoredQueueListing>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionMonitoredQueueListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionMonitoredQueueListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get organization specific anomaly settings 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>AnomalyDetectionSettingsResponse</returns>
        
        public AnomalyDetectionSettingsResponse GetSignalsAnomalydetectionSettings ()
        {
             ApiResponse<AnomalyDetectionSettingsResponse> localVarResponse = GetSignalsAnomalydetectionSettingsWithHttpInfo();
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get organization specific anomaly settings 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>ApiResponse of AnomalyDetectionSettingsResponse</returns>
        
        public ApiResponse< AnomalyDetectionSettingsResponse > GetSignalsAnomalydetectionSettingsWithHttpInfo ()
        { 

            var localVarPath = "/api/v2/signals/anomalydetection/settings";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionSettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionSettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionSettings: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionSettingsResponse>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionSettingsResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionSettingsResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get organization specific anomaly settings 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Task of AnomalyDetectionSettingsResponse</returns>
        
        public async System.Threading.Tasks.Task<AnomalyDetectionSettingsResponse> GetSignalsAnomalydetectionSettingsAsync ()
        {
             ApiResponse<AnomalyDetectionSettingsResponse> localVarResponse = await GetSignalsAnomalydetectionSettingsAsyncWithHttpInfo();
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get organization specific anomaly settings 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <returns>Task of ApiResponse (AnomalyDetectionSettingsResponse)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionSettingsResponse>> GetSignalsAnomalydetectionSettingsAsyncWithHttpInfo ()
        { 

            var localVarPath = "/api/v2/signals/anomalydetection/settings";
            var localVarHttpMethod = "Get";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param


            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionSettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetSignalsAnomalydetectionSettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetSignalsAnomalydetectionSettings: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionSettingsResponse>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionSettingsResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionSettingsResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update a queue anomaly by ID 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <param name="body">body</param>
        /// <returns>QueueAnomalyResponse</returns>
        
        public QueueAnomalyResponse PatchSignalsAnomalydetectionQueueAnomaly (string anomalyId, QueueAnomalyUpdateRequest body)
        {
             ApiResponse<QueueAnomalyResponse> localVarResponse = PatchSignalsAnomalydetectionQueueAnomalyWithHttpInfo(anomalyId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update a queue anomaly by ID 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of QueueAnomalyResponse</returns>
        
        public ApiResponse< QueueAnomalyResponse > PatchSignalsAnomalydetectionQueueAnomalyWithHttpInfo (string anomalyId, QueueAnomalyUpdateRequest body)
        { 
            // verify the required parameter 'anomalyId' is set
            if (anomalyId == null)
                throw new ApiException(400, "Missing required parameter 'anomalyId' when calling AnomalyDetectionApi->PatchSignalsAnomalydetectionQueueAnomaly");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PatchSignalsAnomalydetectionQueueAnomaly");

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/{anomalyId}";
            var localVarHttpMethod = "Patch";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params
            if (anomalyId != null) localVarPathParams.Add("anomalyId", this.Configuration.ApiClient.ParameterToString(anomalyId));

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PatchSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<QueueAnomalyResponse>(localVarStatusCode,
                localVarHeaders,
                (QueueAnomalyResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(QueueAnomalyResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update a queue anomaly by ID 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <param name="body">body</param>
        /// <returns>Task of QueueAnomalyResponse</returns>
        
        public async System.Threading.Tasks.Task<QueueAnomalyResponse> PatchSignalsAnomalydetectionQueueAnomalyAsync (string anomalyId, QueueAnomalyUpdateRequest body)
        {
             ApiResponse<QueueAnomalyResponse> localVarResponse = await PatchSignalsAnomalydetectionQueueAnomalyAsyncWithHttpInfo(anomalyId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update a queue anomaly by ID 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="anomalyId">The ID of the queue anomaly</param>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (QueueAnomalyResponse)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<QueueAnomalyResponse>> PatchSignalsAnomalydetectionQueueAnomalyAsyncWithHttpInfo (string anomalyId, QueueAnomalyUpdateRequest body)
        { 
            // verify the required parameter 'anomalyId' is set
            if (anomalyId == null)
                throw new ApiException(400, "Missing required parameter 'anomalyId' when calling AnomalyDetectionApi->PatchSignalsAnomalydetectionQueueAnomaly");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PatchSignalsAnomalydetectionQueueAnomaly");
            

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/{anomalyId}";
            var localVarHttpMethod = "Patch";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params
            if (anomalyId != null) localVarPathParams.Add("anomalyId", this.Configuration.ApiClient.ParameterToString(anomalyId));

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PatchSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchSignalsAnomalydetectionQueueAnomaly: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<QueueAnomalyResponse>(localVarStatusCode,
                localVarHeaders,
                (QueueAnomalyResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(QueueAnomalyResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Add or remove queues from anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>AnomalyDetectionMonitoredQueueListing</returns>
        
        public AnomalyDetectionMonitoredQueueListing PatchSignalsAnomalydetectionQueuesMonitored (AnomalyDetectionMonitoredQueuesUpdateRequest body)
        {
             ApiResponse<AnomalyDetectionMonitoredQueueListing> localVarResponse = PatchSignalsAnomalydetectionQueuesMonitoredWithHttpInfo(body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Add or remove queues from anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of AnomalyDetectionMonitoredQueueListing</returns>
        
        public ApiResponse< AnomalyDetectionMonitoredQueueListing > PatchSignalsAnomalydetectionQueuesMonitoredWithHttpInfo (AnomalyDetectionMonitoredQueuesUpdateRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PatchSignalsAnomalydetectionQueuesMonitored");

            var localVarPath = "/api/v2/signals/anomalydetection/queues/monitored";
            var localVarHttpMethod = "Patch";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PatchSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionMonitoredQueueListing>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionMonitoredQueueListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionMonitoredQueueListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Add or remove queues from anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of AnomalyDetectionMonitoredQueueListing</returns>
        
        public async System.Threading.Tasks.Task<AnomalyDetectionMonitoredQueueListing> PatchSignalsAnomalydetectionQueuesMonitoredAsync (AnomalyDetectionMonitoredQueuesUpdateRequest body)
        {
             ApiResponse<AnomalyDetectionMonitoredQueueListing> localVarResponse = await PatchSignalsAnomalydetectionQueuesMonitoredAsyncWithHttpInfo(body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Add or remove queues from anomaly detection monitoring 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (AnomalyDetectionMonitoredQueueListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionMonitoredQueueListing>> PatchSignalsAnomalydetectionQueuesMonitoredAsyncWithHttpInfo (AnomalyDetectionMonitoredQueuesUpdateRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PatchSignalsAnomalydetectionQueuesMonitored");
            

            var localVarPath = "/api/v2/signals/anomalydetection/queues/monitored";
            var localVarHttpMethod = "Patch";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PatchSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchSignalsAnomalydetectionQueuesMonitored: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionMonitoredQueueListing>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionMonitoredQueueListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionMonitoredQueueListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Create a queue anomaly export job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>QueueAnomalyExportJob</returns>
        
        public QueueAnomalyExportJob PostSignalsAnomalydetectionQueueAnomaliesExportsJobs (AnomalyFilterRequest body)
        {
             ApiResponse<QueueAnomalyExportJob> localVarResponse = PostSignalsAnomalydetectionQueueAnomaliesExportsJobsWithHttpInfo(body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Create a queue anomaly export job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of QueueAnomalyExportJob</returns>
        
        public ApiResponse< QueueAnomalyExportJob > PostSignalsAnomalydetectionQueueAnomaliesExportsJobsWithHttpInfo (AnomalyFilterRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PostSignalsAnomalydetectionQueueAnomaliesExportsJobs");

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/exports/jobs";
            var localVarHttpMethod = "Post";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesExportsJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostSignalsAnomalydetectionQueueAnomaliesExportsJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesExportsJobs: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<QueueAnomalyExportJob>(localVarStatusCode,
                localVarHeaders,
                (QueueAnomalyExportJob) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(QueueAnomalyExportJob)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Create a queue anomaly export job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of QueueAnomalyExportJob</returns>
        
        public async System.Threading.Tasks.Task<QueueAnomalyExportJob> PostSignalsAnomalydetectionQueueAnomaliesExportsJobsAsync (AnomalyFilterRequest body)
        {
             ApiResponse<QueueAnomalyExportJob> localVarResponse = await PostSignalsAnomalydetectionQueueAnomaliesExportsJobsAsyncWithHttpInfo(body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Create a queue anomaly export job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (QueueAnomalyExportJob)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<QueueAnomalyExportJob>> PostSignalsAnomalydetectionQueueAnomaliesExportsJobsAsyncWithHttpInfo (AnomalyFilterRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PostSignalsAnomalydetectionQueueAnomaliesExportsJobs");
            

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/exports/jobs";
            var localVarHttpMethod = "Post";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesExportsJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostSignalsAnomalydetectionQueueAnomaliesExportsJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesExportsJobs: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<QueueAnomalyExportJob>(localVarStatusCode,
                localVarHeaders,
                (QueueAnomalyExportJob) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(QueueAnomalyExportJob)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Query for queue anomalies 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>QueueAnomalyQueryListing</returns>
        
        public QueueAnomalyQueryListing PostSignalsAnomalydetectionQueueAnomaliesQuery (AnomalyQueryRequest body)
        {
             ApiResponse<QueueAnomalyQueryListing> localVarResponse = PostSignalsAnomalydetectionQueueAnomaliesQueryWithHttpInfo(body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Query for queue anomalies 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of QueueAnomalyQueryListing</returns>
        
        public ApiResponse< QueueAnomalyQueryListing > PostSignalsAnomalydetectionQueueAnomaliesQueryWithHttpInfo (AnomalyQueryRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PostSignalsAnomalydetectionQueueAnomaliesQuery");

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/query";
            var localVarHttpMethod = "Post";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostSignalsAnomalydetectionQueueAnomaliesQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesQuery: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<QueueAnomalyQueryListing>(localVarStatusCode,
                localVarHeaders,
                (QueueAnomalyQueryListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(QueueAnomalyQueryListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Query for queue anomalies 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of QueueAnomalyQueryListing</returns>
        
        public async System.Threading.Tasks.Task<QueueAnomalyQueryListing> PostSignalsAnomalydetectionQueueAnomaliesQueryAsync (AnomalyQueryRequest body)
        {
             ApiResponse<QueueAnomalyQueryListing> localVarResponse = await PostSignalsAnomalydetectionQueueAnomaliesQueryAsyncWithHttpInfo(body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Query for queue anomalies 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (QueueAnomalyQueryListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<QueueAnomalyQueryListing>> PostSignalsAnomalydetectionQueueAnomaliesQueryAsyncWithHttpInfo (AnomalyQueryRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PostSignalsAnomalydetectionQueueAnomaliesQuery");
            

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/query";
            var localVarHttpMethod = "Post";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostSignalsAnomalydetectionQueueAnomaliesQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesQuery: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<QueueAnomalyQueryListing>(localVarStatusCode,
                localVarHeaders,
                (QueueAnomalyQueryListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(QueueAnomalyQueryListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get summary of queue anomalies 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>AnomalySummaryResponse</returns>
        
        public AnomalySummaryResponse PostSignalsAnomalydetectionQueueAnomaliesSummary (AnomalySummaryRequest body)
        {
             ApiResponse<AnomalySummaryResponse> localVarResponse = PostSignalsAnomalydetectionQueueAnomaliesSummaryWithHttpInfo(body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get summary of queue anomalies 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of AnomalySummaryResponse</returns>
        
        public ApiResponse< AnomalySummaryResponse > PostSignalsAnomalydetectionQueueAnomaliesSummaryWithHttpInfo (AnomalySummaryRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PostSignalsAnomalydetectionQueueAnomaliesSummary");

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/summary";
            var localVarHttpMethod = "Post";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesSummary: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostSignalsAnomalydetectionQueueAnomaliesSummary: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesSummary: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalySummaryResponse>(localVarStatusCode,
                localVarHeaders,
                (AnomalySummaryResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalySummaryResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get summary of queue anomalies 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of AnomalySummaryResponse</returns>
        
        public async System.Threading.Tasks.Task<AnomalySummaryResponse> PostSignalsAnomalydetectionQueueAnomaliesSummaryAsync (AnomalySummaryRequest body)
        {
             ApiResponse<AnomalySummaryResponse> localVarResponse = await PostSignalsAnomalydetectionQueueAnomaliesSummaryAsyncWithHttpInfo(body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get summary of queue anomalies 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (AnomalySummaryResponse)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<AnomalySummaryResponse>> PostSignalsAnomalydetectionQueueAnomaliesSummaryAsyncWithHttpInfo (AnomalySummaryRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PostSignalsAnomalydetectionQueueAnomaliesSummary");
            

            var localVarPath = "/api/v2/signals/anomalydetection/queue/anomalies/summary";
            var localVarHttpMethod = "Post";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesSummary: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostSignalsAnomalydetectionQueueAnomaliesSummary: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostSignalsAnomalydetectionQueueAnomaliesSummary: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalySummaryResponse>(localVarStatusCode,
                localVarHeaders,
                (AnomalySummaryResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalySummaryResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update organization specific anomaly settings 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>AnomalyDetectionSettingsResponse</returns>
        
        public AnomalyDetectionSettingsResponse PutSignalsAnomalydetectionSettings (AnomalyDetectionSettingsRequest body)
        {
             ApiResponse<AnomalyDetectionSettingsResponse> localVarResponse = PutSignalsAnomalydetectionSettingsWithHttpInfo(body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update organization specific anomaly settings 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>ApiResponse of AnomalyDetectionSettingsResponse</returns>
        
        public ApiResponse< AnomalyDetectionSettingsResponse > PutSignalsAnomalydetectionSettingsWithHttpInfo (AnomalyDetectionSettingsRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PutSignalsAnomalydetectionSettings");

            var localVarPath = "/api/v2/signals/anomalydetection/settings";
            var localVarHttpMethod = "Put";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"
                

            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = this.Configuration.ApiClient.CallApi(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PutSignalsAnomalydetectionSettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PutSignalsAnomalydetectionSettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PutSignalsAnomalydetectionSettings: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionSettingsResponse>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionSettingsResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionSettingsResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update organization specific anomaly settings 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of AnomalyDetectionSettingsResponse</returns>
        
        public async System.Threading.Tasks.Task<AnomalyDetectionSettingsResponse> PutSignalsAnomalydetectionSettingsAsync (AnomalyDetectionSettingsRequest body)
        {
             ApiResponse<AnomalyDetectionSettingsResponse> localVarResponse = await PutSignalsAnomalydetectionSettingsAsyncWithHttpInfo(body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update organization specific anomaly settings 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">body</param>
        /// <returns>Task of ApiResponse (AnomalyDetectionSettingsResponse)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<AnomalyDetectionSettingsResponse>> PutSignalsAnomalydetectionSettingsAsyncWithHttpInfo (AnomalyDetectionSettingsRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling AnomalyDetectionApi->PutSignalsAnomalydetectionSettings");
            

            var localVarPath = "/api/v2/signals/anomalydetection/settings";
            var localVarHttpMethod = "Put";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<Tuple<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, IFileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
                "application/json"
                
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {

                "application/json"

                
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            // set "format" to json by default
            // e.g. /pet/{petId}.{format} becomes /pet/{petId}.json
            localVarPathParams.Add("format", "json");

            // Path params

            // Query params

            // Header params

            // Form params
            
            // Body param
            if (body != null && body.GetType() != typeof(byte[]))
                localVarPostBody = this.Configuration.ApiClient.Serialize(body); // http body (model) parameter
            else
                localVarPostBody = body; // byte array



            // authentication (PureCloud OAuth) required
            // oauth required
            if (!String.IsNullOrEmpty(Configuration.AccessToken))
            {
                localVarHeaderParams["Authorization"] = "Bearer " + this.Configuration.AccessToken;
            }

            // make the HTTP request
            IHttpResponse localVarResponse = await this.Configuration.ApiClient.CallApiAsync(localVarPath,
                localVarHttpMethod, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType) as IHttpResponse;

            int localVarStatusCode = (int) localVarResponse.StatusCode;

            Dictionary<string, string> localVarHeaders = localVarResponse.Headers ?? new Dictionary<string, string>();

            if (localVarStatusCode >= 400)
                throw new ApiException (localVarStatusCode, "Error calling PutSignalsAnomalydetectionSettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PutSignalsAnomalydetectionSettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PutSignalsAnomalydetectionSettings: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<AnomalyDetectionSettingsResponse>(localVarStatusCode,
                localVarHeaders,
                (AnomalyDetectionSettingsResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(AnomalyDetectionSettingsResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



    }

}
