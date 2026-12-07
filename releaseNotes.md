Platform API version: 11073




# Major Changes (40 changes)

**/api/v2/journey/outcomes/{outcomeId}** (1 change)

* Path /api/v2/journey/outcomes/{outcomeId} was removed

**/api/v2/journey/outcomes** (1 change)

* Path /api/v2/journey/outcomes was removed

**GET /api/v2/quality/forms/evaluations** (1 change)

* Parameter evaluationFormType was added

**GET /api/v2/quality/publishedforms/evaluations/divisionviews** (1 change)

* Parameter evaluationFormType was added

**GET /api/v2/quality/publishedforms/evaluations** (1 change)

* Parameter evaluationFormType was added

**GET /api/v2/quality/forms** (1 change)

* Parameter evaluationFormType was added

**GET /api/v2/quality/publishedforms** (1 change)

* Parameter evaluationFormType was added

**GET /api/v2/billing/contracts/{contractId}** (1 change)

* Parameter includeAiSubItemCharges was added

**CopilotSentimentSettings** (1 change)

* Model CopilotSentimentSettings was removed

**OutcomePercentileCondition** (1 change)

* Model OutcomePercentileCondition was removed

**OutcomeProbabilityCondition** (1 change)

* Model OutcomeProbabilityCondition was removed

**OutcomeQuantileCondition** (1 change)

* Model OutcomeQuantileCondition was removed

**AssociatedValueField** (1 change)

* Model AssociatedValueField was removed

**Outcome** (1 change)

* Model Outcome was removed

**PatchAssociatedValueField** (1 change)

* Model PatchAssociatedValueField was removed

**PatchOutcome** (1 change)

* Model PatchOutcome was removed

**OutcomeRequest** (1 change)

* Model OutcomeRequest was removed

**OutcomeListing** (1 change)

* Model OutcomeListing was removed

**JourneyAggregationQuery** (1 change)

* Enum value nJourneyOutcomesAchieved was removed from property metrics

**JourneyAggregationSort** (1 change)

* Enum value nJourneyOutcomesAchieved was removed from property name

**JourneyAggregationView** (1 change)

* Enum value nJourneyOutcomesAchieved was removed from property target

**JourneyAsyncAggregationQuery** (1 change)

* Enum value nJourneyOutcomesAchieved was removed from property metrics

**ActionMap** (3 changes)

* Property triggerWithOutcomeProbabilityConditions was removed
* Property triggerWithOutcomePercentileConditions was removed
* Property triggerWithOutcomeQuantileConditions was removed

**PatchActionMap** (3 changes)

* Property triggerWithOutcomeProbabilityConditions was removed
* Property triggerWithOutcomePercentileConditions was removed
* Property triggerWithOutcomeQuantileConditions was removed

**WorkitemOnAttributeChangeCondition** (4 changes)

* Enum value queueId was removed from property attribute
* Enum value assigneeId was removed from property attribute
* Enum value languageId was removed from property attribute
* Enum value externalTag was removed from property attribute

**WorkitemOnAttributeChangeConditionUpdate** (4 changes)

* Enum value queueId was removed from property attribute
* Enum value assigneeId was removed from property attribute
* Enum value languageId was removed from property attribute
* Enum value externalTag was removed from property attribute

**BillingCharge** (4 changes)

* Property fairuseAllocation was removed
* Property fairuseAmount was removed
* Property convertedTokenCount was removed
* Property tokenConversionRate was removed


# Minor Changes (380 changes)

**/api/v2/authorization/customattributes/itemtypes/{itemType}** (4 changes)

* Path was added
* Operation GET was added
* Operation POST was added
* Operation DELETE was added

**/api/v2/analytics/agenticvirtualagents/aggregates/jobs** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/analytics/agenticvirtualagents/aggregates/jobs/{jobId}** (3 changes)

* Path was added
* Operation GET was added
* Operation DELETE was added

