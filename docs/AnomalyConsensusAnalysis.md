# AnomalyConsensusAnalysis

## ININ.PureCloudApi.Model.AnomalyConsensusAnalysis


## Properties

|Name | Type | Description | Notes|
|------------ | ------------- | ------------- | -------------|
| **ConsensusType** | **string** | The name of the anomaly detection algorithm used for this analysis | |
| **Anomalous** | **bool?** | True if this method determined the detected value to be anomalous | |
| **LowerBound** | **double?** | The lower bound of the normal range for this method. Populated when consensusType is Chronos or ZScore | [optional] |
| **UpperBound** | **double?** | The upper bound of the normal range for this method. Populated when consensusType is Chronos or ZScore | [optional] |
| **ExpectedValue** | **double?** | The expected value according to this method. Populated when consensusType is Chronos or ZScore | [optional] |
| **Deviation** | **double?** | Percentage value of the deviation from the expected value. Not specified when the expected value is 0 | [optional] |



_PureCloudPlatform.Client.V2 278.1.0_
