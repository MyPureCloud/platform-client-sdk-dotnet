# AnomalyDetectionApi

## PureCloudPlatform.Client.V2.Api.AnomalyDetectionApi

All URIs are relative to *https://api.mypurecloud.com*

| Method | HTTP request | Description |
| ------------- | ------------- | ------------- |
| [**GetSignalsAnomalydetectionQueueAnalysis**](#GetSignalsAnomalydetectionQueueAnalysis) | **Get** /api/v2/signals/anomalydetection/queues/{queueId}/analysis | Get forecasted bounds and analysis for the specified queue |
| [**GetSignalsAnomalydetectionQueueAnomaliesExportsJob**](#GetSignalsAnomalydetectionQueueAnomaliesExportsJob) | **Get** /api/v2/signals/anomalydetection/queue/anomalies/exports/jobs/{jobId} | Get status of the queue anomaly export job |
| [**GetSignalsAnomalydetectionQueueAnomaly**](#GetSignalsAnomalydetectionQueueAnomaly) | **Get** /api/v2/signals/anomalydetection/queue/anomalies/{anomalyId} | Get a queue anomaly by ID |
| [**GetSignalsAnomalydetectionQueuesAvailable**](#GetSignalsAnomalydetectionQueuesAvailable) | **Get** /api/v2/signals/anomalydetection/queues/available | Get queues available for anomaly detection monitoring |
| [**GetSignalsAnomalydetectionQueuesMonitored**](#GetSignalsAnomalydetectionQueuesMonitored) | **Get** /api/v2/signals/anomalydetection/queues/monitored | Get the list of queues currently enabled for anomaly detection monitoring |
| [**GetSignalsAnomalydetectionSettings**](#GetSignalsAnomalydetectionSettings) | **Get** /api/v2/signals/anomalydetection/settings | Get organization specific anomaly settings |
| [**PatchSignalsAnomalydetectionQueueAnomaly**](#PatchSignalsAnomalydetectionQueueAnomaly) | **Patch** /api/v2/signals/anomalydetection/queue/anomalies/{anomalyId} | Update a queue anomaly by ID |
| [**PatchSignalsAnomalydetectionQueuesMonitored**](#PatchSignalsAnomalydetectionQueuesMonitored) | **Patch** /api/v2/signals/anomalydetection/queues/monitored | Add or remove queues from anomaly detection monitoring |
| [**PostSignalsAnomalydetectionQueueAnomaliesExportsJobs**](#PostSignalsAnomalydetectionQueueAnomaliesExportsJobs) | **Post** /api/v2/signals/anomalydetection/queue/anomalies/exports/jobs | Create a queue anomaly export job |
| [**PostSignalsAnomalydetectionQueueAnomaliesQuery**](#PostSignalsAnomalydetectionQueueAnomaliesQuery) | **Post** /api/v2/signals/anomalydetection/queue/anomalies/query | Query for queue anomalies |
| [**PostSignalsAnomalydetectionQueueAnomaliesSummary**](#PostSignalsAnomalydetectionQueueAnomaliesSummary) | **Post** /api/v2/signals/anomalydetection/queue/anomalies/summary | Get summary of queue anomalies |
| [**PutSignalsAnomalydetectionSettings**](#PutSignalsAnomalydetectionSettings) | **Put** /api/v2/signals/anomalydetection/settings | Update organization specific anomaly settings |



## GetSignalsAnomalydetectionQueueAnalysis

> [**AnomalyDetectionQueueAnalysisResponse**](AnomalyDetectionQueueAnalysisResponse) GetSignalsAnomalydetectionQueueAnalysis (string queueId, List<string> metrics = null, List<string> mediaTypes = null, string startTime = null, string endTime = null)


Get forecasted bounds and analysis for the specified queue

Requires ANY permissions: 

* signals:queueAnalysis:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetSignalsAnomalydetectionQueueAnalysisExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();
            var queueId = queueId_example;  // string | The ID of the queue for which to retrieve anomaly analysis
            var metrics = new List<string>(); // List<string> | The metrics by which to filter the analysis. When not specified, returns all metrics (optional) 
            var mediaTypes = new List<string>(); // List<string> | The media types by which to filter the analysis. When not specified, returns analysis for Email, Message, and Voice (optional) 
            var startTime = startTime_example;  // string | The start of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours before the most recent UTC midnight (optional) 
            var endTime = endTime_example;  // string | The end of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours after the most recent UTC midnight (optional) 

            try
            { 
                // Get forecasted bounds and analysis for the specified queue
                AnomalyDetectionQueueAnalysisResponse result = apiInstance.GetSignalsAnomalydetectionQueueAnalysis(queueId, metrics, mediaTypes, startTime, endTime);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.GetSignalsAnomalydetectionQueueAnalysis: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **queueId** | **string**| The ID of the queue for which to retrieve anomaly analysis |  |
| **metrics** | [**List<string>**](string)| The metrics by which to filter the analysis. When not specified, returns all metrics | [optional] <br />**Values**: nOffered, tTalkCompleteAverage, oAnsweredPercent, oAbandonPercent, oServiceLevel, tAnsweredMax, tAnsweredAverage, tAcwAverage, tHeldCompleteAverage, tHandleMax, tHandleAverage, nHandled, nTransferred |
| **mediaTypes** | [**List<string>**](string)| The media types by which to filter the analysis. When not specified, returns analysis for Email, Message, and Voice | [optional] <br />**Values**: Email, Message, Voice |
| **startTime** | **string**| The start of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours before the most recent UTC midnight | [optional]  |
| **endTime** | **string**| The end of the time range for the analysis, in ISO-8601 format. If not specified, defaults to 48 hours after the most recent UTC midnight | [optional]  |

### Return type

[**AnomalyDetectionQueueAnalysisResponse**](AnomalyDetectionQueueAnalysisResponse)


## GetSignalsAnomalydetectionQueueAnomaliesExportsJob

> [**QueueAnomalyExportJob**](QueueAnomalyExportJob) GetSignalsAnomalydetectionQueueAnomaliesExportsJob (string jobId)


Get status of the queue anomaly export job

Requires ANY permissions: 

* signals:queueAnomalyExportJob:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetSignalsAnomalydetectionQueueAnomaliesExportsJobExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();
            var jobId = jobId_example;  // string | The ID of the anomaly export job

            try
            { 
                // Get status of the queue anomaly export job
                QueueAnomalyExportJob result = apiInstance.GetSignalsAnomalydetectionQueueAnomaliesExportsJob(jobId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.GetSignalsAnomalydetectionQueueAnomaliesExportsJob: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **jobId** | **string**| The ID of the anomaly export job |  |

### Return type

[**QueueAnomalyExportJob**](QueueAnomalyExportJob)


## GetSignalsAnomalydetectionQueueAnomaly

> [**QueueAnomalyResponse**](QueueAnomalyResponse) GetSignalsAnomalydetectionQueueAnomaly (string anomalyId)


Get a queue anomaly by ID

Requires ANY permissions: 

* signals:queueAnomaly:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetSignalsAnomalydetectionQueueAnomalyExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();
            var anomalyId = anomalyId_example;  // string | The ID of the queue anomaly

            try
            { 
                // Get a queue anomaly by ID
                QueueAnomalyResponse result = apiInstance.GetSignalsAnomalydetectionQueueAnomaly(anomalyId);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.GetSignalsAnomalydetectionQueueAnomaly: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **anomalyId** | **string**| The ID of the queue anomaly |  |

### Return type

[**QueueAnomalyResponse**](QueueAnomalyResponse)


## GetSignalsAnomalydetectionQueuesAvailable

> [**AnomalyDetectionAvailableQueueListing**](AnomalyDetectionAvailableQueueListing) GetSignalsAnomalydetectionQueuesAvailable (int? pageNumber = null, int? pageSize = null)


Get queues available for anomaly detection monitoring

Requires ANY permissions: 

* signals:anomalyDetectionAvailableQueues:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetSignalsAnomalydetectionQueuesAvailableExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();
            var pageNumber = 56;  // int? | Page number (optional)  (default to 1)
            var pageSize = 56;  // int? | Page size. Max is 1000. (optional)  (default to 50)

            try
            { 
                // Get queues available for anomaly detection monitoring
                AnomalyDetectionAvailableQueueListing result = apiInstance.GetSignalsAnomalydetectionQueuesAvailable(pageNumber, pageSize);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.GetSignalsAnomalydetectionQueuesAvailable: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **pageNumber** | **int?**| Page number | [optional] [default to 1] |
| **pageSize** | **int?**| Page size. Max is 1000. | [optional] [default to 50] |

### Return type

[**AnomalyDetectionAvailableQueueListing**](AnomalyDetectionAvailableQueueListing)


## GetSignalsAnomalydetectionQueuesMonitored

> [**AnomalyDetectionMonitoredQueueListing**](AnomalyDetectionMonitoredQueueListing) GetSignalsAnomalydetectionQueuesMonitored ()


Get the list of queues currently enabled for anomaly detection monitoring

Requires ANY permissions: 

* signals:anomalyDetectionMonitoredQueues:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetSignalsAnomalydetectionQueuesMonitoredExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();

            try
            { 
                // Get the list of queues currently enabled for anomaly detection monitoring
                AnomalyDetectionMonitoredQueueListing result = apiInstance.GetSignalsAnomalydetectionQueuesMonitored();
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.GetSignalsAnomalydetectionQueuesMonitored: " + e.Message );
            }
        }
    }
}
```

### Parameters
This endpoint does require any parameters.

### Return type

[**AnomalyDetectionMonitoredQueueListing**](AnomalyDetectionMonitoredQueueListing)


## GetSignalsAnomalydetectionSettings

> [**AnomalyDetectionSettingsResponse**](AnomalyDetectionSettingsResponse) GetSignalsAnomalydetectionSettings ()


Get organization specific anomaly settings

Requires ANY permissions: 

* signals:anomalyDetectionSettings:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class GetSignalsAnomalydetectionSettingsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();

            try
            { 
                // Get organization specific anomaly settings
                AnomalyDetectionSettingsResponse result = apiInstance.GetSignalsAnomalydetectionSettings();
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.GetSignalsAnomalydetectionSettings: " + e.Message );
            }
        }
    }
}
```

### Parameters
This endpoint does require any parameters.

### Return type

[**AnomalyDetectionSettingsResponse**](AnomalyDetectionSettingsResponse)


## PatchSignalsAnomalydetectionQueueAnomaly

> [**QueueAnomalyResponse**](QueueAnomalyResponse) PatchSignalsAnomalydetectionQueueAnomaly (string anomalyId, QueueAnomalyUpdateRequest body)


Update a queue anomaly by ID

Requires ANY permissions: 

* signals:queueAnomaly:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchSignalsAnomalydetectionQueueAnomalyExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();
            var anomalyId = anomalyId_example;  // string | The ID of the queue anomaly
            var body = new QueueAnomalyUpdateRequest(); // QueueAnomalyUpdateRequest | body

            try
            { 
                // Update a queue anomaly by ID
                QueueAnomalyResponse result = apiInstance.PatchSignalsAnomalydetectionQueueAnomaly(anomalyId, body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.PatchSignalsAnomalydetectionQueueAnomaly: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **anomalyId** | **string**| The ID of the queue anomaly |  |
| **body** | [**QueueAnomalyUpdateRequest**](QueueAnomalyUpdateRequest)| body |  |

### Return type

[**QueueAnomalyResponse**](QueueAnomalyResponse)


## PatchSignalsAnomalydetectionQueuesMonitored

> [**AnomalyDetectionMonitoredQueueListing**](AnomalyDetectionMonitoredQueueListing) PatchSignalsAnomalydetectionQueuesMonitored (AnomalyDetectionMonitoredQueuesUpdateRequest body)


Add or remove queues from anomaly detection monitoring

Requires ANY permissions: 

* signals:anomalyDetectionMonitoredQueues:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PatchSignalsAnomalydetectionQueuesMonitoredExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();
            var body = new AnomalyDetectionMonitoredQueuesUpdateRequest(); // AnomalyDetectionMonitoredQueuesUpdateRequest | body

            try
            { 
                // Add or remove queues from anomaly detection monitoring
                AnomalyDetectionMonitoredQueueListing result = apiInstance.PatchSignalsAnomalydetectionQueuesMonitored(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.PatchSignalsAnomalydetectionQueuesMonitored: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**AnomalyDetectionMonitoredQueuesUpdateRequest**](AnomalyDetectionMonitoredQueuesUpdateRequest)| body |  |

### Return type

[**AnomalyDetectionMonitoredQueueListing**](AnomalyDetectionMonitoredQueueListing)


## PostSignalsAnomalydetectionQueueAnomaliesExportsJobs

> [**QueueAnomalyExportJob**](QueueAnomalyExportJob) PostSignalsAnomalydetectionQueueAnomaliesExportsJobs (AnomalyFilterRequest body)


Create a queue anomaly export job

Requires ANY permissions: 

* signals:queueAnomalyExportJob:add

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostSignalsAnomalydetectionQueueAnomaliesExportsJobsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();
            var body = new AnomalyFilterRequest(); // AnomalyFilterRequest | body

            try
            { 
                // Create a queue anomaly export job
                QueueAnomalyExportJob result = apiInstance.PostSignalsAnomalydetectionQueueAnomaliesExportsJobs(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.PostSignalsAnomalydetectionQueueAnomaliesExportsJobs: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**AnomalyFilterRequest**](AnomalyFilterRequest)| body |  |

### Return type

[**QueueAnomalyExportJob**](QueueAnomalyExportJob)


## PostSignalsAnomalydetectionQueueAnomaliesQuery

> [**QueueAnomalyQueryListing**](QueueAnomalyQueryListing) PostSignalsAnomalydetectionQueueAnomaliesQuery (AnomalyQueryRequest body)


Query for queue anomalies

Requires ANY permissions: 

* signals:queueAnomalyQuery:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostSignalsAnomalydetectionQueueAnomaliesQueryExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();
            var body = new AnomalyQueryRequest(); // AnomalyQueryRequest | body

            try
            { 
                // Query for queue anomalies
                QueueAnomalyQueryListing result = apiInstance.PostSignalsAnomalydetectionQueueAnomaliesQuery(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.PostSignalsAnomalydetectionQueueAnomaliesQuery: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**AnomalyQueryRequest**](AnomalyQueryRequest)| body |  |

### Return type

[**QueueAnomalyQueryListing**](QueueAnomalyQueryListing)


## PostSignalsAnomalydetectionQueueAnomaliesSummary

> [**AnomalySummaryResponse**](AnomalySummaryResponse) PostSignalsAnomalydetectionQueueAnomaliesSummary (AnomalySummaryRequest body)


Get summary of queue anomalies

Requires ANY permissions: 

* signals:queueAnomalySummary:view

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PostSignalsAnomalydetectionQueueAnomaliesSummaryExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();
            var body = new AnomalySummaryRequest(); // AnomalySummaryRequest | body

            try
            { 
                // Get summary of queue anomalies
                AnomalySummaryResponse result = apiInstance.PostSignalsAnomalydetectionQueueAnomaliesSummary(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.PostSignalsAnomalydetectionQueueAnomaliesSummary: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**AnomalySummaryRequest**](AnomalySummaryRequest)| body |  |

### Return type

[**AnomalySummaryResponse**](AnomalySummaryResponse)


## PutSignalsAnomalydetectionSettings

> [**AnomalyDetectionSettingsResponse**](AnomalyDetectionSettingsResponse) PutSignalsAnomalydetectionSettings (AnomalyDetectionSettingsRequest body)


Update organization specific anomaly settings

Requires ANY permissions: 

* signals:anomalyDetectionSettings:edit

### Example
```{"language":"csharp"}
using System;
using System.Diagnostics;
using PureCloudPlatform.Client.V2.Api;
using PureCloudPlatform.Client.V2.Client;
using PureCloudPlatform.Client.V2.Model;

namespace Example
{
    public class PutSignalsAnomalydetectionSettingsExample
    {
        public void main()
        { 
            // Configure OAuth2 access token for authorization: PureCloud OAuth
            // The following example is using the Authorization Code Grant
            var accessTokenInfo = Configuration.Default.ApiClient.PostToken("18a4c365-7ea3-4f0g-9fb7-884fb4d2e9c6",
                "M7FfdYQyL5TA6BdbEZ8M9-Wx4uZai1rNQ7jcuFdcJJo",
                "http://redirecturi.com/",
                "6Zxcb0oASMBI55wQJ6bVmOmO57k8CxXBKgzDKtYXbtk");

            var apiInstance = new AnomalyDetectionApi();
            var body = new AnomalyDetectionSettingsRequest(); // AnomalyDetectionSettingsRequest | body

            try
            { 
                // Update organization specific anomaly settings
                AnomalyDetectionSettingsResponse result = apiInstance.PutSignalsAnomalydetectionSettings(body);
                Debug.WriteLine(result);
            }
            catch (Exception e)
            {
                Debug.Print("Exception when calling AnomalyDetectionApi.PutSignalsAnomalydetectionSettings: " + e.Message );
            }
        }
    }
}
```

### Parameters


|Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **body** | [**AnomalyDetectionSettingsRequest**](AnomalyDetectionSettingsRequest)| body |  |

### Return type

[**AnomalyDetectionSettingsResponse**](AnomalyDetectionSettingsResponse)


_PureCloudPlatform.Client.V2 278.1.0_