**/api/v2/analytics/agenticvirtualagents/aggregates/jobs/{jobId}/results** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/analytics/agenticvirtualagents/aggregates/query** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/analytics/kpiattributions/aggregates/query** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/analytics/kpiattributions/aggregates/jobs/{jobId}/results** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/analytics/kpiattributions/aggregates/jobs** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/analytics/kpiattributions/aggregates/jobs/{jobId}** (3 changes)

* Path was added
* Operation GET was added
* Operation DELETE was added

**/api/v2/signals/anomalydetection/queues/{queueId}/analysis** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/signals/anomalydetection/queues/monitored** (3 changes)

* Path was added
* Operation GET was added
* Operation PATCH was added

**/api/v2/signals/anomalydetection/queues/available** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/signals/anomalydetection/settings** (3 changes)

* Path was added
* Operation GET was added
* Operation PUT was added

**/api/v2/signals/anomalydetection/queue/anomalies/{anomalyId}** (3 changes)

* Path was added
* Operation GET was added
* Operation PATCH was added

**/api/v2/signals/anomalydetection/queue/anomalies/query** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/signals/anomalydetection/queue/anomalies/summary** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/signals/anomalydetection/queue/anomalies/exports/jobs** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/signals/anomalydetection/queue/anomalies/exports/jobs/{jobId}** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/authorization/subjects/{subjectId}/divisions/query** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/billing/vendorusage/organizations/{organizationId}** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/casemanagement/cases/{caseId}/stages/{stageId}** (1 change)

* Operation patch was added. Summary: Update the attributes of a Stage.

**/api/v2/conversations/emails/{conversationId}/draft** (4 changes)

* Path was added
* Operation POST was added
* Operation DELETE was added
* Operation PATCH was added

**/api/v2/conversations/emails/{conversationId}/summaries** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/conversations/{conversationId}/summaries/{summaryId}** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/conversations/emails/summaries/preview** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/conversations/all/summaries/settings** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/conversations/emails/summaries/settings** (3 changes)

* Path was added
* Operation GET was added
* Operation POST was added

**/api/v2/conversations/emails/summaries/settings/{summarySettingId}** (4 changes)

* Path was added
* Operation GET was added
* Operation PUT was added
* Operation DELETE was added

**/api/v2/outbound/contactlists/{contactListId}/contacts/search/counts** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/outbound/diagnostics/campaigns/currentstate/bulk** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/outbound/diagnostics/campaigns/{campaignId}/currentstate** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/guides/transcripts/discovery** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/guides/transcripts/discovery/{snapshotId}** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/guides/transcripts/snapshots/{snapshotId}/generate** (3 changes)

* Path was added
* Operation GET was added
* Operation POST was added

**/api/v2/journey/views/effort/scores** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/recording/snippets/settings** (3 changes)

* Path was added
* Operation GET was added
* Operation PUT was added

**/api/v2/architect/capabilities** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/workforcemanagement/timeoffrequests/evaluate/jobs/{jobId}** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/workforcemanagement/timeoffrequests/evaluate/jobs/{jobId}/status** (2 changes)

* Path was added
* Operation PATCH was added

**/api/v2/workforcemanagement/managementunits/{managementUnitId}/timeoffrequests/evaluate/jobs** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/users/me/trustors** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/flows/businessprocess/executions/{flowExecutionId}** (2 changes)

* Path was added
* Operation GET was added

**/api/v2/flows/businessprocess/executions** (2 changes)

* Path was added
* Operation POST was added

**/api/v2/taskmanagement/workitems/{workitemId}/accessattributes** (2 changes)

* Path was added
* Operation PUT was added

**AuthzDefaultSearchResponse** (1 change)

* Model was added

**AuthzDefaultSearchRequest** (1 change)

* Model was added

**TokenInfo** (1 change)

* Optional property amr was added

**Limit** (2 changes)

* Enum value ai.inference was added to property namespace
* Enum value video was added to property namespace

**AgenticVirtualAgentBuiltinInputInstruction** (1 change)

* Model was added

**AgenticVirtualAgentTypeDefinition** (1 change)

* Enum value McpError was added to property type

**AnalyticsAgentStateAgentResponse** (2 changes)

* Optional property workitemCount was added
* Optional property workitems was added

**AgentStateQueryRequest** (3 changes)

* Optional property workitemFilter was added
* Optional property workitemOrderBy was added
* Optional property workitemOrder was added

**AnalyticsAgentStateCountsResponse** (2 changes)

* Optional property workitemStatusCategoryCounts was added
* Optional property workitemAssignmentStateCounts was added

**AgentStateCountsRequest** (1 change)

* Optional property workitemFilter was added

**AgenticVirtualAgentAggregateQueryClause** (1 change)

* Model was added

**AgenticVirtualAgentAggregateQueryFilter** (1 change)

* Model was added

**AgenticVirtualAgentAggregateQueryPredicate** (1 change)

* Model was added

**AgenticVirtualAgentAggregationSort** (1 change)

* Model was added

**AgenticVirtualAgentAggregationView** (1 change)

* Model was added

**AgenticVirtualAgentAsyncAggregationQuery** (1 change)

* Model was added

**AgenticVirtualAgentAggregateDataContainer** (1 change)

* Model was added

**AgenticVirtualAgentAsyncAggregateQueryResponse** (1 change)

* Model was added

**AgenticVirtualAgentAggregateQueryResponse** (1 change)

* Model was added

**AgenticVirtualAgentAggregationQuery** (1 change)

* Model was added

**KpiAttributionAggregateDataContainer** (1 change)

* Model was added

**KpiAttributionAggregateQueryResponse** (1 change)

* Model was added

**KpiAttributionAggregateQueryClause** (1 change)

* Model was added

**KpiAttributionAggregateQueryFilter** (1 change)

* Model was added

**KpiAttributionAggregateQueryPredicate** (1 change)

* Model was added

**KpiAttributionAggregationQuery** (1 change)

* Model was added

**KpiAttributionAggregationSort** (1 change)

* Model was added

**KpiAttributionAggregationView** (1 change)

* Model was added

**KpiAttributionAsyncAggregateQueryResponse** (1 change)

* Model was added

**KpiAttributionAsyncAggregationQuery** (1 change)

* Model was added

**SummaryAggregateQueryPredicate** (1 change)

* Enum value wrapupCodesEnabled was added to property dimension

**SummaryAggregationQuery** (1 change)

* Enum value wrapupCodesEnabled was added to property groupBy

**SummaryAsyncAggregationQuery** (1 change)

* Enum value wrapupCodesEnabled was added to property groupBy

**ReportingTurnA2AMetadata** (1 change)

* Model was added

**ReportingTurnRepetitionCheckEvent** (1 change)

* Model was added

**TextBotUserAgent** (1 change)

* Enum value LinkedIn was added to property name

**AnomalyDetectionQueueAnalysis** (1 change)

* Model was added

**AnomalyDetectionQueueAnalysisResponse** (1 change)

* Model was added

**AnomalyDetectionTimeIntervalData** (1 change)

* Model was added

**AnomalyDetectionMonitoredQueue** (1 change)

* Model was added

**AnomalyDetectionMonitoredQueueListing** (1 change)

* Model was added

**AnomalyDetectionMonitoredQueuesUpdateRequest** (1 change)

* Model was added

**AnomalyDetectionMonitoringQueueOperation** (1 change)

* Model was added

**AnomalyDetectionAvailableQueue** (1 change)

* Model was added

**AnomalyDetectionAvailableQueueListing** (1 change)

* Model was added

**AnomalyDetectionSettingsResponse** (1 change)

* Model was added

**AnomalyDetectionSettingsRequest** (1 change)

* Model was added

**AnomalyConsensusAnalysis** (1 change)

* Model was added

**QueueAnomalyResponse** (1 change)

* Model was added

**QueueAnomalyUpdateRequest** (1 change)

* Model was added

**QueueAnomalyQueryListing** (1 change)

* Model was added

**AnomalyQueryClause** (1 change)

* Model was added

**AnomalyQueryFilters** (1 change)

* Model was added

**AnomalyQueryPredicate** (1 change)

* Model was added

**AnomalyQueryRequest** (1 change)

* Model was added

**AnomalySummary** (1 change)

* Model was added

**AnomalySummaryResponse** (1 change)

* Model was added

**AnomalySummaryRequest** (1 change)

* Model was added

**AnomalySummarySettings** (1 change)

* Model was added

**QueueAnomalyExport** (1 change)

* Model was added

**QueueAnomalyExportJob** (1 change)

* Model was added

**QueueAnomalyExportJobTemplate** (1 change)

* Model was added

**AnomalyFilterRequest** (1 change)

* Model was added

**DomainUserDivisionsResult** (1 change)

* Model was added

**DomainUserDivisionsResultListing** (1 change)

* Model was added

**CallbackMediaSettings** (2 changes)

* Optional property enableAgentReservation was added
* Optional property maxCallbackDelayHours was added

**OperatingScheduleGroup** (1 change)

* Model was added

**VideoMediaSettings** (1 change)

* Model was added

**MeteredAppUsageCreate** (1 change)

* Model was added

**CaseQueryJobCreate** (2 changes)

* Enum value dateDuePlanned was added to property attributes
* Enum value dateDuePlannedDeviationSeconds was added to property attributes

**CaseQueryJobSort** (2 changes)

* Enum value dateDuePlanned was added to property name
* Enum value dateDuePlannedDeviationSeconds was added to property name

**EvaluationForm** (1 change)

* Optional property evaluationFormType was added

**MeteredAssignmentByAgent** (3 changes)

* Optional property percentage was added
* Optional property minimum was added
* Optional property agentConnectedTimeCriteria was added

**AchievedOutcome** (1 change)

* selfUri is no longer readonly

**AutomatedAnswer** (2 changes)

* Optional property answerId was added
* Optional property type was added

**ConversationMessageMetadataContent** (1 change)

* Enum value Survey was added to property contentType

**Evaluation** (1 change)

* Optional property systemSubmitted was added

**EvaluationQuestionScore** (1 change)

* Optional property automatedAnswer was added

**ActivationTrigger** (2 changes)

* Enum value ConversationTransfer was added to property triggerType
* Enum value ConsultJoin was added to property triggerType

**ChecklistActivationPayload** (2 changes)

* Enum value ConversationTransfer was added to property activationTriggerType
* Enum value ConsultJoin was added to property activationTriggerType

**TransferRequest** (1 change)

* Optional property agentIndicatedAddress was added

**CreateCallRequest** (1 change)

* Optional property agentIndicatedAddress was added

**ConsultTransfer** (1 change)

* Optional property agentIndicatedAddress was added

**ConsultTransferToAddress** (1 change)

* Optional property agentIndicatedAddress was added

**ConsultTransferToAgent** (1 change)

* Optional property agentIndicatedAddress was added

**ConsultTransferToExternal** (1 change)

* Optional property agentIndicatedAddress was added

**ConsultTransferToExternalContact** (1 change)

* Optional property agentIndicatedAddress was added

**CreateCallbackResponse** (1 change)

* Optional property scheduleEvaluationResult was added

**PatchCallbackResponse** (1 change)

* Optional property scheduleEvaluationResult was added

**EmailMessage** (1 change)

* Optional property overrideHeaders was added

**PatchDraftRequest** (1 change)

* Model was added

**OnDemandEmailSummaryAcceptedResponse** (1 change)

* Model was added

**CreateDraftRequest** (1 change)

* Model was added

**ConversationContentSurvey** (1 change)

* Model was added

**ConversationMessageContent** (1 change)

* Enum value Survey was added to property contentType

**FacebookAppCredentials** (1 change)

* Optional property configurationId was added

**WhatsAppIntegration** (2 changes)

* Optional property phoneNumberId was added
* Optional property businessPortfolioId was added

**WhatsAppEmbeddedSignupIntegrationRequest** (4 changes)

* Optional property embeddedSignupTokenCode was added
* Optional property whatsAppBusinessAccountId was added
* Optional property phoneNumberId was added
* Optional property businessPortfolioId was added

**TransferToAddressRequest** (1 change)

* Optional property agentIndicatedAddress was added

**TransferToAgentRequest** (1 change)

* Optional property agentIndicatedAddress was added

**TransferToExternalRequest** (1 change)

* Optional property agentIndicatedAddress was added

**TransferToExternalContactRequest** (1 change)

* Optional property agentIndicatedAddress was added

**Suggestion** (1 change)

* Enum value Sentiment was added to property triggerType

**EmailSummaryCustomLabel** (1 change)

* Model was added

**EmailSummarySetting** (1 change)

* Model was added

**EmailSummarySettingParticipantLabels** (1 change)

* Model was added

**EmailSummarySettingWithTranscript** (1 change)

* Model was added

**SummarySettingsList** (1 change)

* Model was added

**SummarySettingsListItem** (1 change)

* Model was added

**EmailSummarySettingEntityListing** (1 change)

* Model was added

**ContactSearchCountResponse** (1 change)

* Model was added

**ContactSearchCountRequest** (1 change)

* Model was added

**CampaignDiagnosticCurrentState** (1 change)

* Model was added

**CampaignDiagnosticCurrentStateEntityListing** (1 change)

* Model was added

**CampaignDiagnosticUserParam** (1 change)

* Model was added

**CampaignDiagnosticValidationReport** (1 change)

* Model was added

**CampaignDiagnosticValidationReportItem** (1 change)

* Model was added

**CampaignDiagnosticCurrentStateBulkRetrieveBody** (1 change)

* Model was added

**DiscoveryResponse** (1 change)

* Model was added

**DiscoveryRequest** (1 change)

* Model was added

**GetDiscoveryResponse** (1 change)

* Model was added

**RfcMetadata** (1 change)

* Model was added

**GenerateEntryResponse** (1 change)

* Model was added

**GenerateEntryRequest** (1 change)

* Model was added

**GetGenerationResponse** (1 change)

* Model was added

**TestExecutionOperationResult** (1 change)

* Optional property durationMs was added

**TestExecutionResult** (1 change)

* Optional property durationMs was added

**OutcomeRef** (2 changes)

* id is no longer readonly
* selfUri is no longer readonly

**JourneyViewChartMetric** (1 change)

* Optional property isSecondaryAxis was added

**JourneyViewElementFilterPredicate** (1 change)

* Optional property arrayOperator was added

**EffortScoreBands** (1 change)

* Model was added

**EffortScoreChange** (1 change)

* Model was added

**EffortScoreContributors** (1 change)

* Model was added

**EffortScoreFlow** (1 change)

* Model was added

**EffortScoreResponse** (1 change)

* Model was added

**EffortScoreTopFlows** (1 change)

* Model was added

**EffortScoreTopFlowsMeta** (1 change)

* Model was added

**EffortScoreTrends** (1 change)

* Model was added

**ApprovalNamespace** (2 changes)

* Enum value ai.inference was added to property namespace
* Enum value video was added to property namespace

**LimitChangeRequestDetails** (2 changes)

* Enum value ai.inference was added to property namespace
* Enum value video was added to property namespace

**StatusChange** (2 changes)

* Enum value ai.inference was added to property namespace
* Enum value video was added to property namespace

**IpAddressRange** (2 changes)

* Enum value mcp-integrations was added to property service
* Enum value a2a-integrations was added to property service

**AgentScoringRuleActions** (1 change)

* Model was added

**AgentScoringRuleCreateEvaluationAction** (1 change)

* Model was added

**AgentScoringRulePublishEventAction** (1 change)

* Model was added

**EvaluationFormResponse** (1 change)

* Optional property evaluationFormType was added

**EvaluationResponse** (1 change)

* Optional property systemSubmitted was added

**EvaluationFormSearchResponse** (1 change)

* Optional property evaluationFormType was added

**EvaluationSearchItemResponse** (1 change)

* Optional property systemSubmitted was added

**Recording** (1 change)

* Enum value Video was added to property mediaSubtype

**OrphanRecording** (1 change)

* Enum value Video was added to property mediaSubtype

**RecordingMetadata** (1 change)

* Enum value Video was added to property mediaSubtype

**SnippetRecordingSettings** (1 change)

* Model was added

**AlertSummary** (1 change)

* Optional property anomalyEvent was added

**AnomalyEventSummary** (1 change)

* Model was added

**GenericDataIngestionRuleResponse** (7 changes)

* Optional property nonOwnedAccount was added
* Optional property hashtags was added
* Optional property integrationId was added
* Optional property searchTerms was added
* Optional property messageTypes was added
* Optional property pageId was added
* Optional property externalSource was added

**SentimentData** (5 changes)

* Optional property sentiments was added
* Optional property score was added
* Optional property trend was added
* Optional property trendClass was added
* Optional property mediaType was added

**SentimentItem** (1 change)

* Model was added

**SentimentItemDuration** (1 change)

* Model was added

**SentimentItemOffset** (1 change)

* Model was added

**TestTopicPhraseJobs** (2 changes)

* Optional property processedTranscriptsCount was added
* Optional property matchedTranscriptsCount was added

**PostTextRequest** (1 change)

* Enum value LinkedIn was added to property messagingPlatformType

**CapabilitiesIntentDetectionSettings** (1 change)

* Model was added

**CapabilitiesNluSettings** (1 change)

* Model was added

**CapabilitiesNluSupport** (1 change)

* Model was added

**CapabilitiesNluSupportedLanguage** (1 change)

* Model was added

**Capabilities** (1 change)

* Model was added

**CapabilitiesAction** (1 change)

* Model was added

**CapabilitiesActionLimitInfo** (1 change)

* Model was added

**CapabilitiesAvailability** (1 change)

* Model was added

**CapabilitiesCategoryInfo** (1 change)

* Model was added

**CapabilitiesCopilot** (1 change)

* Model was added

**CapabilitiesDataType** (1 change)

* Model was added

**CapabilitiesDataTypeCharacteristicModel** (1 change)

* Model was added

**CapabilitiesDataTypeCharacteristicsModel** (1 change)

* Model was added

**CapabilitiesDataTypeDirectionByObject** (1 change)

* Model was added

**CapabilitiesDataTypeFacetsLimit** (1 change)

* Model was added

**CapabilitiesDataTypeFacetsModel** (1 change)

* Model was added

**CapabilitiesDataTypeInputOutputInfo** (1 change)

* Model was added

**CapabilitiesDataTypeProperty** (1 change)

* Model was added

**CapabilitiesDependencyType** (1 change)

* Model was added

**CapabilitiesFeatureSupport** (1 change)

* Model was added

**CapabilitiesFlowComponent** (1 change)

* Model was added

**CapabilitiesFlowType** (1 change)

* Model was added

**CapabilitiesFlowTypeLanguageSupport** (1 change)

* Model was added

**CapabilitiesFlowTypeLimitInfo** (1 change)

* Model was added

**CapabilitiesFlowTypeUserVariableLimits** (1 change)

* Model was added

**CapabilitiesFlowTypesAvailability** (1 change)

* Model was added

**CapabilitiesFuncOpOverloadIdModel** (1 change)

* Model was added

**CapabilitiesFunction** (1 change)

* Model was added

**CapabilitiesGrammarsSupport** (1 change)

* Model was added

**CapabilitiesKnowledgeBase** (1 change)

* Model was added

**CapabilitiesLanguage** (1 change)

* Model was added

**CapabilitiesLanguageContextsModel** (1 change)

* Model was added

**CapabilitiesLanguageFeatures** (1 change)

* Model was added

**CapabilitiesLanguageTTS** (1 change)

* Model was added

**CapabilitiesLanguageTTSEngine** (1 change)

* Model was added

**CapabilitiesLanguageTTSEngineVoice** (1 change)

* Model was added

**CapabilitiesLimitCondition** (1 change)

* Model was added

**CapabilitiesLimitValue** (1 change)

* Model was added

**CapabilitiesNavigatorSupport** (1 change)

* Model was added

**CapabilitiesOrganization** (1 change)

* Model was added

**CapabilitiesSTTConfiguration** (1 change)

* Model was added

**CapabilitiesSTTEngine** (1 change)

* Model was added

**CapabilitiesSTTLanguageOverride** (1 change)

* Model was added

**CapabilitiesSTTSettings** (1 change)

* Model was added

**CapabilitiesTTSConfiguration** (1 change)

* Model was added

**CapabilitiesTTSEngine** (1 change)

* Model was added

**CapabilitiesTTSVoice** (1 change)

* Model was added

**CapabilitiesUnavailableReason** (1 change)

* Model was added

**CapabilitiesWorkitemEvent** (1 change)

* Model was added

**CapabilitiesWorkitemsSupport** (1 change)

* Model was added

**Dependency** (1 change)

* Enum value EXTERNALMCPTOOL was added to property type

**DependencyObject** (1 change)

* Enum value EXTERNALMCPTOOL was added to property type

**LocalizedLabels** (2 changes)

* Enum value VideoRecordingConsentDisclaimer was added to property key
* Enum value VideoRecordingConsentAcceptance was added to property key

**NotificationsSettings** (1 change)

* Optional property icon was added

**VideoRecordingSettings** (1 change)

* Model was added

**VideoSettings** (1 change)

* Optional property recording was added

**EvaluateTimeOffResponse** (1 change)

* Model was added

**TimeOffRequestBulkEvaluateResult** (1 change)

* Model was added

**TimeOffRequestBulkEvaluateTemplateItem** (1 change)

* Model was added

**EvaluateTimeOffJobReference** (1 change)

* Model was added

**EvaluateTimeOffJobResponse** (1 change)

* Model was added

**UpdateEvaluateTimeOffJobStatus** (1 change)

* Model was added

**EvaluateTimeOffAutoApproval** (1 change)

* Model was added

**EvaluateTimeOffRequest** (1 change)

* Model was added

**WorkitemParkDetail** (1 change)

* Model was added

**ParkedSettings** (1 change)

* Model was added

**WorkitemsAttributeChangeExternalContactDivisionAccess** (1 change)

* Model was added

**WorkitemsAttributeChangeParkedSettings** (1 change)

* Model was added

**BillingCharge** (2 changes)

* Optional property freeAllocationQuantity was added
* Optional property fairUseAllocationQuantity was added

**BillingProduct** (4 changes)

* Optional property category was added
* Optional property capability was added
* Optional property platform was added
* Optional property family was added

**BillingContract** (1 change)

* Optional property billingFrequency was added

**BillingPlanItem** (1 change)

* Optional property dateFreeUntil was added

**BillingContractSummary** (1 change)

* Optional property billingFrequency was added

**StageUpdate** (1 change)

* Model was added

**IncomingMessageRequest** (1 change)

* Enum value LinkedIn was added to property messagingPlatformType

**BusinessProcessFlowExecution** (1 change)

* Model was added

**BusinessProcessFlowLaunchResponse** (1 change)

* Model was added

**BusinessProcessFlowLaunchRequest** (1 change)

* Model was added

**WorkitemAccessAttributesUpdate** (1 change)

* Model was added


# Point Changes (5 changes)

**GET /api/v2/journey/segments** (1 change)

* Description was changed for parameter sortBy

**GET /api/v2/billing/contracts** (2 changes)

* Description was changed for parameter dateStart
* Description was changed for parameter dateEnd

**GET /api/v2/billing/contracts/invoices** (2 changes)

* Description was changed for parameter dateStart
* Description was changed for parameter dateEnd
