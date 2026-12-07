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
    public interface ICaseManagementApi : IApiAccessor
    {
        #region Synchronous Operations

        /// <summary>
        /// Delete a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>Object</returns>
        
        Object DeleteCasemanagementCase (string caseId);

        /// <summary>
        /// Delete a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>ApiResponse of Object</returns>
        
        ApiResponse<Object> DeleteCasemanagementCaseWithHttpInfo (string caseId);

        /// <summary>
        /// Delete my Comment.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Object</returns>
        
        Object DeleteCasemanagementCaseCommentsMeCommentId (string caseId, string commentId);

        /// <summary>
        /// Delete my Comment.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>ApiResponse of Object</returns>
        
        ApiResponse<Object> DeleteCasemanagementCaseCommentsMeCommentIdWithHttpInfo (string caseId, string commentId);

        /// <summary>
        /// Delete a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Object</returns>
        
        Object DeleteCasemanagementCaseplan (string caseplanId);

        /// <summary>
        /// Delete a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>ApiResponse of Object</returns>
        
        ApiResponse<Object> DeleteCasemanagementCaseplanWithHttpInfo (string caseplanId);

        /// <summary>
        /// Remove a data schema from a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <returns>Object</returns>
        
        Object DeleteCasemanagementCaseplanDataschema (string caseplanId, string schemaKeyName);

        /// <summary>
        /// Remove a data schema from a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <returns>ApiResponse of Object</returns>
        
        ApiResponse<Object> DeleteCasemanagementCaseplanDataschemaWithHttpInfo (string caseplanId, string schemaKeyName);

        /// <summary>
        /// Delete a Stageplan from a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <returns>Object</returns>
        
        Object DeleteCasemanagementCaseplanStageplan (string caseplanId, string stageplanId);

        /// <summary>
        /// Delete a Stageplan from a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <returns>ApiResponse of Object</returns>
        
        ApiResponse<Object> DeleteCasemanagementCaseplanStageplanWithHttpInfo (string caseplanId, string stageplanId);

        /// <summary>
        /// Get a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Case</returns>
        
        Case GetCasemanagementCase (string caseId, List<string> expands = null);

        /// <summary>
        /// Get a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>ApiResponse of Case</returns>
        
        ApiResponse<Case> GetCasemanagementCaseWithHttpInfo (string caseId, List<string> expands = null);

        /// <summary>
        /// Get a Case Association.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="associationId">Case association identifier.</param>
        /// <returns>CaseAssociation</returns>
        
        CaseAssociation GetCasemanagementCaseAssociation (string caseId, string associationId);

        /// <summary>
        /// Get a Case Association.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="associationId">Case association identifier.</param>
        /// <returns>ApiResponse of CaseAssociation</returns>
        
        ApiResponse<CaseAssociation> GetCasemanagementCaseAssociationWithHttpInfo (string caseId, string associationId);

        /// <summary>
        /// Get a list of Case associations for the Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>CaseAssociationListing</returns>
        
        CaseAssociationListing GetCasemanagementCaseAssociations (string caseId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a list of Case associations for the Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>ApiResponse of CaseAssociationListing</returns>
        
        ApiResponse<CaseAssociationListing> GetCasemanagementCaseAssociationsWithHttpInfo (string caseId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a Comment.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Comment</returns>
        
        Comment GetCasemanagementCaseComment (string caseId, string commentId);

        /// <summary>
        /// Get a Comment.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>ApiResponse of Comment</returns>
        
        ApiResponse<Comment> GetCasemanagementCaseCommentWithHttpInfo (string caseId, string commentId);

        /// <summary>
        /// Get comments for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of comments. (optional)</param>
        /// <param name="pageSize">Number of comments to return. Maximum is 100. (optional)</param>
        /// <param name="sortOrder">Ascending or descending sort order. (optional, default to desc)</param>
        /// <returns>CommentListing</returns>
        
        CommentListing GetCasemanagementCaseComments (string caseId, string after = null, int? pageSize = null, string sortOrder = null);

        /// <summary>
        /// Get comments for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of comments. (optional)</param>
        /// <param name="pageSize">Number of comments to return. Maximum is 100. (optional)</param>
        /// <param name="sortOrder">Ascending or descending sort order. (optional, default to desc)</param>
        /// <returns>ApiResponse of CommentListing</returns>
        
        ApiResponse<CommentListing> GetCasemanagementCaseCommentsWithHttpInfo (string caseId, string after = null, int? pageSize = null, string sortOrder = null);

        /// <summary>
        /// Get a Stage.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <returns>Stage</returns>
        
        Stage GetCasemanagementCaseStage (string caseId, string stageId);

        /// <summary>
        /// Get a Stage.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <returns>ApiResponse of Stage</returns>
        
        ApiResponse<Stage> GetCasemanagementCaseStageWithHttpInfo (string caseId, string stageId);

        /// <summary>
        /// Get a Step.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="stepId">Step identifier.</param>
        /// <returns>Step</returns>
        
        Step GetCasemanagementCaseStageStep (string caseId, string stageId, string stepId);

        /// <summary>
        /// Get a Step.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="stepId">Step identifier.</param>
        /// <returns>ApiResponse of Step</returns>
        
        ApiResponse<Step> GetCasemanagementCaseStageStepWithHttpInfo (string caseId, string stageId, string stepId);

        /// <summary>
        /// Get a list of Steps.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>StepListing</returns>
        
        StepListing GetCasemanagementCaseStageSteps (string caseId, string stageId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a list of Steps.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>ApiResponse of StepListing</returns>
        
        ApiResponse<StepListing> GetCasemanagementCaseStageStepsWithHttpInfo (string caseId, string stageId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a list of Stages.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>StageListing</returns>
        
        StageListing GetCasemanagementCaseStages (string caseId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a list of Stages.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>ApiResponse of StageListing</returns>
        
        ApiResponse<StageListing> GetCasemanagementCaseStagesWithHttpInfo (string caseId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a Terminate Job for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="jobId">Terminate Job identifier.</param>
        /// <returns>TerminateJob</returns>
        
        TerminateJob GetCasemanagementCaseTerminateJob (string caseId, string jobId);

        /// <summary>
        /// Get a Terminate Job for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="jobId">Terminate Job identifier.</param>
        /// <returns>ApiResponse of TerminateJob</returns>
        
        ApiResponse<TerminateJob> GetCasemanagementCaseTerminateJobWithHttpInfo (string caseId, string jobId);

        /// <summary>
        /// Get a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Caseplan</returns>
        
        Caseplan GetCasemanagementCaseplan (string caseplanId);

        /// <summary>
        /// Get a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>ApiResponse of Caseplan</returns>
        
        ApiResponse<Caseplan> GetCasemanagementCaseplanWithHttpInfo (string caseplanId);

        /// <summary>
        /// Get a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Caseplan</returns>
        
        Caseplan GetCasemanagementCaseplanVersion (string caseplanId, string versionId);

        /// <summary>
        /// Get a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>ApiResponse of Caseplan</returns>
        
        ApiResponse<Caseplan> GetCasemanagementCaseplanVersionWithHttpInfo (string caseplanId, string versionId);

        /// <summary>
        /// Get the data schemas for a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>CaseplanDataSchemaListing</returns>
        
        CaseplanDataSchemaListing GetCasemanagementCaseplanVersionDataschemas (string caseplanId, string versionId);

        /// <summary>
        /// Get the data schemas for a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>ApiResponse of CaseplanDataSchemaListing</returns>
        
        ApiResponse<CaseplanDataSchemaListing> GetCasemanagementCaseplanVersionDataschemasWithHttpInfo (string caseplanId, string versionId);

        /// <summary>
        /// Get the intake settings for a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>IntakeSettingsListing</returns>
        
        IntakeSettingsListing GetCasemanagementCaseplanVersionIntakesettings (string caseplanId, string versionId);

        /// <summary>
        /// Get the intake settings for a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>ApiResponse of IntakeSettingsListing</returns>
        
        ApiResponse<IntakeSettingsListing> GetCasemanagementCaseplanVersionIntakesettingsWithHttpInfo (string caseplanId, string versionId);

        /// <summary>
        /// Get a Stageplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Stageplan</returns>
        
        Stageplan GetCasemanagementCaseplanVersionStageplan (string caseplanId, string versionId, string stageplanId, List<string> expands = null);

        /// <summary>
        /// Get a Stageplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>ApiResponse of Stageplan</returns>
        
        ApiResponse<Stageplan> GetCasemanagementCaseplanVersionStageplanWithHttpInfo (string caseplanId, string versionId, string stageplanId, List<string> expands = null);

        /// <summary>
        /// Get a Stepplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Stepplan</returns>
        
        Stepplan GetCasemanagementCaseplanVersionStageplanStepplan (string caseplanId, string versionId, string stageplanId, string stepplanId, List<string> expands = null);

        /// <summary>
        /// Get a Stepplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>ApiResponse of Stepplan</returns>
        
        ApiResponse<Stepplan> GetCasemanagementCaseplanVersionStageplanStepplanWithHttpInfo (string caseplanId, string versionId, string stageplanId, string stepplanId, List<string> expands = null);

        /// <summary>
        /// Get a list of Stepplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>StepplanListing</returns>
        
        StepplanListing GetCasemanagementCaseplanVersionStageplanStepplans (string caseplanId, string versionId, string stageplanId, string after = null, int? pageSize = null, List<string> expands = null);

        /// <summary>
        /// Get a list of Stepplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>ApiResponse of StepplanListing</returns>
        
        ApiResponse<StepplanListing> GetCasemanagementCaseplanVersionStageplanStepplansWithHttpInfo (string caseplanId, string versionId, string stageplanId, string after = null, int? pageSize = null, List<string> expands = null);

        /// <summary>
        /// Get a list of Stageplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>StageplanListing</returns>
        
        StageplanListing GetCasemanagementCaseplanVersionStageplans (string caseplanId, string versionId, string after = null, int? pageSize = null, List<string> expands = null);

        /// <summary>
        /// Get a list of Stageplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>ApiResponse of StageplanListing</returns>
        
        ApiResponse<StageplanListing> GetCasemanagementCaseplanVersionStageplansWithHttpInfo (string caseplanId, string versionId, string after = null, int? pageSize = null, List<string> expands = null);

        /// <summary>
        /// Get a list of Caseplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="after">Cursor that points to the end of the previously returned set of Caseplans. (optional)</param>
        /// <param name="pageSize">Number of Caseplans to return. Maximum is 200. (optional)</param>
        /// <param name="customerIntentId">Filter by customer intent. (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <returns>CaseplanListing</returns>
        
        CaseplanListing GetCasemanagementCaseplans (string after = null, int? pageSize = null, string customerIntentId = null, string divisionIds = null);

        /// <summary>
        /// Get a list of Caseplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="after">Cursor that points to the end of the previously returned set of Caseplans. (optional)</param>
        /// <param name="pageSize">Number of Caseplans to return. Maximum is 200. (optional)</param>
        /// <param name="customerIntentId">Filter by customer intent. (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <returns>ApiResponse of CaseplanListing</returns>
        
        ApiResponse<CaseplanListing> GetCasemanagementCaseplansWithHttpInfo (string after = null, int? pageSize = null, string customerIntentId = null, string divisionIds = null);

        /// <summary>
        /// Get a list of Cases for an External Contact.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="externalContactId">External contact identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of Cases. (optional)</param>
        /// <param name="pageSize">Number of Cases to return (maximum 200). (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>CaseListing</returns>
        
        CaseListing GetCasemanagementCasesExternalcontact (string externalContactId, string after = null, int? pageSize = null, string divisionIds = null, List<string> expands = null);

        /// <summary>
        /// Get a list of Cases for an External Contact.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="externalContactId">External contact identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of Cases. (optional)</param>
        /// <param name="pageSize">Number of Cases to return (maximum 200). (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>ApiResponse of CaseListing</returns>
        
        ApiResponse<CaseListing> GetCasemanagementCasesExternalcontactWithHttpInfo (string externalContactId, string after = null, int? pageSize = null, string divisionIds = null, List<string> expands = null);

        /// <summary>
        /// Get a case query job by id
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>CaseQueryJobResponse</returns>
        
        CaseQueryJobResponse GetCasemanagementCasesQueryJob (string jobId);

        /// <summary>
        /// Get a case query job by id
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>ApiResponse of CaseQueryJobResponse</returns>
        
        ApiResponse<CaseQueryJobResponse> GetCasemanagementCasesQueryJobWithHttpInfo (string jobId);

        /// <summary>
        /// Get results for a case query job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>CaseQueryJobResultsResponse</returns>
        
        CaseQueryJobResultsResponse GetCasemanagementCasesQueryJobResults (string jobId);

        /// <summary>
        /// Get results for a case query job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>ApiResponse of CaseQueryJobResultsResponse</returns>
        
        ApiResponse<CaseQueryJobResultsResponse> GetCasemanagementCasesQueryJobResultsWithHttpInfo (string jobId);

        /// <summary>
        /// Get a Case by reference.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="referenceId">Case reference.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Case</returns>
        
        Case GetCasemanagementCasesReference (string referenceId, List<string> expands = null);

        /// <summary>
        /// Get a Case by reference.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="referenceId">Case reference.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>ApiResponse of Case</returns>
        
        ApiResponse<Case> GetCasemanagementCasesReferenceWithHttpInfo (string referenceId, List<string> expands = null);

        /// <summary>
        /// Update the due date of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Due date update.</param>
        /// <returns>Case</returns>
        
        Case PatchCasemanagementCaseDatedue (string caseId, CaseDateDueUpdate body);

        /// <summary>
        /// Update the due date of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Due date update.</param>
        /// <returns>ApiResponse of Case</returns>
        
        ApiResponse<Case> PatchCasemanagementCaseDatedueWithHttpInfo (string caseId, CaseDateDueUpdate body);

        /// <summary>
        /// Update the description of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseDescription is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Description update.</param>
        /// <returns>Case</returns>
        
        Case PatchCasemanagementCaseDescription (string caseId, CaseDescriptionUpdate body);

        /// <summary>
        /// Update the description of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseDescription is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Description update.</param>
        /// <returns>ApiResponse of Case</returns>
        
        ApiResponse<Case> PatchCasemanagementCaseDescriptionWithHttpInfo (string caseId, CaseDescriptionUpdate body);

        /// <summary>
        /// Update the external identifier of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseExternalid is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">External identifier update.</param>
        /// <returns>Case</returns>
        
        Case PatchCasemanagementCaseExternalid (string caseId, CaseExternalIdUpdate body);

        /// <summary>
        /// Update the external identifier of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseExternalid is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">External identifier update.</param>
        /// <returns>ApiResponse of Case</returns>
        
        ApiResponse<Case> PatchCasemanagementCaseExternalidWithHttpInfo (string caseId, CaseExternalIdUpdate body);

        /// <summary>
        /// Update the ownerId of a Case
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">OwnerId</param>
        /// <returns>Case</returns>
        
        Case PatchCasemanagementCaseOwner (string caseId, CaseOwnerUpdate body);

        /// <summary>
        /// Update the ownerId of a Case
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">OwnerId</param>
        /// <returns>ApiResponse of Case</returns>
        
        ApiResponse<Case> PatchCasemanagementCaseOwnerWithHttpInfo (string caseId, CaseOwnerUpdate body);

        /// <summary>
        /// Update priority of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Priority update.</param>
        /// <returns>Case</returns>
        
        Case PatchCasemanagementCasePriority (string caseId, CasePriorityUpdate body);

        /// <summary>
        /// Update priority of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Priority update.</param>
        /// <returns>ApiResponse of Case</returns>
        
        ApiResponse<Case> PatchCasemanagementCasePriorityWithHttpInfo (string caseId, CasePriorityUpdate body);

        /// <summary>
        /// Update the attributes of a Stage.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseStage is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="body">Stage update.</param>
        /// <returns>Stage</returns>
        
        Stage PatchCasemanagementCaseStage (string caseId, string stageId, StageUpdate body);

        /// <summary>
        /// Update the attributes of a Stage.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseStage is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="body">Stage update.</param>
        /// <returns>ApiResponse of Stage</returns>
        
        ApiResponse<Stage> PatchCasemanagementCaseStageWithHttpInfo (string caseId, string stageId, StageUpdate body);

        /// <summary>
        /// Update summary of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Summary update.</param>
        /// <returns>Case</returns>
        
        Case PatchCasemanagementCaseSummary (string caseId, CaseSummaryUpdate body);

        /// <summary>
        /// Update summary of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Summary update.</param>
        /// <returns>ApiResponse of Case</returns>
        
        ApiResponse<Case> PatchCasemanagementCaseSummaryWithHttpInfo (string caseId, CaseSummaryUpdate body);

        /// <summary>
        /// Update the attributes of a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Caseplan update.</param>
        /// <returns>Caseplan</returns>
        
        Caseplan PatchCasemanagementCaseplan (string caseplanId, CaseplanUpdate body);

        /// <summary>
        /// Update the attributes of a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Caseplan update.</param>
        /// <returns>ApiResponse of Caseplan</returns>
        
        ApiResponse<Caseplan> PatchCasemanagementCaseplanWithHttpInfo (string caseplanId, CaseplanUpdate body);

        /// <summary>
        /// Update the attributes of a Stageplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan update.</param>
        /// <returns>Stageplan</returns>
        
        Stageplan PatchCasemanagementCaseplanStageplan (string caseplanId, string stageplanId, StageplanUpdate body);

        /// <summary>
        /// Update the attributes of a Stageplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan update.</param>
        /// <returns>ApiResponse of Stageplan</returns>
        
        ApiResponse<Stageplan> PatchCasemanagementCaseplanStageplanWithHttpInfo (string caseplanId, string stageplanId, StageplanUpdate body);

        /// <summary>
        /// Update the attributes of a Stepplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="body">Stepplan update.</param>
        /// <returns>Stepplan</returns>
        
        Stepplan PatchCasemanagementCaseplanStageplanStepplan (string caseplanId, string stageplanId, string stepplanId, StepplanUpdate body);

        /// <summary>
        /// Update the attributes of a Stepplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="body">Stepplan update.</param>
        /// <returns>ApiResponse of Stepplan</returns>
        
        ApiResponse<Stepplan> PatchCasemanagementCaseplanStageplanStepplanWithHttpInfo (string caseplanId, string stageplanId, string stepplanId, StepplanUpdate body);

        /// <summary>
        /// Create a Case association.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Case association create request.</param>
        /// <returns>CaseAssociation</returns>
        
        CaseAssociation PostCasemanagementCaseAssociations (string caseId, CaseAssociationCreate body);

        /// <summary>
        /// Create a Case association.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Case association create request.</param>
        /// <returns>ApiResponse of CaseAssociation</returns>
        
        ApiResponse<CaseAssociation> PostCasemanagementCaseAssociationsWithHttpInfo (string caseId, CaseAssociationCreate body);

        /// <summary>
        /// Add a comment to a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Comment create request.</param>
        /// <returns>Comment</returns>
        
        Comment PostCasemanagementCaseComments (string caseId, CommentCreate body);

        /// <summary>
        /// Add a comment to a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Comment create request.</param>
        /// <returns>ApiResponse of Comment</returns>
        
        ApiResponse<Comment> PostCasemanagementCaseCommentsWithHttpInfo (string caseId, CommentCreate body);

        /// <summary>
        /// Create a Terminate Job for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>TerminateJob</returns>
        
        TerminateJob PostCasemanagementCaseTerminateJobs (string caseId);

        /// <summary>
        /// Create a Terminate Job for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>ApiResponse of TerminateJob</returns>
        
        ApiResponse<TerminateJob> PostCasemanagementCaseTerminateJobsWithHttpInfo (string caseId);

        /// <summary>
        /// Add a data schema to a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>CaseplanDataSchema</returns>
        
        CaseplanDataSchema PostCasemanagementCaseplanDataschemas (string caseplanId, CaseplanDataSchemaRequest body);

        /// <summary>
        /// Add a data schema to a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>ApiResponse of CaseplanDataSchema</returns>
        
        ApiResponse<CaseplanDataSchema> PostCasemanagementCaseplanDataschemasWithHttpInfo (string caseplanId, CaseplanDataSchemaRequest body);

        /// <summary>
        /// Publish Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Caseplan</returns>
        
        Caseplan PostCasemanagementCaseplanPublish (string caseplanId);

        /// <summary>
        /// Publish Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>ApiResponse of Caseplan</returns>
        
        ApiResponse<Caseplan> PostCasemanagementCaseplanPublishWithHttpInfo (string caseplanId);

        /// <summary>
        /// Reposition a Stageplan within a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan reposition request.</param>
        /// <returns>Object</returns>
        
        Object PostCasemanagementCaseplanStageplanReposition (string caseplanId, string stageplanId, StageplanReposition body);

        /// <summary>
        /// Reposition a Stageplan within a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan reposition request.</param>
        /// <returns>ApiResponse of Object</returns>
        
        ApiResponse<Object> PostCasemanagementCaseplanStageplanRepositionWithHttpInfo (string caseplanId, string stageplanId, StageplanReposition body);

        /// <summary>
        /// Create a Stageplan on a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Stageplan create request.</param>
        /// <returns>Stageplan</returns>
        
        Stageplan PostCasemanagementCaseplanStageplans (string caseplanId, StageplanCreate body);

        /// <summary>
        /// Create a Stageplan on a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Stageplan create request.</param>
        /// <returns>ApiResponse of Stageplan</returns>
        
        ApiResponse<Stageplan> PostCasemanagementCaseplanStageplansWithHttpInfo (string caseplanId, StageplanCreate body);

        /// <summary>
        /// Create Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Caseplan</returns>
        
        Caseplan PostCasemanagementCaseplanVersions (string caseplanId);

        /// <summary>
        /// Create Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>ApiResponse of Caseplan</returns>
        
        ApiResponse<Caseplan> PostCasemanagementCaseplanVersionsWithHttpInfo (string caseplanId);

        /// <summary>
        /// Create a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan create request.</param>
        /// <returns>CaseplanCreateResponse</returns>
        
        CaseplanCreateResponse PostCasemanagementCaseplans (CaseplanCreate body);

        /// <summary>
        /// Create a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan create request.</param>
        /// <returns>ApiResponse of CaseplanCreateResponse</returns>
        
        ApiResponse<CaseplanCreateResponse> PostCasemanagementCaseplansWithHttpInfo (CaseplanCreate body);

        /// <summary>
        /// Query for Caseplans.
        /// </summary>
        /// <remarks>
        /// This endpoint supports two filtering modes. The recommended approach uses 'filters' (generic filter model) and 'attributes' (field projection). During the migration period, the legacy fields 'name', 'nameSearchType', and 'divisionIds' remain available as an alternative.
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan query request.</param>
        /// <returns>CaseplanQueryEntityListing</returns>
        
        CaseplanQueryEntityListing PostCasemanagementCaseplansQuery (CaseplanQueryRequest body);

        /// <summary>
        /// Query for Caseplans.
        /// </summary>
        /// <remarks>
        /// This endpoint supports two filtering modes. The recommended approach uses 'filters' (generic filter model) and 'attributes' (field projection). During the migration period, the legacy fields 'name', 'nameSearchType', and 'divisionIds' remain available as an alternative.
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan query request.</param>
        /// <returns>ApiResponse of CaseplanQueryEntityListing</returns>
        
        ApiResponse<CaseplanQueryEntityListing> PostCasemanagementCaseplansQueryWithHttpInfo (CaseplanQueryRequest body);

        /// <summary>
        /// Create a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case create request.</param>
        /// <returns>Case</returns>
        
        Case PostCasemanagementCases (CaseCreate body);

        /// <summary>
        /// Create a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case create request.</param>
        /// <returns>ApiResponse of Case</returns>
        
        ApiResponse<Case> PostCasemanagementCasesWithHttpInfo (CaseCreate body);

        /// <summary>
        /// Query for Case associations by interaction.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case association query request.</param>
        /// <returns>CaseAssociationQueryEntityListing</returns>
        
        CaseAssociationQueryEntityListing PostCasemanagementCasesAssociationsQuery (CaseAssociationQuery body);

        /// <summary>
        /// Query for Case associations by interaction.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case association query request.</param>
        /// <returns>ApiResponse of CaseAssociationQueryEntityListing</returns>
        
        ApiResponse<CaseAssociationQueryEntityListing> PostCasemanagementCasesAssociationsQueryWithHttpInfo (CaseAssociationQuery body);

        /// <summary>
        /// Create a Case query job.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case query job create request.</param>
        /// <returns>CaseQueryJobResponse</returns>
        
        CaseQueryJobResponse PostCasemanagementCasesQueryJobs (CaseQueryJobCreate body);

        /// <summary>
        /// Create a Case query job.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case query job create request.</param>
        /// <returns>ApiResponse of CaseQueryJobResponse</returns>
        
        ApiResponse<CaseQueryJobResponse> PostCasemanagementCasesQueryJobsWithHttpInfo (CaseQueryJobCreate body);

        /// <summary>
        /// Update a data schema on a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>CaseplanDataSchema</returns>
        
        CaseplanDataSchema PutCasemanagementCaseplanDataschema (string caseplanId, string schemaKeyName, CaseplanDataSchemaRequest body);

        /// <summary>
        /// Update a data schema on a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>ApiResponse of CaseplanDataSchema</returns>
        
        ApiResponse<CaseplanDataSchema> PutCasemanagementCaseplanDataschemaWithHttpInfo (string caseplanId, string schemaKeyName, CaseplanDataSchemaRequest body);

        /// <summary>
        /// Update the intake settings for a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Intake settings update.</param>
        /// <returns>IntakeSettingsListing</returns>
        
        IntakeSettingsListing PutCasemanagementCaseplanIntakesettings (string caseplanId, IntakeSettingsUpdate body);

        /// <summary>
        /// Update the intake settings for a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Intake settings update.</param>
        /// <returns>ApiResponse of IntakeSettingsListing</returns>
        
        ApiResponse<IntakeSettingsListing> PutCasemanagementCaseplanIntakesettingsWithHttpInfo (string caseplanId, IntakeSettingsUpdate body);

        #endregion Synchronous Operations

        #region Asynchronous Operations

        /// <summary>
        /// Delete a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>Task of Object</returns>
        
        System.Threading.Tasks.Task<Object> DeleteCasemanagementCaseAsync (string caseId);

        /// <summary>
        /// Delete a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteCasemanagementCaseAsyncWithHttpInfo (string caseId);

        /// <summary>
        /// Delete my Comment.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Task of Object</returns>
        
        System.Threading.Tasks.Task<Object> DeleteCasemanagementCaseCommentsMeCommentIdAsync (string caseId, string commentId);

        /// <summary>
        /// Delete my Comment.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteCasemanagementCaseCommentsMeCommentIdAsyncWithHttpInfo (string caseId, string commentId);

        /// <summary>
        /// Delete a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of Object</returns>
        
        System.Threading.Tasks.Task<Object> DeleteCasemanagementCaseplanAsync (string caseplanId);

        /// <summary>
        /// Delete a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteCasemanagementCaseplanAsyncWithHttpInfo (string caseplanId);

        /// <summary>
        /// Remove a data schema from a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <returns>Task of Object</returns>
        
        System.Threading.Tasks.Task<Object> DeleteCasemanagementCaseplanDataschemaAsync (string caseplanId, string schemaKeyName);

        /// <summary>
        /// Remove a data schema from a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteCasemanagementCaseplanDataschemaAsyncWithHttpInfo (string caseplanId, string schemaKeyName);

        /// <summary>
        /// Delete a Stageplan from a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <returns>Task of Object</returns>
        
        System.Threading.Tasks.Task<Object> DeleteCasemanagementCaseplanStageplanAsync (string caseplanId, string stageplanId);

        /// <summary>
        /// Delete a Stageplan from a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteCasemanagementCaseplanStageplanAsyncWithHttpInfo (string caseplanId, string stageplanId);

        /// <summary>
        /// Get a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Task of Case</returns>
        
        System.Threading.Tasks.Task<Case> GetCasemanagementCaseAsync (string caseId, List<string> expands = null);

        /// <summary>
        /// Get a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Case>> GetCasemanagementCaseAsyncWithHttpInfo (string caseId, List<string> expands = null);

        /// <summary>
        /// Get a Case Association.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="associationId">Case association identifier.</param>
        /// <returns>Task of CaseAssociation</returns>
        
        System.Threading.Tasks.Task<CaseAssociation> GetCasemanagementCaseAssociationAsync (string caseId, string associationId);

        /// <summary>
        /// Get a Case Association.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="associationId">Case association identifier.</param>
        /// <returns>Task of ApiResponse (CaseAssociation)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseAssociation>> GetCasemanagementCaseAssociationAsyncWithHttpInfo (string caseId, string associationId);

        /// <summary>
        /// Get a list of Case associations for the Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of CaseAssociationListing</returns>
        
        System.Threading.Tasks.Task<CaseAssociationListing> GetCasemanagementCaseAssociationsAsync (string caseId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a list of Case associations for the Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of ApiResponse (CaseAssociationListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseAssociationListing>> GetCasemanagementCaseAssociationsAsyncWithHttpInfo (string caseId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a Comment.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Task of Comment</returns>
        
        System.Threading.Tasks.Task<Comment> GetCasemanagementCaseCommentAsync (string caseId, string commentId);

        /// <summary>
        /// Get a Comment.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Task of ApiResponse (Comment)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Comment>> GetCasemanagementCaseCommentAsyncWithHttpInfo (string caseId, string commentId);

        /// <summary>
        /// Get comments for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of comments. (optional)</param>
        /// <param name="pageSize">Number of comments to return. Maximum is 100. (optional)</param>
        /// <param name="sortOrder">Ascending or descending sort order. (optional, default to desc)</param>
        /// <returns>Task of CommentListing</returns>
        
        System.Threading.Tasks.Task<CommentListing> GetCasemanagementCaseCommentsAsync (string caseId, string after = null, int? pageSize = null, string sortOrder = null);

        /// <summary>
        /// Get comments for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of comments. (optional)</param>
        /// <param name="pageSize">Number of comments to return. Maximum is 100. (optional)</param>
        /// <param name="sortOrder">Ascending or descending sort order. (optional, default to desc)</param>
        /// <returns>Task of ApiResponse (CommentListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CommentListing>> GetCasemanagementCaseCommentsAsyncWithHttpInfo (string caseId, string after = null, int? pageSize = null, string sortOrder = null);

        /// <summary>
        /// Get a Stage.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <returns>Task of Stage</returns>
        
        System.Threading.Tasks.Task<Stage> GetCasemanagementCaseStageAsync (string caseId, string stageId);

        /// <summary>
        /// Get a Stage.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <returns>Task of ApiResponse (Stage)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Stage>> GetCasemanagementCaseStageAsyncWithHttpInfo (string caseId, string stageId);

        /// <summary>
        /// Get a Step.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="stepId">Step identifier.</param>
        /// <returns>Task of Step</returns>
        
        System.Threading.Tasks.Task<Step> GetCasemanagementCaseStageStepAsync (string caseId, string stageId, string stepId);

        /// <summary>
        /// Get a Step.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="stepId">Step identifier.</param>
        /// <returns>Task of ApiResponse (Step)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Step>> GetCasemanagementCaseStageStepAsyncWithHttpInfo (string caseId, string stageId, string stepId);

        /// <summary>
        /// Get a list of Steps.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of StepListing</returns>
        
        System.Threading.Tasks.Task<StepListing> GetCasemanagementCaseStageStepsAsync (string caseId, string stageId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a list of Steps.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of ApiResponse (StepListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<StepListing>> GetCasemanagementCaseStageStepsAsyncWithHttpInfo (string caseId, string stageId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a list of Stages.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of StageListing</returns>
        
        System.Threading.Tasks.Task<StageListing> GetCasemanagementCaseStagesAsync (string caseId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a list of Stages.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of ApiResponse (StageListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<StageListing>> GetCasemanagementCaseStagesAsyncWithHttpInfo (string caseId, string after = null, int? pageSize = null);

        /// <summary>
        /// Get a Terminate Job for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="jobId">Terminate Job identifier.</param>
        /// <returns>Task of TerminateJob</returns>
        
        System.Threading.Tasks.Task<TerminateJob> GetCasemanagementCaseTerminateJobAsync (string caseId, string jobId);

        /// <summary>
        /// Get a Terminate Job for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="jobId">Terminate Job identifier.</param>
        /// <returns>Task of ApiResponse (TerminateJob)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<TerminateJob>> GetCasemanagementCaseTerminateJobAsyncWithHttpInfo (string caseId, string jobId);

        /// <summary>
        /// Get a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of Caseplan</returns>
        
        System.Threading.Tasks.Task<Caseplan> GetCasemanagementCaseplanAsync (string caseplanId);

        /// <summary>
        /// Get a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of ApiResponse (Caseplan)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Caseplan>> GetCasemanagementCaseplanAsyncWithHttpInfo (string caseplanId);

        /// <summary>
        /// Get a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of Caseplan</returns>
        
        System.Threading.Tasks.Task<Caseplan> GetCasemanagementCaseplanVersionAsync (string caseplanId, string versionId);

        /// <summary>
        /// Get a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of ApiResponse (Caseplan)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Caseplan>> GetCasemanagementCaseplanVersionAsyncWithHttpInfo (string caseplanId, string versionId);

        /// <summary>
        /// Get the data schemas for a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of CaseplanDataSchemaListing</returns>
        
        System.Threading.Tasks.Task<CaseplanDataSchemaListing> GetCasemanagementCaseplanVersionDataschemasAsync (string caseplanId, string versionId);

        /// <summary>
        /// Get the data schemas for a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of ApiResponse (CaseplanDataSchemaListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseplanDataSchemaListing>> GetCasemanagementCaseplanVersionDataschemasAsyncWithHttpInfo (string caseplanId, string versionId);

        /// <summary>
        /// Get the intake settings for a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of IntakeSettingsListing</returns>
        
        System.Threading.Tasks.Task<IntakeSettingsListing> GetCasemanagementCaseplanVersionIntakesettingsAsync (string caseplanId, string versionId);

        /// <summary>
        /// Get the intake settings for a Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of ApiResponse (IntakeSettingsListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<IntakeSettingsListing>> GetCasemanagementCaseplanVersionIntakesettingsAsyncWithHttpInfo (string caseplanId, string versionId);

        /// <summary>
        /// Get a Stageplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of Stageplan</returns>
        
        System.Threading.Tasks.Task<Stageplan> GetCasemanagementCaseplanVersionStageplanAsync (string caseplanId, string versionId, string stageplanId, List<string> expands = null);

        /// <summary>
        /// Get a Stageplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of ApiResponse (Stageplan)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Stageplan>> GetCasemanagementCaseplanVersionStageplanAsyncWithHttpInfo (string caseplanId, string versionId, string stageplanId, List<string> expands = null);

        /// <summary>
        /// Get a Stepplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of Stepplan</returns>
        
        System.Threading.Tasks.Task<Stepplan> GetCasemanagementCaseplanVersionStageplanStepplanAsync (string caseplanId, string versionId, string stageplanId, string stepplanId, List<string> expands = null);

        /// <summary>
        /// Get a Stepplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of ApiResponse (Stepplan)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Stepplan>> GetCasemanagementCaseplanVersionStageplanStepplanAsyncWithHttpInfo (string caseplanId, string versionId, string stageplanId, string stepplanId, List<string> expands = null);

        /// <summary>
        /// Get a list of Stepplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of StepplanListing</returns>
        
        System.Threading.Tasks.Task<StepplanListing> GetCasemanagementCaseplanVersionStageplanStepplansAsync (string caseplanId, string versionId, string stageplanId, string after = null, int? pageSize = null, List<string> expands = null);

        /// <summary>
        /// Get a list of Stepplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of ApiResponse (StepplanListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<StepplanListing>> GetCasemanagementCaseplanVersionStageplanStepplansAsyncWithHttpInfo (string caseplanId, string versionId, string stageplanId, string after = null, int? pageSize = null, List<string> expands = null);

        /// <summary>
        /// Get a list of Stageplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of StageplanListing</returns>
        
        System.Threading.Tasks.Task<StageplanListing> GetCasemanagementCaseplanVersionStageplansAsync (string caseplanId, string versionId, string after = null, int? pageSize = null, List<string> expands = null);

        /// <summary>
        /// Get a list of Stageplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of ApiResponse (StageplanListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<StageplanListing>> GetCasemanagementCaseplanVersionStageplansAsyncWithHttpInfo (string caseplanId, string versionId, string after = null, int? pageSize = null, List<string> expands = null);

        /// <summary>
        /// Get a list of Caseplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="after">Cursor that points to the end of the previously returned set of Caseplans. (optional)</param>
        /// <param name="pageSize">Number of Caseplans to return. Maximum is 200. (optional)</param>
        /// <param name="customerIntentId">Filter by customer intent. (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <returns>Task of CaseplanListing</returns>
        
        System.Threading.Tasks.Task<CaseplanListing> GetCasemanagementCaseplansAsync (string after = null, int? pageSize = null, string customerIntentId = null, string divisionIds = null);

        /// <summary>
        /// Get a list of Caseplans.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="after">Cursor that points to the end of the previously returned set of Caseplans. (optional)</param>
        /// <param name="pageSize">Number of Caseplans to return. Maximum is 200. (optional)</param>
        /// <param name="customerIntentId">Filter by customer intent. (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <returns>Task of ApiResponse (CaseplanListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseplanListing>> GetCasemanagementCaseplansAsyncWithHttpInfo (string after = null, int? pageSize = null, string customerIntentId = null, string divisionIds = null);

        /// <summary>
        /// Get a list of Cases for an External Contact.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="externalContactId">External contact identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of Cases. (optional)</param>
        /// <param name="pageSize">Number of Cases to return (maximum 200). (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of CaseListing</returns>
        
        System.Threading.Tasks.Task<CaseListing> GetCasemanagementCasesExternalcontactAsync (string externalContactId, string after = null, int? pageSize = null, string divisionIds = null, List<string> expands = null);

        /// <summary>
        /// Get a list of Cases for an External Contact.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="externalContactId">External contact identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of Cases. (optional)</param>
        /// <param name="pageSize">Number of Cases to return (maximum 200). (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of ApiResponse (CaseListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseListing>> GetCasemanagementCasesExternalcontactAsyncWithHttpInfo (string externalContactId, string after = null, int? pageSize = null, string divisionIds = null, List<string> expands = null);

        /// <summary>
        /// Get a case query job by id
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>Task of CaseQueryJobResponse</returns>
        
        System.Threading.Tasks.Task<CaseQueryJobResponse> GetCasemanagementCasesQueryJobAsync (string jobId);

        /// <summary>
        /// Get a case query job by id
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>Task of ApiResponse (CaseQueryJobResponse)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseQueryJobResponse>> GetCasemanagementCasesQueryJobAsyncWithHttpInfo (string jobId);

        /// <summary>
        /// Get results for a case query job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>Task of CaseQueryJobResultsResponse</returns>
        
        System.Threading.Tasks.Task<CaseQueryJobResultsResponse> GetCasemanagementCasesQueryJobResultsAsync (string jobId);

        /// <summary>
        /// Get results for a case query job
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>Task of ApiResponse (CaseQueryJobResultsResponse)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseQueryJobResultsResponse>> GetCasemanagementCasesQueryJobResultsAsyncWithHttpInfo (string jobId);

        /// <summary>
        /// Get a Case by reference.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="referenceId">Case reference.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Task of Case</returns>
        
        System.Threading.Tasks.Task<Case> GetCasemanagementCasesReferenceAsync (string referenceId, List<string> expands = null);

        /// <summary>
        /// Get a Case by reference.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="referenceId">Case reference.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Case>> GetCasemanagementCasesReferenceAsyncWithHttpInfo (string referenceId, List<string> expands = null);

        /// <summary>
        /// Update the due date of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Due date update.</param>
        /// <returns>Task of Case</returns>
        
        System.Threading.Tasks.Task<Case> PatchCasemanagementCaseDatedueAsync (string caseId, CaseDateDueUpdate body);

        /// <summary>
        /// Update the due date of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Due date update.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCaseDatedueAsyncWithHttpInfo (string caseId, CaseDateDueUpdate body);

        /// <summary>
        /// Update the description of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseDescription is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Description update.</param>
        /// <returns>Task of Case</returns>
        
        System.Threading.Tasks.Task<Case> PatchCasemanagementCaseDescriptionAsync (string caseId, CaseDescriptionUpdate body);

        /// <summary>
        /// Update the description of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseDescription is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Description update.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCaseDescriptionAsyncWithHttpInfo (string caseId, CaseDescriptionUpdate body);

        /// <summary>
        /// Update the external identifier of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseExternalid is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">External identifier update.</param>
        /// <returns>Task of Case</returns>
        
        System.Threading.Tasks.Task<Case> PatchCasemanagementCaseExternalidAsync (string caseId, CaseExternalIdUpdate body);

        /// <summary>
        /// Update the external identifier of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseExternalid is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">External identifier update.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCaseExternalidAsyncWithHttpInfo (string caseId, CaseExternalIdUpdate body);

        /// <summary>
        /// Update the ownerId of a Case
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">OwnerId</param>
        /// <returns>Task of Case</returns>
        
        System.Threading.Tasks.Task<Case> PatchCasemanagementCaseOwnerAsync (string caseId, CaseOwnerUpdate body);

        /// <summary>
        /// Update the ownerId of a Case
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">OwnerId</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCaseOwnerAsyncWithHttpInfo (string caseId, CaseOwnerUpdate body);

        /// <summary>
        /// Update priority of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Priority update.</param>
        /// <returns>Task of Case</returns>
        
        System.Threading.Tasks.Task<Case> PatchCasemanagementCasePriorityAsync (string caseId, CasePriorityUpdate body);

        /// <summary>
        /// Update priority of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Priority update.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCasePriorityAsyncWithHttpInfo (string caseId, CasePriorityUpdate body);

        /// <summary>
        /// Update the attributes of a Stage.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseStage is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="body">Stage update.</param>
        /// <returns>Task of Stage</returns>
        
        System.Threading.Tasks.Task<Stage> PatchCasemanagementCaseStageAsync (string caseId, string stageId, StageUpdate body);

        /// <summary>
        /// Update the attributes of a Stage.
        /// </summary>
        /// <remarks>
        /// 
        /// PatchCasemanagementCaseStage is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="body">Stage update.</param>
        /// <returns>Task of ApiResponse (Stage)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Stage>> PatchCasemanagementCaseStageAsyncWithHttpInfo (string caseId, string stageId, StageUpdate body);

        /// <summary>
        /// Update summary of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Summary update.</param>
        /// <returns>Task of Case</returns>
        
        System.Threading.Tasks.Task<Case> PatchCasemanagementCaseSummaryAsync (string caseId, CaseSummaryUpdate body);

        /// <summary>
        /// Update summary of a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Summary update.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCaseSummaryAsyncWithHttpInfo (string caseId, CaseSummaryUpdate body);

        /// <summary>
        /// Update the attributes of a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Caseplan update.</param>
        /// <returns>Task of Caseplan</returns>
        
        System.Threading.Tasks.Task<Caseplan> PatchCasemanagementCaseplanAsync (string caseplanId, CaseplanUpdate body);

        /// <summary>
        /// Update the attributes of a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Caseplan update.</param>
        /// <returns>Task of ApiResponse (Caseplan)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Caseplan>> PatchCasemanagementCaseplanAsyncWithHttpInfo (string caseplanId, CaseplanUpdate body);

        /// <summary>
        /// Update the attributes of a Stageplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan update.</param>
        /// <returns>Task of Stageplan</returns>
        
        System.Threading.Tasks.Task<Stageplan> PatchCasemanagementCaseplanStageplanAsync (string caseplanId, string stageplanId, StageplanUpdate body);

        /// <summary>
        /// Update the attributes of a Stageplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan update.</param>
        /// <returns>Task of ApiResponse (Stageplan)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Stageplan>> PatchCasemanagementCaseplanStageplanAsyncWithHttpInfo (string caseplanId, string stageplanId, StageplanUpdate body);

        /// <summary>
        /// Update the attributes of a Stepplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="body">Stepplan update.</param>
        /// <returns>Task of Stepplan</returns>
        
        System.Threading.Tasks.Task<Stepplan> PatchCasemanagementCaseplanStageplanStepplanAsync (string caseplanId, string stageplanId, string stepplanId, StepplanUpdate body);

        /// <summary>
        /// Update the attributes of a Stepplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="body">Stepplan update.</param>
        /// <returns>Task of ApiResponse (Stepplan)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Stepplan>> PatchCasemanagementCaseplanStageplanStepplanAsyncWithHttpInfo (string caseplanId, string stageplanId, string stepplanId, StepplanUpdate body);

        /// <summary>
        /// Create a Case association.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Case association create request.</param>
        /// <returns>Task of CaseAssociation</returns>
        
        System.Threading.Tasks.Task<CaseAssociation> PostCasemanagementCaseAssociationsAsync (string caseId, CaseAssociationCreate body);

        /// <summary>
        /// Create a Case association.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Case association create request.</param>
        /// <returns>Task of ApiResponse (CaseAssociation)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseAssociation>> PostCasemanagementCaseAssociationsAsyncWithHttpInfo (string caseId, CaseAssociationCreate body);

        /// <summary>
        /// Add a comment to a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Comment create request.</param>
        /// <returns>Task of Comment</returns>
        
        System.Threading.Tasks.Task<Comment> PostCasemanagementCaseCommentsAsync (string caseId, CommentCreate body);

        /// <summary>
        /// Add a comment to a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Comment create request.</param>
        /// <returns>Task of ApiResponse (Comment)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Comment>> PostCasemanagementCaseCommentsAsyncWithHttpInfo (string caseId, CommentCreate body);

        /// <summary>
        /// Create a Terminate Job for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>Task of TerminateJob</returns>
        
        System.Threading.Tasks.Task<TerminateJob> PostCasemanagementCaseTerminateJobsAsync (string caseId);

        /// <summary>
        /// Create a Terminate Job for a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>Task of ApiResponse (TerminateJob)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<TerminateJob>> PostCasemanagementCaseTerminateJobsAsyncWithHttpInfo (string caseId);

        /// <summary>
        /// Add a data schema to a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>Task of CaseplanDataSchema</returns>
        
        System.Threading.Tasks.Task<CaseplanDataSchema> PostCasemanagementCaseplanDataschemasAsync (string caseplanId, CaseplanDataSchemaRequest body);

        /// <summary>
        /// Add a data schema to a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>Task of ApiResponse (CaseplanDataSchema)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseplanDataSchema>> PostCasemanagementCaseplanDataschemasAsyncWithHttpInfo (string caseplanId, CaseplanDataSchemaRequest body);

        /// <summary>
        /// Publish Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of Caseplan</returns>
        
        System.Threading.Tasks.Task<Caseplan> PostCasemanagementCaseplanPublishAsync (string caseplanId);

        /// <summary>
        /// Publish Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of ApiResponse (Caseplan)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Caseplan>> PostCasemanagementCaseplanPublishAsyncWithHttpInfo (string caseplanId);

        /// <summary>
        /// Reposition a Stageplan within a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan reposition request.</param>
        /// <returns>Task of Object</returns>
        
        System.Threading.Tasks.Task<Object> PostCasemanagementCaseplanStageplanRepositionAsync (string caseplanId, string stageplanId, StageplanReposition body);

        /// <summary>
        /// Reposition a Stageplan within a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan reposition request.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Object>> PostCasemanagementCaseplanStageplanRepositionAsyncWithHttpInfo (string caseplanId, string stageplanId, StageplanReposition body);

        /// <summary>
        /// Create a Stageplan on a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Stageplan create request.</param>
        /// <returns>Task of Stageplan</returns>
        
        System.Threading.Tasks.Task<Stageplan> PostCasemanagementCaseplanStageplansAsync (string caseplanId, StageplanCreate body);

        /// <summary>
        /// Create a Stageplan on a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Stageplan create request.</param>
        /// <returns>Task of ApiResponse (Stageplan)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Stageplan>> PostCasemanagementCaseplanStageplansAsyncWithHttpInfo (string caseplanId, StageplanCreate body);

        /// <summary>
        /// Create Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of Caseplan</returns>
        
        System.Threading.Tasks.Task<Caseplan> PostCasemanagementCaseplanVersionsAsync (string caseplanId);

        /// <summary>
        /// Create Caseplan version.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of ApiResponse (Caseplan)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Caseplan>> PostCasemanagementCaseplanVersionsAsyncWithHttpInfo (string caseplanId);

        /// <summary>
        /// Create a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan create request.</param>
        /// <returns>Task of CaseplanCreateResponse</returns>
        
        System.Threading.Tasks.Task<CaseplanCreateResponse> PostCasemanagementCaseplansAsync (CaseplanCreate body);

        /// <summary>
        /// Create a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan create request.</param>
        /// <returns>Task of ApiResponse (CaseplanCreateResponse)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseplanCreateResponse>> PostCasemanagementCaseplansAsyncWithHttpInfo (CaseplanCreate body);

        /// <summary>
        /// Query for Caseplans.
        /// </summary>
        /// <remarks>
        /// This endpoint supports two filtering modes. The recommended approach uses 'filters' (generic filter model) and 'attributes' (field projection). During the migration period, the legacy fields 'name', 'nameSearchType', and 'divisionIds' remain available as an alternative.
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan query request.</param>
        /// <returns>Task of CaseplanQueryEntityListing</returns>
        
        System.Threading.Tasks.Task<CaseplanQueryEntityListing> PostCasemanagementCaseplansQueryAsync (CaseplanQueryRequest body);

        /// <summary>
        /// Query for Caseplans.
        /// </summary>
        /// <remarks>
        /// This endpoint supports two filtering modes. The recommended approach uses 'filters' (generic filter model) and 'attributes' (field projection). During the migration period, the legacy fields 'name', 'nameSearchType', and 'divisionIds' remain available as an alternative.
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan query request.</param>
        /// <returns>Task of ApiResponse (CaseplanQueryEntityListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseplanQueryEntityListing>> PostCasemanagementCaseplansQueryAsyncWithHttpInfo (CaseplanQueryRequest body);

        /// <summary>
        /// Create a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case create request.</param>
        /// <returns>Task of Case</returns>
        
        System.Threading.Tasks.Task<Case> PostCasemanagementCasesAsync (CaseCreate body);

        /// <summary>
        /// Create a Case.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case create request.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<Case>> PostCasemanagementCasesAsyncWithHttpInfo (CaseCreate body);

        /// <summary>
        /// Query for Case associations by interaction.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case association query request.</param>
        /// <returns>Task of CaseAssociationQueryEntityListing</returns>
        
        System.Threading.Tasks.Task<CaseAssociationQueryEntityListing> PostCasemanagementCasesAssociationsQueryAsync (CaseAssociationQuery body);

        /// <summary>
        /// Query for Case associations by interaction.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case association query request.</param>
        /// <returns>Task of ApiResponse (CaseAssociationQueryEntityListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseAssociationQueryEntityListing>> PostCasemanagementCasesAssociationsQueryAsyncWithHttpInfo (CaseAssociationQuery body);

        /// <summary>
        /// Create a Case query job.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case query job create request.</param>
        /// <returns>Task of CaseQueryJobResponse</returns>
        
        System.Threading.Tasks.Task<CaseQueryJobResponse> PostCasemanagementCasesQueryJobsAsync (CaseQueryJobCreate body);

        /// <summary>
        /// Create a Case query job.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case query job create request.</param>
        /// <returns>Task of ApiResponse (CaseQueryJobResponse)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseQueryJobResponse>> PostCasemanagementCasesQueryJobsAsyncWithHttpInfo (CaseQueryJobCreate body);

        /// <summary>
        /// Update a data schema on a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>Task of CaseplanDataSchema</returns>
        
        System.Threading.Tasks.Task<CaseplanDataSchema> PutCasemanagementCaseplanDataschemaAsync (string caseplanId, string schemaKeyName, CaseplanDataSchemaRequest body);

        /// <summary>
        /// Update a data schema on a draft Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>Task of ApiResponse (CaseplanDataSchema)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<CaseplanDataSchema>> PutCasemanagementCaseplanDataschemaAsyncWithHttpInfo (string caseplanId, string schemaKeyName, CaseplanDataSchemaRequest body);

        /// <summary>
        /// Update the intake settings for a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Intake settings update.</param>
        /// <returns>Task of IntakeSettingsListing</returns>
        
        System.Threading.Tasks.Task<IntakeSettingsListing> PutCasemanagementCaseplanIntakesettingsAsync (string caseplanId, IntakeSettingsUpdate body);

        /// <summary>
        /// Update the intake settings for a Caseplan.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Intake settings update.</param>
        /// <returns>Task of ApiResponse (IntakeSettingsListing)</returns>
        
        System.Threading.Tasks.Task<ApiResponse<IntakeSettingsListing>> PutCasemanagementCaseplanIntakesettingsAsyncWithHttpInfo (string caseplanId, IntakeSettingsUpdate body);

        #endregion Asynchronous Operations

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class CaseManagementApi : ICaseManagementApi
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CaseManagementApi"/> class.
        /// </summary>
        /// <returns></returns>
        public CaseManagementApi(String basePath)
        {
            this.Configuration = new PureCloudPlatform.Client.V2.Client.Configuration(new ApiClient(basePath));

            // ensure API client has configuration ready
            if (this.Configuration.ApiClient.Configuration == null)
            {
                this.Configuration.ApiClient.Configuration = this.Configuration;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CaseManagementApi"/> class
        /// using Configuration object
        /// </summary>
        /// <param name="configuration">An instance of Configuration</param>
        /// <returns></returns>
        public CaseManagementApi(PureCloudPlatform.Client.V2.Client.Configuration configuration = null)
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
        /// Delete a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>Object</returns>
        
        public Object DeleteCasemanagementCase (string caseId)
        {
             ApiResponse<Object> localVarResponse = DeleteCasemanagementCaseWithHttpInfo(caseId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>ApiResponse of Object</returns>
        
        public ApiResponse< Object > DeleteCasemanagementCaseWithHttpInfo (string caseId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->DeleteCasemanagementCase");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}";
            var localVarHttpMethod = "Delete";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCase: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling DeleteCasemanagementCase: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCase: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Delete a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>Task of Object</returns>
        
        public async System.Threading.Tasks.Task<Object> DeleteCasemanagementCaseAsync (string caseId)
        {
             ApiResponse<Object> localVarResponse = await DeleteCasemanagementCaseAsyncWithHttpInfo(caseId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Delete a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Object>> DeleteCasemanagementCaseAsyncWithHttpInfo (string caseId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->DeleteCasemanagementCase");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}";
            var localVarHttpMethod = "Delete";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCase: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling DeleteCasemanagementCase: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCase: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Delete my Comment. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Object</returns>
        
        public Object DeleteCasemanagementCaseCommentsMeCommentId (string caseId, string commentId)
        {
             ApiResponse<Object> localVarResponse = DeleteCasemanagementCaseCommentsMeCommentIdWithHttpInfo(caseId, commentId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Delete my Comment. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>ApiResponse of Object</returns>
        
        public ApiResponse< Object > DeleteCasemanagementCaseCommentsMeCommentIdWithHttpInfo (string caseId, string commentId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->DeleteCasemanagementCaseCommentsMeCommentId");
            // verify the required parameter 'commentId' is set
            if (commentId == null)
                throw new ApiException(400, "Missing required parameter 'commentId' when calling CaseManagementApi->DeleteCasemanagementCaseCommentsMeCommentId");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/comments/me/{commentId}";
            var localVarHttpMethod = "Delete";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (commentId != null) localVarPathParams.Add("commentId", this.Configuration.ApiClient.ParameterToString(commentId));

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
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseCommentsMeCommentId: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling DeleteCasemanagementCaseCommentsMeCommentId: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseCommentsMeCommentId: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Delete my Comment. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Task of Object</returns>
        
        public async System.Threading.Tasks.Task<Object> DeleteCasemanagementCaseCommentsMeCommentIdAsync (string caseId, string commentId)
        {
             ApiResponse<Object> localVarResponse = await DeleteCasemanagementCaseCommentsMeCommentIdAsyncWithHttpInfo(caseId, commentId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Delete my Comment. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Object>> DeleteCasemanagementCaseCommentsMeCommentIdAsyncWithHttpInfo (string caseId, string commentId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->DeleteCasemanagementCaseCommentsMeCommentId");
            
            // verify the required parameter 'commentId' is set
            if (commentId == null)
                throw new ApiException(400, "Missing required parameter 'commentId' when calling CaseManagementApi->DeleteCasemanagementCaseCommentsMeCommentId");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/comments/me/{commentId}";
            var localVarHttpMethod = "Delete";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (commentId != null) localVarPathParams.Add("commentId", this.Configuration.ApiClient.ParameterToString(commentId));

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
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseCommentsMeCommentId: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling DeleteCasemanagementCaseCommentsMeCommentId: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseCommentsMeCommentId: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Delete a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Object</returns>
        
        public Object DeleteCasemanagementCaseplan (string caseplanId)
        {
             ApiResponse<Object> localVarResponse = DeleteCasemanagementCaseplanWithHttpInfo(caseplanId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>ApiResponse of Object</returns>
        
        public ApiResponse< Object > DeleteCasemanagementCaseplanWithHttpInfo (string caseplanId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->DeleteCasemanagementCaseplan");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}";
            var localVarHttpMethod = "Delete";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling DeleteCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Delete a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of Object</returns>
        
        public async System.Threading.Tasks.Task<Object> DeleteCasemanagementCaseplanAsync (string caseplanId)
        {
             ApiResponse<Object> localVarResponse = await DeleteCasemanagementCaseplanAsyncWithHttpInfo(caseplanId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Delete a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Object>> DeleteCasemanagementCaseplanAsyncWithHttpInfo (string caseplanId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->DeleteCasemanagementCaseplan");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}";
            var localVarHttpMethod = "Delete";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling DeleteCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Remove a data schema from a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <returns>Object</returns>
        
        public Object DeleteCasemanagementCaseplanDataschema (string caseplanId, string schemaKeyName)
        {
             ApiResponse<Object> localVarResponse = DeleteCasemanagementCaseplanDataschemaWithHttpInfo(caseplanId, schemaKeyName);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Remove a data schema from a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <returns>ApiResponse of Object</returns>
        
        public ApiResponse< Object > DeleteCasemanagementCaseplanDataschemaWithHttpInfo (string caseplanId, string schemaKeyName)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->DeleteCasemanagementCaseplanDataschema");
            // verify the required parameter 'schemaKeyName' is set
            if (schemaKeyName == null)
                throw new ApiException(400, "Missing required parameter 'schemaKeyName' when calling CaseManagementApi->DeleteCasemanagementCaseplanDataschema");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/dataschemas/{schemaKeyName}";
            var localVarHttpMethod = "Delete";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (schemaKeyName != null) localVarPathParams.Add("schemaKeyName", this.Configuration.ApiClient.ParameterToString(schemaKeyName));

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
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplanDataschema: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling DeleteCasemanagementCaseplanDataschema: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplanDataschema: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Remove a data schema from a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <returns>Task of Object</returns>
        
        public async System.Threading.Tasks.Task<Object> DeleteCasemanagementCaseplanDataschemaAsync (string caseplanId, string schemaKeyName)
        {
             ApiResponse<Object> localVarResponse = await DeleteCasemanagementCaseplanDataschemaAsyncWithHttpInfo(caseplanId, schemaKeyName);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Remove a data schema from a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Object>> DeleteCasemanagementCaseplanDataschemaAsyncWithHttpInfo (string caseplanId, string schemaKeyName)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->DeleteCasemanagementCaseplanDataschema");
            
            // verify the required parameter 'schemaKeyName' is set
            if (schemaKeyName == null)
                throw new ApiException(400, "Missing required parameter 'schemaKeyName' when calling CaseManagementApi->DeleteCasemanagementCaseplanDataschema");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/dataschemas/{schemaKeyName}";
            var localVarHttpMethod = "Delete";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (schemaKeyName != null) localVarPathParams.Add("schemaKeyName", this.Configuration.ApiClient.ParameterToString(schemaKeyName));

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
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplanDataschema: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling DeleteCasemanagementCaseplanDataschema: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplanDataschema: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Delete a Stageplan from a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <returns>Object</returns>
        
        public Object DeleteCasemanagementCaseplanStageplan (string caseplanId, string stageplanId)
        {
             ApiResponse<Object> localVarResponse = DeleteCasemanagementCaseplanStageplanWithHttpInfo(caseplanId, stageplanId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Delete a Stageplan from a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <returns>ApiResponse of Object</returns>
        
        public ApiResponse< Object > DeleteCasemanagementCaseplanStageplanWithHttpInfo (string caseplanId, string stageplanId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->DeleteCasemanagementCaseplanStageplan");
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->DeleteCasemanagementCaseplanStageplan");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId}";
            var localVarHttpMethod = "Delete";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplanStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling DeleteCasemanagementCaseplanStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplanStageplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Delete a Stageplan from a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <returns>Task of Object</returns>
        
        public async System.Threading.Tasks.Task<Object> DeleteCasemanagementCaseplanStageplanAsync (string caseplanId, string stageplanId)
        {
             ApiResponse<Object> localVarResponse = await DeleteCasemanagementCaseplanStageplanAsyncWithHttpInfo(caseplanId, stageplanId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Delete a Stageplan from a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Object>> DeleteCasemanagementCaseplanStageplanAsyncWithHttpInfo (string caseplanId, string stageplanId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->DeleteCasemanagementCaseplanStageplan");
            
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->DeleteCasemanagementCaseplanStageplan");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId}";
            var localVarHttpMethod = "Delete";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplanStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling DeleteCasemanagementCaseplanStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling DeleteCasemanagementCaseplanStageplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Case</returns>
        
        public Case GetCasemanagementCase (string caseId, List<string> expands = null)
        {
             ApiResponse<Case> localVarResponse = GetCasemanagementCaseWithHttpInfo(caseId, expands);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>ApiResponse of Case</returns>
        
        public ApiResponse< Case > GetCasemanagementCaseWithHttpInfo (string caseId, List<string> expands = null)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCase");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

            // Query params
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCase: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCase: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCase: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Task of Case</returns>
        
        public async System.Threading.Tasks.Task<Case> GetCasemanagementCaseAsync (string caseId, List<string> expands = null)
        {
             ApiResponse<Case> localVarResponse = await GetCasemanagementCaseAsyncWithHttpInfo(caseId, expands);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Case>> GetCasemanagementCaseAsyncWithHttpInfo (string caseId, List<string> expands = null)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCase");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

            // Query params
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCase: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCase: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCase: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a Case Association. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="associationId">Case association identifier.</param>
        /// <returns>CaseAssociation</returns>
        
        public CaseAssociation GetCasemanagementCaseAssociation (string caseId, string associationId)
        {
             ApiResponse<CaseAssociation> localVarResponse = GetCasemanagementCaseAssociationWithHttpInfo(caseId, associationId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a Case Association. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="associationId">Case association identifier.</param>
        /// <returns>ApiResponse of CaseAssociation</returns>
        
        public ApiResponse< CaseAssociation > GetCasemanagementCaseAssociationWithHttpInfo (string caseId, string associationId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseAssociation");
            // verify the required parameter 'associationId' is set
            if (associationId == null)
                throw new ApiException(400, "Missing required parameter 'associationId' when calling CaseManagementApi->GetCasemanagementCaseAssociation");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/associations/{associationId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (associationId != null) localVarPathParams.Add("associationId", this.Configuration.ApiClient.ParameterToString(associationId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseAssociation: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseAssociation: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseAssociation: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseAssociation>(localVarStatusCode,
                localVarHeaders,
                (CaseAssociation) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseAssociation)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a Case Association. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="associationId">Case association identifier.</param>
        /// <returns>Task of CaseAssociation</returns>
        
        public async System.Threading.Tasks.Task<CaseAssociation> GetCasemanagementCaseAssociationAsync (string caseId, string associationId)
        {
             ApiResponse<CaseAssociation> localVarResponse = await GetCasemanagementCaseAssociationAsyncWithHttpInfo(caseId, associationId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a Case Association. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="associationId">Case association identifier.</param>
        /// <returns>Task of ApiResponse (CaseAssociation)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseAssociation>> GetCasemanagementCaseAssociationAsyncWithHttpInfo (string caseId, string associationId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseAssociation");
            
            // verify the required parameter 'associationId' is set
            if (associationId == null)
                throw new ApiException(400, "Missing required parameter 'associationId' when calling CaseManagementApi->GetCasemanagementCaseAssociation");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/associations/{associationId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (associationId != null) localVarPathParams.Add("associationId", this.Configuration.ApiClient.ParameterToString(associationId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseAssociation: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseAssociation: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseAssociation: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseAssociation>(localVarStatusCode,
                localVarHeaders,
                (CaseAssociation) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseAssociation)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a list of Case associations for the Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>CaseAssociationListing</returns>
        
        public CaseAssociationListing GetCasemanagementCaseAssociations (string caseId, string after = null, int? pageSize = null)
        {
             ApiResponse<CaseAssociationListing> localVarResponse = GetCasemanagementCaseAssociationsWithHttpInfo(caseId, after, pageSize);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of Case associations for the Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>ApiResponse of CaseAssociationListing</returns>
        
        public ApiResponse< CaseAssociationListing > GetCasemanagementCaseAssociationsWithHttpInfo (string caseId, string after = null, int? pageSize = null)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseAssociations");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/associations";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseAssociations: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseAssociations: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseAssociations: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseAssociationListing>(localVarStatusCode,
                localVarHeaders,
                (CaseAssociationListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseAssociationListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a list of Case associations for the Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of CaseAssociationListing</returns>
        
        public async System.Threading.Tasks.Task<CaseAssociationListing> GetCasemanagementCaseAssociationsAsync (string caseId, string after = null, int? pageSize = null)
        {
             ApiResponse<CaseAssociationListing> localVarResponse = await GetCasemanagementCaseAssociationsAsyncWithHttpInfo(caseId, after, pageSize);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a list of Case associations for the Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of ApiResponse (CaseAssociationListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseAssociationListing>> GetCasemanagementCaseAssociationsAsyncWithHttpInfo (string caseId, string after = null, int? pageSize = null)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseAssociations");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/associations";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseAssociations: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseAssociations: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseAssociations: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseAssociationListing>(localVarStatusCode,
                localVarHeaders,
                (CaseAssociationListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseAssociationListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a Comment. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Comment</returns>
        
        public Comment GetCasemanagementCaseComment (string caseId, string commentId)
        {
             ApiResponse<Comment> localVarResponse = GetCasemanagementCaseCommentWithHttpInfo(caseId, commentId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a Comment. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>ApiResponse of Comment</returns>
        
        public ApiResponse< Comment > GetCasemanagementCaseCommentWithHttpInfo (string caseId, string commentId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseComment");
            // verify the required parameter 'commentId' is set
            if (commentId == null)
                throw new ApiException(400, "Missing required parameter 'commentId' when calling CaseManagementApi->GetCasemanagementCaseComment");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/comments/{commentId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (commentId != null) localVarPathParams.Add("commentId", this.Configuration.ApiClient.ParameterToString(commentId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseComment: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseComment: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseComment: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Comment>(localVarStatusCode,
                localVarHeaders,
                (Comment) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Comment)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a Comment. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Task of Comment</returns>
        
        public async System.Threading.Tasks.Task<Comment> GetCasemanagementCaseCommentAsync (string caseId, string commentId)
        {
             ApiResponse<Comment> localVarResponse = await GetCasemanagementCaseCommentAsyncWithHttpInfo(caseId, commentId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a Comment. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="commentId">Comment identifier.</param>
        /// <returns>Task of ApiResponse (Comment)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Comment>> GetCasemanagementCaseCommentAsyncWithHttpInfo (string caseId, string commentId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseComment");
            
            // verify the required parameter 'commentId' is set
            if (commentId == null)
                throw new ApiException(400, "Missing required parameter 'commentId' when calling CaseManagementApi->GetCasemanagementCaseComment");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/comments/{commentId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (commentId != null) localVarPathParams.Add("commentId", this.Configuration.ApiClient.ParameterToString(commentId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseComment: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseComment: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseComment: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Comment>(localVarStatusCode,
                localVarHeaders,
                (Comment) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Comment)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get comments for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of comments. (optional)</param>
        /// <param name="pageSize">Number of comments to return. Maximum is 100. (optional)</param>
        /// <param name="sortOrder">Ascending or descending sort order. (optional, default to desc)</param>
        /// <returns>CommentListing</returns>
        
        public CommentListing GetCasemanagementCaseComments (string caseId, string after = null, int? pageSize = null, string sortOrder = null)
        {
             ApiResponse<CommentListing> localVarResponse = GetCasemanagementCaseCommentsWithHttpInfo(caseId, after, pageSize, sortOrder);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get comments for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of comments. (optional)</param>
        /// <param name="pageSize">Number of comments to return. Maximum is 100. (optional)</param>
        /// <param name="sortOrder">Ascending or descending sort order. (optional, default to desc)</param>
        /// <returns>ApiResponse of CommentListing</returns>
        
        public ApiResponse< CommentListing > GetCasemanagementCaseCommentsWithHttpInfo (string caseId, string after = null, int? pageSize = null, string sortOrder = null)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseComments");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/comments";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));
            if (sortOrder != null) localVarQueryParams.Add(new Tuple<string, string>("sortOrder", this.Configuration.ApiClient.ParameterToString(sortOrder)));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseComments: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseComments: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseComments: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CommentListing>(localVarStatusCode,
                localVarHeaders,
                (CommentListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CommentListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get comments for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of comments. (optional)</param>
        /// <param name="pageSize">Number of comments to return. Maximum is 100. (optional)</param>
        /// <param name="sortOrder">Ascending or descending sort order. (optional, default to desc)</param>
        /// <returns>Task of CommentListing</returns>
        
        public async System.Threading.Tasks.Task<CommentListing> GetCasemanagementCaseCommentsAsync (string caseId, string after = null, int? pageSize = null, string sortOrder = null)
        {
             ApiResponse<CommentListing> localVarResponse = await GetCasemanagementCaseCommentsAsyncWithHttpInfo(caseId, after, pageSize, sortOrder);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get comments for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of comments. (optional)</param>
        /// <param name="pageSize">Number of comments to return. Maximum is 100. (optional)</param>
        /// <param name="sortOrder">Ascending or descending sort order. (optional, default to desc)</param>
        /// <returns>Task of ApiResponse (CommentListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CommentListing>> GetCasemanagementCaseCommentsAsyncWithHttpInfo (string caseId, string after = null, int? pageSize = null, string sortOrder = null)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseComments");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/comments";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));
            if (sortOrder != null) localVarQueryParams.Add(new Tuple<string, string>("sortOrder", this.Configuration.ApiClient.ParameterToString(sortOrder)));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseComments: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseComments: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseComments: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CommentListing>(localVarStatusCode,
                localVarHeaders,
                (CommentListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CommentListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a Stage. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <returns>Stage</returns>
        
        public Stage GetCasemanagementCaseStage (string caseId, string stageId)
        {
             ApiResponse<Stage> localVarResponse = GetCasemanagementCaseStageWithHttpInfo(caseId, stageId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a Stage. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <returns>ApiResponse of Stage</returns>
        
        public ApiResponse< Stage > GetCasemanagementCaseStageWithHttpInfo (string caseId, string stageId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseStage");
            // verify the required parameter 'stageId' is set
            if (stageId == null)
                throw new ApiException(400, "Missing required parameter 'stageId' when calling CaseManagementApi->GetCasemanagementCaseStage");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/stages/{stageId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (stageId != null) localVarPathParams.Add("stageId", this.Configuration.ApiClient.ParameterToString(stageId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStage: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseStage: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStage: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stage>(localVarStatusCode,
                localVarHeaders,
                (Stage) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stage)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a Stage. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <returns>Task of Stage</returns>
        
        public async System.Threading.Tasks.Task<Stage> GetCasemanagementCaseStageAsync (string caseId, string stageId)
        {
             ApiResponse<Stage> localVarResponse = await GetCasemanagementCaseStageAsyncWithHttpInfo(caseId, stageId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a Stage. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <returns>Task of ApiResponse (Stage)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Stage>> GetCasemanagementCaseStageAsyncWithHttpInfo (string caseId, string stageId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseStage");
            
            // verify the required parameter 'stageId' is set
            if (stageId == null)
                throw new ApiException(400, "Missing required parameter 'stageId' when calling CaseManagementApi->GetCasemanagementCaseStage");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/stages/{stageId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (stageId != null) localVarPathParams.Add("stageId", this.Configuration.ApiClient.ParameterToString(stageId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStage: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseStage: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStage: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stage>(localVarStatusCode,
                localVarHeaders,
                (Stage) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stage)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a Step. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="stepId">Step identifier.</param>
        /// <returns>Step</returns>
        
        public Step GetCasemanagementCaseStageStep (string caseId, string stageId, string stepId)
        {
             ApiResponse<Step> localVarResponse = GetCasemanagementCaseStageStepWithHttpInfo(caseId, stageId, stepId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a Step. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="stepId">Step identifier.</param>
        /// <returns>ApiResponse of Step</returns>
        
        public ApiResponse< Step > GetCasemanagementCaseStageStepWithHttpInfo (string caseId, string stageId, string stepId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseStageStep");
            // verify the required parameter 'stageId' is set
            if (stageId == null)
                throw new ApiException(400, "Missing required parameter 'stageId' when calling CaseManagementApi->GetCasemanagementCaseStageStep");
            // verify the required parameter 'stepId' is set
            if (stepId == null)
                throw new ApiException(400, "Missing required parameter 'stepId' when calling CaseManagementApi->GetCasemanagementCaseStageStep");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/stages/{stageId}/steps/{stepId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (stageId != null) localVarPathParams.Add("stageId", this.Configuration.ApiClient.ParameterToString(stageId));
            if (stepId != null) localVarPathParams.Add("stepId", this.Configuration.ApiClient.ParameterToString(stepId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStageStep: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseStageStep: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStageStep: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Step>(localVarStatusCode,
                localVarHeaders,
                (Step) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Step)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a Step. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="stepId">Step identifier.</param>
        /// <returns>Task of Step</returns>
        
        public async System.Threading.Tasks.Task<Step> GetCasemanagementCaseStageStepAsync (string caseId, string stageId, string stepId)
        {
             ApiResponse<Step> localVarResponse = await GetCasemanagementCaseStageStepAsyncWithHttpInfo(caseId, stageId, stepId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a Step. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="stepId">Step identifier.</param>
        /// <returns>Task of ApiResponse (Step)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Step>> GetCasemanagementCaseStageStepAsyncWithHttpInfo (string caseId, string stageId, string stepId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseStageStep");
            
            // verify the required parameter 'stageId' is set
            if (stageId == null)
                throw new ApiException(400, "Missing required parameter 'stageId' when calling CaseManagementApi->GetCasemanagementCaseStageStep");
            
            // verify the required parameter 'stepId' is set
            if (stepId == null)
                throw new ApiException(400, "Missing required parameter 'stepId' when calling CaseManagementApi->GetCasemanagementCaseStageStep");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/stages/{stageId}/steps/{stepId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (stageId != null) localVarPathParams.Add("stageId", this.Configuration.ApiClient.ParameterToString(stageId));
            if (stepId != null) localVarPathParams.Add("stepId", this.Configuration.ApiClient.ParameterToString(stepId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStageStep: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseStageStep: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStageStep: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Step>(localVarStatusCode,
                localVarHeaders,
                (Step) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Step)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a list of Steps. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>StepListing</returns>
        
        public StepListing GetCasemanagementCaseStageSteps (string caseId, string stageId, string after = null, int? pageSize = null)
        {
             ApiResponse<StepListing> localVarResponse = GetCasemanagementCaseStageStepsWithHttpInfo(caseId, stageId, after, pageSize);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of Steps. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>ApiResponse of StepListing</returns>
        
        public ApiResponse< StepListing > GetCasemanagementCaseStageStepsWithHttpInfo (string caseId, string stageId, string after = null, int? pageSize = null)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseStageSteps");
            // verify the required parameter 'stageId' is set
            if (stageId == null)
                throw new ApiException(400, "Missing required parameter 'stageId' when calling CaseManagementApi->GetCasemanagementCaseStageSteps");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/stages/{stageId}/steps";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (stageId != null) localVarPathParams.Add("stageId", this.Configuration.ApiClient.ParameterToString(stageId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStageSteps: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseStageSteps: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStageSteps: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<StepListing>(localVarStatusCode,
                localVarHeaders,
                (StepListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(StepListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a list of Steps. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of StepListing</returns>
        
        public async System.Threading.Tasks.Task<StepListing> GetCasemanagementCaseStageStepsAsync (string caseId, string stageId, string after = null, int? pageSize = null)
        {
             ApiResponse<StepListing> localVarResponse = await GetCasemanagementCaseStageStepsAsyncWithHttpInfo(caseId, stageId, after, pageSize);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a list of Steps. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of ApiResponse (StepListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<StepListing>> GetCasemanagementCaseStageStepsAsyncWithHttpInfo (string caseId, string stageId, string after = null, int? pageSize = null)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseStageSteps");
            
            // verify the required parameter 'stageId' is set
            if (stageId == null)
                throw new ApiException(400, "Missing required parameter 'stageId' when calling CaseManagementApi->GetCasemanagementCaseStageSteps");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/stages/{stageId}/steps";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (stageId != null) localVarPathParams.Add("stageId", this.Configuration.ApiClient.ParameterToString(stageId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStageSteps: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseStageSteps: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStageSteps: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<StepListing>(localVarStatusCode,
                localVarHeaders,
                (StepListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(StepListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a list of Stages. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>StageListing</returns>
        
        public StageListing GetCasemanagementCaseStages (string caseId, string after = null, int? pageSize = null)
        {
             ApiResponse<StageListing> localVarResponse = GetCasemanagementCaseStagesWithHttpInfo(caseId, after, pageSize);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of Stages. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>ApiResponse of StageListing</returns>
        
        public ApiResponse< StageListing > GetCasemanagementCaseStagesWithHttpInfo (string caseId, string after = null, int? pageSize = null)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseStages");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/stages";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStages: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseStages: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStages: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<StageListing>(localVarStatusCode,
                localVarHeaders,
                (StageListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(StageListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a list of Stages. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of StageListing</returns>
        
        public async System.Threading.Tasks.Task<StageListing> GetCasemanagementCaseStagesAsync (string caseId, string after = null, int? pageSize = null)
        {
             ApiResponse<StageListing> localVarResponse = await GetCasemanagementCaseStagesAsyncWithHttpInfo(caseId, after, pageSize);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a list of Stages. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <returns>Task of ApiResponse (StageListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<StageListing>> GetCasemanagementCaseStagesAsyncWithHttpInfo (string caseId, string after = null, int? pageSize = null)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseStages");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/stages";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStages: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseStages: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseStages: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<StageListing>(localVarStatusCode,
                localVarHeaders,
                (StageListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(StageListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a Terminate Job for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="jobId">Terminate Job identifier.</param>
        /// <returns>TerminateJob</returns>
        
        public TerminateJob GetCasemanagementCaseTerminateJob (string caseId, string jobId)
        {
             ApiResponse<TerminateJob> localVarResponse = GetCasemanagementCaseTerminateJobWithHttpInfo(caseId, jobId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a Terminate Job for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="jobId">Terminate Job identifier.</param>
        /// <returns>ApiResponse of TerminateJob</returns>
        
        public ApiResponse< TerminateJob > GetCasemanagementCaseTerminateJobWithHttpInfo (string caseId, string jobId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseTerminateJob");
            // verify the required parameter 'jobId' is set
            if (jobId == null)
                throw new ApiException(400, "Missing required parameter 'jobId' when calling CaseManagementApi->GetCasemanagementCaseTerminateJob");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/terminate/jobs/{jobId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseTerminateJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseTerminateJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseTerminateJob: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<TerminateJob>(localVarStatusCode,
                localVarHeaders,
                (TerminateJob) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(TerminateJob)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a Terminate Job for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="jobId">Terminate Job identifier.</param>
        /// <returns>Task of TerminateJob</returns>
        
        public async System.Threading.Tasks.Task<TerminateJob> GetCasemanagementCaseTerminateJobAsync (string caseId, string jobId)
        {
             ApiResponse<TerminateJob> localVarResponse = await GetCasemanagementCaseTerminateJobAsyncWithHttpInfo(caseId, jobId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a Terminate Job for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="jobId">Terminate Job identifier.</param>
        /// <returns>Task of ApiResponse (TerminateJob)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<TerminateJob>> GetCasemanagementCaseTerminateJobAsyncWithHttpInfo (string caseId, string jobId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->GetCasemanagementCaseTerminateJob");
            
            // verify the required parameter 'jobId' is set
            if (jobId == null)
                throw new ApiException(400, "Missing required parameter 'jobId' when calling CaseManagementApi->GetCasemanagementCaseTerminateJob");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/terminate/jobs/{jobId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseTerminateJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseTerminateJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseTerminateJob: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<TerminateJob>(localVarStatusCode,
                localVarHeaders,
                (TerminateJob) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(TerminateJob)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Caseplan</returns>
        
        public Caseplan GetCasemanagementCaseplan (string caseplanId)
        {
             ApiResponse<Caseplan> localVarResponse = GetCasemanagementCaseplanWithHttpInfo(caseplanId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>ApiResponse of Caseplan</returns>
        
        public ApiResponse< Caseplan > GetCasemanagementCaseplanWithHttpInfo (string caseplanId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplan");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Caseplan>(localVarStatusCode,
                localVarHeaders,
                (Caseplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Caseplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of Caseplan</returns>
        
        public async System.Threading.Tasks.Task<Caseplan> GetCasemanagementCaseplanAsync (string caseplanId)
        {
             ApiResponse<Caseplan> localVarResponse = await GetCasemanagementCaseplanAsyncWithHttpInfo(caseplanId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of ApiResponse (Caseplan)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Caseplan>> GetCasemanagementCaseplanAsyncWithHttpInfo (string caseplanId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplan");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Caseplan>(localVarStatusCode,
                localVarHeaders,
                (Caseplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Caseplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Caseplan</returns>
        
        public Caseplan GetCasemanagementCaseplanVersion (string caseplanId, string versionId)
        {
             ApiResponse<Caseplan> localVarResponse = GetCasemanagementCaseplanVersionWithHttpInfo(caseplanId, versionId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>ApiResponse of Caseplan</returns>
        
        public ApiResponse< Caseplan > GetCasemanagementCaseplanVersionWithHttpInfo (string caseplanId, string versionId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersion");
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersion");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersion: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersion: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersion: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Caseplan>(localVarStatusCode,
                localVarHeaders,
                (Caseplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Caseplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of Caseplan</returns>
        
        public async System.Threading.Tasks.Task<Caseplan> GetCasemanagementCaseplanVersionAsync (string caseplanId, string versionId)
        {
             ApiResponse<Caseplan> localVarResponse = await GetCasemanagementCaseplanVersionAsyncWithHttpInfo(caseplanId, versionId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of ApiResponse (Caseplan)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Caseplan>> GetCasemanagementCaseplanVersionAsyncWithHttpInfo (string caseplanId, string versionId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersion");
            
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersion");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersion: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersion: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersion: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Caseplan>(localVarStatusCode,
                localVarHeaders,
                (Caseplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Caseplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get the data schemas for a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>CaseplanDataSchemaListing</returns>
        
        public CaseplanDataSchemaListing GetCasemanagementCaseplanVersionDataschemas (string caseplanId, string versionId)
        {
             ApiResponse<CaseplanDataSchemaListing> localVarResponse = GetCasemanagementCaseplanVersionDataschemasWithHttpInfo(caseplanId, versionId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get the data schemas for a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>ApiResponse of CaseplanDataSchemaListing</returns>
        
        public ApiResponse< CaseplanDataSchemaListing > GetCasemanagementCaseplanVersionDataschemasWithHttpInfo (string caseplanId, string versionId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionDataschemas");
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionDataschemas");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/dataschemas";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionDataschemas: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionDataschemas: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionDataschemas: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanDataSchemaListing>(localVarStatusCode,
                localVarHeaders,
                (CaseplanDataSchemaListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanDataSchemaListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get the data schemas for a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of CaseplanDataSchemaListing</returns>
        
        public async System.Threading.Tasks.Task<CaseplanDataSchemaListing> GetCasemanagementCaseplanVersionDataschemasAsync (string caseplanId, string versionId)
        {
             ApiResponse<CaseplanDataSchemaListing> localVarResponse = await GetCasemanagementCaseplanVersionDataschemasAsyncWithHttpInfo(caseplanId, versionId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get the data schemas for a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of ApiResponse (CaseplanDataSchemaListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseplanDataSchemaListing>> GetCasemanagementCaseplanVersionDataschemasAsyncWithHttpInfo (string caseplanId, string versionId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionDataschemas");
            
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionDataschemas");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/dataschemas";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionDataschemas: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionDataschemas: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionDataschemas: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanDataSchemaListing>(localVarStatusCode,
                localVarHeaders,
                (CaseplanDataSchemaListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanDataSchemaListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get the intake settings for a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>IntakeSettingsListing</returns>
        
        public IntakeSettingsListing GetCasemanagementCaseplanVersionIntakesettings (string caseplanId, string versionId)
        {
             ApiResponse<IntakeSettingsListing> localVarResponse = GetCasemanagementCaseplanVersionIntakesettingsWithHttpInfo(caseplanId, versionId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get the intake settings for a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>ApiResponse of IntakeSettingsListing</returns>
        
        public ApiResponse< IntakeSettingsListing > GetCasemanagementCaseplanVersionIntakesettingsWithHttpInfo (string caseplanId, string versionId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionIntakesettings");
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionIntakesettings");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/intakesettings";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionIntakesettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionIntakesettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionIntakesettings: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<IntakeSettingsListing>(localVarStatusCode,
                localVarHeaders,
                (IntakeSettingsListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(IntakeSettingsListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get the intake settings for a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of IntakeSettingsListing</returns>
        
        public async System.Threading.Tasks.Task<IntakeSettingsListing> GetCasemanagementCaseplanVersionIntakesettingsAsync (string caseplanId, string versionId)
        {
             ApiResponse<IntakeSettingsListing> localVarResponse = await GetCasemanagementCaseplanVersionIntakesettingsAsyncWithHttpInfo(caseplanId, versionId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get the intake settings for a Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <returns>Task of ApiResponse (IntakeSettingsListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<IntakeSettingsListing>> GetCasemanagementCaseplanVersionIntakesettingsAsyncWithHttpInfo (string caseplanId, string versionId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionIntakesettings");
            
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionIntakesettings");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/intakesettings";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionIntakesettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionIntakesettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionIntakesettings: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<IntakeSettingsListing>(localVarStatusCode,
                localVarHeaders,
                (IntakeSettingsListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(IntakeSettingsListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a Stageplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Stageplan</returns>
        
        public Stageplan GetCasemanagementCaseplanVersionStageplan (string caseplanId, string versionId, string stageplanId, List<string> expands = null)
        {
             ApiResponse<Stageplan> localVarResponse = GetCasemanagementCaseplanVersionStageplanWithHttpInfo(caseplanId, versionId, stageplanId, expands);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a Stageplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>ApiResponse of Stageplan</returns>
        
        public ApiResponse< Stageplan > GetCasemanagementCaseplanVersionStageplanWithHttpInfo (string caseplanId, string versionId, string stageplanId, List<string> expands = null)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplan");
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplan");
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplan");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans/{stageplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));

            // Query params
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stageplan>(localVarStatusCode,
                localVarHeaders,
                (Stageplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stageplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a Stageplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of Stageplan</returns>
        
        public async System.Threading.Tasks.Task<Stageplan> GetCasemanagementCaseplanVersionStageplanAsync (string caseplanId, string versionId, string stageplanId, List<string> expands = null)
        {
             ApiResponse<Stageplan> localVarResponse = await GetCasemanagementCaseplanVersionStageplanAsyncWithHttpInfo(caseplanId, versionId, stageplanId, expands);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a Stageplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of ApiResponse (Stageplan)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Stageplan>> GetCasemanagementCaseplanVersionStageplanAsyncWithHttpInfo (string caseplanId, string versionId, string stageplanId, List<string> expands = null)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplan");
            
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplan");
            
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplan");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans/{stageplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));

            // Query params
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stageplan>(localVarStatusCode,
                localVarHeaders,
                (Stageplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stageplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a Stepplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Stepplan</returns>
        
        public Stepplan GetCasemanagementCaseplanVersionStageplanStepplan (string caseplanId, string versionId, string stageplanId, string stepplanId, List<string> expands = null)
        {
             ApiResponse<Stepplan> localVarResponse = GetCasemanagementCaseplanVersionStageplanStepplanWithHttpInfo(caseplanId, versionId, stageplanId, stepplanId, expands);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a Stepplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>ApiResponse of Stepplan</returns>
        
        public ApiResponse< Stepplan > GetCasemanagementCaseplanVersionStageplanStepplanWithHttpInfo (string caseplanId, string versionId, string stageplanId, string stepplanId, List<string> expands = null)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplan");
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplan");
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplan");
            // verify the required parameter 'stepplanId' is set
            if (stepplanId == null)
                throw new ApiException(400, "Missing required parameter 'stepplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplan");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans/{stageplanId}/stepplans/{stepplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));
            if (stepplanId != null) localVarPathParams.Add("stepplanId", this.Configuration.ApiClient.ParameterToString(stepplanId));

            // Query params
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplanStepplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionStageplanStepplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplanStepplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stepplan>(localVarStatusCode,
                localVarHeaders,
                (Stepplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stepplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a Stepplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of Stepplan</returns>
        
        public async System.Threading.Tasks.Task<Stepplan> GetCasemanagementCaseplanVersionStageplanStepplanAsync (string caseplanId, string versionId, string stageplanId, string stepplanId, List<string> expands = null)
        {
             ApiResponse<Stepplan> localVarResponse = await GetCasemanagementCaseplanVersionStageplanStepplanAsyncWithHttpInfo(caseplanId, versionId, stageplanId, stepplanId, expands);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a Stepplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of ApiResponse (Stepplan)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Stepplan>> GetCasemanagementCaseplanVersionStageplanStepplanAsyncWithHttpInfo (string caseplanId, string versionId, string stageplanId, string stepplanId, List<string> expands = null)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplan");
            
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplan");
            
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplan");
            
            // verify the required parameter 'stepplanId' is set
            if (stepplanId == null)
                throw new ApiException(400, "Missing required parameter 'stepplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplan");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans/{stageplanId}/stepplans/{stepplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));
            if (stepplanId != null) localVarPathParams.Add("stepplanId", this.Configuration.ApiClient.ParameterToString(stepplanId));

            // Query params
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplanStepplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionStageplanStepplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplanStepplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stepplan>(localVarStatusCode,
                localVarHeaders,
                (Stepplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stepplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a list of Stepplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>StepplanListing</returns>
        
        public StepplanListing GetCasemanagementCaseplanVersionStageplanStepplans (string caseplanId, string versionId, string stageplanId, string after = null, int? pageSize = null, List<string> expands = null)
        {
             ApiResponse<StepplanListing> localVarResponse = GetCasemanagementCaseplanVersionStageplanStepplansWithHttpInfo(caseplanId, versionId, stageplanId, after, pageSize, expands);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of Stepplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>ApiResponse of StepplanListing</returns>
        
        public ApiResponse< StepplanListing > GetCasemanagementCaseplanVersionStageplanStepplansWithHttpInfo (string caseplanId, string versionId, string stageplanId, string after = null, int? pageSize = null, List<string> expands = null)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplans");
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplans");
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplans");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans/{stageplanId}/stepplans";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplanStepplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionStageplanStepplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplanStepplans: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<StepplanListing>(localVarStatusCode,
                localVarHeaders,
                (StepplanListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(StepplanListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a list of Stepplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of StepplanListing</returns>
        
        public async System.Threading.Tasks.Task<StepplanListing> GetCasemanagementCaseplanVersionStageplanStepplansAsync (string caseplanId, string versionId, string stageplanId, string after = null, int? pageSize = null, List<string> expands = null)
        {
             ApiResponse<StepplanListing> localVarResponse = await GetCasemanagementCaseplanVersionStageplanStepplansAsyncWithHttpInfo(caseplanId, versionId, stageplanId, after, pageSize, expands);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a list of Stepplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of ApiResponse (StepplanListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<StepplanListing>> GetCasemanagementCaseplanVersionStageplanStepplansAsyncWithHttpInfo (string caseplanId, string versionId, string stageplanId, string after = null, int? pageSize = null, List<string> expands = null)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplans");
            
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplans");
            
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplanStepplans");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans/{stageplanId}/stepplans";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplanStepplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionStageplanStepplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplanStepplans: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<StepplanListing>(localVarStatusCode,
                localVarHeaders,
                (StepplanListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(StepplanListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a list of Stageplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>StageplanListing</returns>
        
        public StageplanListing GetCasemanagementCaseplanVersionStageplans (string caseplanId, string versionId, string after = null, int? pageSize = null, List<string> expands = null)
        {
             ApiResponse<StageplanListing> localVarResponse = GetCasemanagementCaseplanVersionStageplansWithHttpInfo(caseplanId, versionId, after, pageSize, expands);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of Stageplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>ApiResponse of StageplanListing</returns>
        
        public ApiResponse< StageplanListing > GetCasemanagementCaseplanVersionStageplansWithHttpInfo (string caseplanId, string versionId, string after = null, int? pageSize = null, List<string> expands = null)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplans");
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplans");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionStageplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplans: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<StageplanListing>(localVarStatusCode,
                localVarHeaders,
                (StageplanListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(StageplanListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a list of Stageplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of StageplanListing</returns>
        
        public async System.Threading.Tasks.Task<StageplanListing> GetCasemanagementCaseplanVersionStageplansAsync (string caseplanId, string versionId, string after = null, int? pageSize = null, List<string> expands = null)
        {
             ApiResponse<StageplanListing> localVarResponse = await GetCasemanagementCaseplanVersionStageplansAsyncWithHttpInfo(caseplanId, versionId, after, pageSize, expands);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a list of Stageplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="versionId">Caseplan version identifier.</param>
        /// <param name="after">Cursor that points to the end of the previously returned page. (optional)</param>
        /// <param name="pageSize">Number of entities to return. Maximum is 200. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of ApiResponse (StageplanListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<StageplanListing>> GetCasemanagementCaseplanVersionStageplansAsyncWithHttpInfo (string caseplanId, string versionId, string after = null, int? pageSize = null, List<string> expands = null)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplans");
            
            // verify the required parameter 'versionId' is set
            if (versionId == null)
                throw new ApiException(400, "Missing required parameter 'versionId' when calling CaseManagementApi->GetCasemanagementCaseplanVersionStageplans");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions/{versionId}/stageplans";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (versionId != null) localVarPathParams.Add("versionId", this.Configuration.ApiClient.ParameterToString(versionId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplanVersionStageplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplanVersionStageplans: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<StageplanListing>(localVarStatusCode,
                localVarHeaders,
                (StageplanListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(StageplanListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a list of Caseplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="after">Cursor that points to the end of the previously returned set of Caseplans. (optional)</param>
        /// <param name="pageSize">Number of Caseplans to return. Maximum is 200. (optional)</param>
        /// <param name="customerIntentId">Filter by customer intent. (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <returns>CaseplanListing</returns>
        
        public CaseplanListing GetCasemanagementCaseplans (string after = null, int? pageSize = null, string customerIntentId = null, string divisionIds = null)
        {
             ApiResponse<CaseplanListing> localVarResponse = GetCasemanagementCaseplansWithHttpInfo(after, pageSize, customerIntentId, divisionIds);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of Caseplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="after">Cursor that points to the end of the previously returned set of Caseplans. (optional)</param>
        /// <param name="pageSize">Number of Caseplans to return. Maximum is 200. (optional)</param>
        /// <param name="customerIntentId">Filter by customer intent. (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <returns>ApiResponse of CaseplanListing</returns>
        
        public ApiResponse< CaseplanListing > GetCasemanagementCaseplansWithHttpInfo (string after = null, int? pageSize = null, string customerIntentId = null, string divisionIds = null)
        { 

            var localVarPath = "/api/v2/casemanagement/caseplans";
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
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));
            if (customerIntentId != null) localVarQueryParams.Add(new Tuple<string, string>("customerIntentId", this.Configuration.ApiClient.ParameterToString(customerIntentId)));
            if (divisionIds != null) localVarQueryParams.Add(new Tuple<string, string>("divisionIds", this.Configuration.ApiClient.ParameterToString(divisionIds)));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplans: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanListing>(localVarStatusCode,
                localVarHeaders,
                (CaseplanListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a list of Caseplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="after">Cursor that points to the end of the previously returned set of Caseplans. (optional)</param>
        /// <param name="pageSize">Number of Caseplans to return. Maximum is 200. (optional)</param>
        /// <param name="customerIntentId">Filter by customer intent. (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <returns>Task of CaseplanListing</returns>
        
        public async System.Threading.Tasks.Task<CaseplanListing> GetCasemanagementCaseplansAsync (string after = null, int? pageSize = null, string customerIntentId = null, string divisionIds = null)
        {
             ApiResponse<CaseplanListing> localVarResponse = await GetCasemanagementCaseplansAsyncWithHttpInfo(after, pageSize, customerIntentId, divisionIds);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a list of Caseplans. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="after">Cursor that points to the end of the previously returned set of Caseplans. (optional)</param>
        /// <param name="pageSize">Number of Caseplans to return. Maximum is 200. (optional)</param>
        /// <param name="customerIntentId">Filter by customer intent. (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <returns>Task of ApiResponse (CaseplanListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseplanListing>> GetCasemanagementCaseplansAsyncWithHttpInfo (string after = null, int? pageSize = null, string customerIntentId = null, string divisionIds = null)
        { 

            var localVarPath = "/api/v2/casemanagement/caseplans";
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
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));
            if (customerIntentId != null) localVarQueryParams.Add(new Tuple<string, string>("customerIntentId", this.Configuration.ApiClient.ParameterToString(customerIntentId)));
            if (divisionIds != null) localVarQueryParams.Add(new Tuple<string, string>("divisionIds", this.Configuration.ApiClient.ParameterToString(divisionIds)));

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCaseplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCaseplans: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanListing>(localVarStatusCode,
                localVarHeaders,
                (CaseplanListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a list of Cases for an External Contact. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="externalContactId">External contact identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of Cases. (optional)</param>
        /// <param name="pageSize">Number of Cases to return (maximum 200). (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>CaseListing</returns>
        
        public CaseListing GetCasemanagementCasesExternalcontact (string externalContactId, string after = null, int? pageSize = null, string divisionIds = null, List<string> expands = null)
        {
             ApiResponse<CaseListing> localVarResponse = GetCasemanagementCasesExternalcontactWithHttpInfo(externalContactId, after, pageSize, divisionIds, expands);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a list of Cases for an External Contact. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="externalContactId">External contact identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of Cases. (optional)</param>
        /// <param name="pageSize">Number of Cases to return (maximum 200). (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>ApiResponse of CaseListing</returns>
        
        public ApiResponse< CaseListing > GetCasemanagementCasesExternalcontactWithHttpInfo (string externalContactId, string after = null, int? pageSize = null, string divisionIds = null, List<string> expands = null)
        { 
            // verify the required parameter 'externalContactId' is set
            if (externalContactId == null)
                throw new ApiException(400, "Missing required parameter 'externalContactId' when calling CaseManagementApi->GetCasemanagementCasesExternalcontact");

            var localVarPath = "/api/v2/casemanagement/cases/externalcontacts/{externalContactId}";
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
            if (externalContactId != null) localVarPathParams.Add("externalContactId", this.Configuration.ApiClient.ParameterToString(externalContactId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));
            if (divisionIds != null) localVarQueryParams.Add(new Tuple<string, string>("divisionIds", this.Configuration.ApiClient.ParameterToString(divisionIds)));
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesExternalcontact: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCasesExternalcontact: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesExternalcontact: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseListing>(localVarStatusCode,
                localVarHeaders,
                (CaseListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a list of Cases for an External Contact. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="externalContactId">External contact identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of Cases. (optional)</param>
        /// <param name="pageSize">Number of Cases to return (maximum 200). (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of CaseListing</returns>
        
        public async System.Threading.Tasks.Task<CaseListing> GetCasemanagementCasesExternalcontactAsync (string externalContactId, string after = null, int? pageSize = null, string divisionIds = null, List<string> expands = null)
        {
             ApiResponse<CaseListing> localVarResponse = await GetCasemanagementCasesExternalcontactAsyncWithHttpInfo(externalContactId, after, pageSize, divisionIds, expands);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a list of Cases for an External Contact. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="externalContactId">External contact identifier.</param>
        /// <param name="after">Cursor pointing to the end of the previously returned page of Cases. (optional)</param>
        /// <param name="pageSize">Number of Cases to return (maximum 200). (optional)</param>
        /// <param name="divisionIds">Filter by divisions. (optional)</param>
        /// <param name="expands">Fields to expand. (optional)</param>
        /// <returns>Task of ApiResponse (CaseListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseListing>> GetCasemanagementCasesExternalcontactAsyncWithHttpInfo (string externalContactId, string after = null, int? pageSize = null, string divisionIds = null, List<string> expands = null)
        { 
            // verify the required parameter 'externalContactId' is set
            if (externalContactId == null)
                throw new ApiException(400, "Missing required parameter 'externalContactId' when calling CaseManagementApi->GetCasemanagementCasesExternalcontact");
            

            var localVarPath = "/api/v2/casemanagement/cases/externalcontacts/{externalContactId}";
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
            if (externalContactId != null) localVarPathParams.Add("externalContactId", this.Configuration.ApiClient.ParameterToString(externalContactId));

            // Query params
            if (after != null) localVarQueryParams.Add(new Tuple<string, string>("after", this.Configuration.ApiClient.ParameterToString(after)));
            if (pageSize != null) localVarQueryParams.Add(new Tuple<string, string>("pageSize", this.Configuration.ApiClient.ParameterToString(pageSize)));
            if (divisionIds != null) localVarQueryParams.Add(new Tuple<string, string>("divisionIds", this.Configuration.ApiClient.ParameterToString(divisionIds)));
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesExternalcontact: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCasesExternalcontact: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesExternalcontact: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseListing>(localVarStatusCode,
                localVarHeaders,
                (CaseListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a case query job by id 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>CaseQueryJobResponse</returns>
        
        public CaseQueryJobResponse GetCasemanagementCasesQueryJob (string jobId)
        {
             ApiResponse<CaseQueryJobResponse> localVarResponse = GetCasemanagementCasesQueryJobWithHttpInfo(jobId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a case query job by id 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>ApiResponse of CaseQueryJobResponse</returns>
        
        public ApiResponse< CaseQueryJobResponse > GetCasemanagementCasesQueryJobWithHttpInfo (string jobId)
        { 
            // verify the required parameter 'jobId' is set
            if (jobId == null)
                throw new ApiException(400, "Missing required parameter 'jobId' when calling CaseManagementApi->GetCasemanagementCasesQueryJob");

            var localVarPath = "/api/v2/casemanagement/cases/query/jobs/{jobId}";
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesQueryJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCasesQueryJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesQueryJob: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseQueryJobResponse>(localVarStatusCode,
                localVarHeaders,
                (CaseQueryJobResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseQueryJobResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a case query job by id 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>Task of CaseQueryJobResponse</returns>
        
        public async System.Threading.Tasks.Task<CaseQueryJobResponse> GetCasemanagementCasesQueryJobAsync (string jobId)
        {
             ApiResponse<CaseQueryJobResponse> localVarResponse = await GetCasemanagementCasesQueryJobAsyncWithHttpInfo(jobId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a case query job by id 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>Task of ApiResponse (CaseQueryJobResponse)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseQueryJobResponse>> GetCasemanagementCasesQueryJobAsyncWithHttpInfo (string jobId)
        { 
            // verify the required parameter 'jobId' is set
            if (jobId == null)
                throw new ApiException(400, "Missing required parameter 'jobId' when calling CaseManagementApi->GetCasemanagementCasesQueryJob");
            

            var localVarPath = "/api/v2/casemanagement/cases/query/jobs/{jobId}";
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesQueryJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCasesQueryJob: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesQueryJob: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseQueryJobResponse>(localVarStatusCode,
                localVarHeaders,
                (CaseQueryJobResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseQueryJobResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get results for a case query job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>CaseQueryJobResultsResponse</returns>
        
        public CaseQueryJobResultsResponse GetCasemanagementCasesQueryJobResults (string jobId)
        {
             ApiResponse<CaseQueryJobResultsResponse> localVarResponse = GetCasemanagementCasesQueryJobResultsWithHttpInfo(jobId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get results for a case query job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>ApiResponse of CaseQueryJobResultsResponse</returns>
        
        public ApiResponse< CaseQueryJobResultsResponse > GetCasemanagementCasesQueryJobResultsWithHttpInfo (string jobId)
        { 
            // verify the required parameter 'jobId' is set
            if (jobId == null)
                throw new ApiException(400, "Missing required parameter 'jobId' when calling CaseManagementApi->GetCasemanagementCasesQueryJobResults");

            var localVarPath = "/api/v2/casemanagement/cases/query/jobs/{jobId}/results";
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesQueryJobResults: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCasesQueryJobResults: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesQueryJobResults: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseQueryJobResultsResponse>(localVarStatusCode,
                localVarHeaders,
                (CaseQueryJobResultsResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseQueryJobResultsResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get results for a case query job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>Task of CaseQueryJobResultsResponse</returns>
        
        public async System.Threading.Tasks.Task<CaseQueryJobResultsResponse> GetCasemanagementCasesQueryJobResultsAsync (string jobId)
        {
             ApiResponse<CaseQueryJobResultsResponse> localVarResponse = await GetCasemanagementCasesQueryJobResultsAsyncWithHttpInfo(jobId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get results for a case query job 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="jobId">Job ID</param>
        /// <returns>Task of ApiResponse (CaseQueryJobResultsResponse)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseQueryJobResultsResponse>> GetCasemanagementCasesQueryJobResultsAsyncWithHttpInfo (string jobId)
        { 
            // verify the required parameter 'jobId' is set
            if (jobId == null)
                throw new ApiException(400, "Missing required parameter 'jobId' when calling CaseManagementApi->GetCasemanagementCasesQueryJobResults");
            

            var localVarPath = "/api/v2/casemanagement/cases/query/jobs/{jobId}/results";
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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesQueryJobResults: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCasesQueryJobResults: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesQueryJobResults: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseQueryJobResultsResponse>(localVarStatusCode,
                localVarHeaders,
                (CaseQueryJobResultsResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseQueryJobResultsResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Get a Case by reference. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="referenceId">Case reference.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Case</returns>
        
        public Case GetCasemanagementCasesReference (string referenceId, List<string> expands = null)
        {
             ApiResponse<Case> localVarResponse = GetCasemanagementCasesReferenceWithHttpInfo(referenceId, expands);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Get a Case by reference. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="referenceId">Case reference.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>ApiResponse of Case</returns>
        
        public ApiResponse< Case > GetCasemanagementCasesReferenceWithHttpInfo (string referenceId, List<string> expands = null)
        { 
            // verify the required parameter 'referenceId' is set
            if (referenceId == null)
                throw new ApiException(400, "Missing required parameter 'referenceId' when calling CaseManagementApi->GetCasemanagementCasesReference");

            var localVarPath = "/api/v2/casemanagement/cases/references/{referenceId}";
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
            if (referenceId != null) localVarPathParams.Add("referenceId", this.Configuration.ApiClient.ParameterToString(referenceId));

            // Query params
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesReference: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCasesReference: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesReference: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Get a Case by reference. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="referenceId">Case reference.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Task of Case</returns>
        
        public async System.Threading.Tasks.Task<Case> GetCasemanagementCasesReferenceAsync (string referenceId, List<string> expands = null)
        {
             ApiResponse<Case> localVarResponse = await GetCasemanagementCasesReferenceAsyncWithHttpInfo(referenceId, expands);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Get a Case by reference. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="referenceId">Case reference.</param>
        /// <param name="expands">Attributes to expand. Comma-separated if more than one. (optional)</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Case>> GetCasemanagementCasesReferenceAsyncWithHttpInfo (string referenceId, List<string> expands = null)
        { 
            // verify the required parameter 'referenceId' is set
            if (referenceId == null)
                throw new ApiException(400, "Missing required parameter 'referenceId' when calling CaseManagementApi->GetCasemanagementCasesReference");
            

            var localVarPath = "/api/v2/casemanagement/cases/references/{referenceId}";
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
            if (referenceId != null) localVarPathParams.Add("referenceId", this.Configuration.ApiClient.ParameterToString(referenceId));

            // Query params
            if (expands != null) expands.ForEach(obj => { localVarQueryParams.Add(new Tuple<string, string>("expands", this.Configuration.ApiClient.ParameterToString(obj))); });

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
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesReference: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling GetCasemanagementCasesReference: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling GetCasemanagementCasesReference: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update the due date of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Due date update.</param>
        /// <returns>Case</returns>
        
        public Case PatchCasemanagementCaseDatedue (string caseId, CaseDateDueUpdate body)
        {
             ApiResponse<Case> localVarResponse = PatchCasemanagementCaseDatedueWithHttpInfo(caseId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update the due date of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Due date update.</param>
        /// <returns>ApiResponse of Case</returns>
        
        public ApiResponse< Case > PatchCasemanagementCaseDatedueWithHttpInfo (string caseId, CaseDateDueUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseDatedue");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseDatedue");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/datedue";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseDatedue: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseDatedue: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseDatedue: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update the due date of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Due date update.</param>
        /// <returns>Task of Case</returns>
        
        public async System.Threading.Tasks.Task<Case> PatchCasemanagementCaseDatedueAsync (string caseId, CaseDateDueUpdate body)
        {
             ApiResponse<Case> localVarResponse = await PatchCasemanagementCaseDatedueAsyncWithHttpInfo(caseId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update the due date of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Due date update.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCaseDatedueAsyncWithHttpInfo (string caseId, CaseDateDueUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseDatedue");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseDatedue");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/datedue";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseDatedue: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseDatedue: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseDatedue: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update the description of a Case. 
        /// 
        /// PatchCasemanagementCaseDescription is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Description update.</param>
        /// <returns>Case</returns>
        
        public Case PatchCasemanagementCaseDescription (string caseId, CaseDescriptionUpdate body)
        {
             ApiResponse<Case> localVarResponse = PatchCasemanagementCaseDescriptionWithHttpInfo(caseId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update the description of a Case. 
        /// 
        /// PatchCasemanagementCaseDescription is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Description update.</param>
        /// <returns>ApiResponse of Case</returns>
        
        public ApiResponse< Case > PatchCasemanagementCaseDescriptionWithHttpInfo (string caseId, CaseDescriptionUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseDescription");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseDescription");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/description";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseDescription: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseDescription: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseDescription: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update the description of a Case. 
        /// 
        /// PatchCasemanagementCaseDescription is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Description update.</param>
        /// <returns>Task of Case</returns>
        
        public async System.Threading.Tasks.Task<Case> PatchCasemanagementCaseDescriptionAsync (string caseId, CaseDescriptionUpdate body)
        {
             ApiResponse<Case> localVarResponse = await PatchCasemanagementCaseDescriptionAsyncWithHttpInfo(caseId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update the description of a Case. 
        /// 
        /// PatchCasemanagementCaseDescription is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Description update.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCaseDescriptionAsyncWithHttpInfo (string caseId, CaseDescriptionUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseDescription");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseDescription");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/description";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseDescription: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseDescription: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseDescription: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update the external identifier of a Case. 
        /// 
        /// PatchCasemanagementCaseExternalid is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">External identifier update.</param>
        /// <returns>Case</returns>
        
        public Case PatchCasemanagementCaseExternalid (string caseId, CaseExternalIdUpdate body)
        {
             ApiResponse<Case> localVarResponse = PatchCasemanagementCaseExternalidWithHttpInfo(caseId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update the external identifier of a Case. 
        /// 
        /// PatchCasemanagementCaseExternalid is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">External identifier update.</param>
        /// <returns>ApiResponse of Case</returns>
        
        public ApiResponse< Case > PatchCasemanagementCaseExternalidWithHttpInfo (string caseId, CaseExternalIdUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseExternalid");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseExternalid");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/externalid";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseExternalid: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseExternalid: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseExternalid: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update the external identifier of a Case. 
        /// 
        /// PatchCasemanagementCaseExternalid is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">External identifier update.</param>
        /// <returns>Task of Case</returns>
        
        public async System.Threading.Tasks.Task<Case> PatchCasemanagementCaseExternalidAsync (string caseId, CaseExternalIdUpdate body)
        {
             ApiResponse<Case> localVarResponse = await PatchCasemanagementCaseExternalidAsyncWithHttpInfo(caseId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update the external identifier of a Case. 
        /// 
        /// PatchCasemanagementCaseExternalid is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">External identifier update.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCaseExternalidAsyncWithHttpInfo (string caseId, CaseExternalIdUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseExternalid");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseExternalid");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/externalid";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseExternalid: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseExternalid: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseExternalid: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update the ownerId of a Case 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">OwnerId</param>
        /// <returns>Case</returns>
        
        public Case PatchCasemanagementCaseOwner (string caseId, CaseOwnerUpdate body)
        {
             ApiResponse<Case> localVarResponse = PatchCasemanagementCaseOwnerWithHttpInfo(caseId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update the ownerId of a Case 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">OwnerId</param>
        /// <returns>ApiResponse of Case</returns>
        
        public ApiResponse< Case > PatchCasemanagementCaseOwnerWithHttpInfo (string caseId, CaseOwnerUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseOwner");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseOwner");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/owner";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseOwner: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseOwner: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseOwner: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update the ownerId of a Case 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">OwnerId</param>
        /// <returns>Task of Case</returns>
        
        public async System.Threading.Tasks.Task<Case> PatchCasemanagementCaseOwnerAsync (string caseId, CaseOwnerUpdate body)
        {
             ApiResponse<Case> localVarResponse = await PatchCasemanagementCaseOwnerAsyncWithHttpInfo(caseId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update the ownerId of a Case 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">OwnerId</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCaseOwnerAsyncWithHttpInfo (string caseId, CaseOwnerUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseOwner");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseOwner");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/owner";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseOwner: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseOwner: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseOwner: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update priority of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Priority update.</param>
        /// <returns>Case</returns>
        
        public Case PatchCasemanagementCasePriority (string caseId, CasePriorityUpdate body)
        {
             ApiResponse<Case> localVarResponse = PatchCasemanagementCasePriorityWithHttpInfo(caseId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update priority of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Priority update.</param>
        /// <returns>ApiResponse of Case</returns>
        
        public ApiResponse< Case > PatchCasemanagementCasePriorityWithHttpInfo (string caseId, CasePriorityUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCasePriority");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCasePriority");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/priority";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCasePriority: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCasePriority: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCasePriority: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update priority of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Priority update.</param>
        /// <returns>Task of Case</returns>
        
        public async System.Threading.Tasks.Task<Case> PatchCasemanagementCasePriorityAsync (string caseId, CasePriorityUpdate body)
        {
             ApiResponse<Case> localVarResponse = await PatchCasemanagementCasePriorityAsyncWithHttpInfo(caseId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update priority of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Priority update.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCasePriorityAsyncWithHttpInfo (string caseId, CasePriorityUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCasePriority");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCasePriority");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/priority";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCasePriority: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCasePriority: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCasePriority: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update the attributes of a Stage. 
        /// 
        /// PatchCasemanagementCaseStage is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="body">Stage update.</param>
        /// <returns>Stage</returns>
        
        public Stage PatchCasemanagementCaseStage (string caseId, string stageId, StageUpdate body)
        {
             ApiResponse<Stage> localVarResponse = PatchCasemanagementCaseStageWithHttpInfo(caseId, stageId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update the attributes of a Stage. 
        /// 
        /// PatchCasemanagementCaseStage is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="body">Stage update.</param>
        /// <returns>ApiResponse of Stage</returns>
        
        public ApiResponse< Stage > PatchCasemanagementCaseStageWithHttpInfo (string caseId, string stageId, StageUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseStage");
            // verify the required parameter 'stageId' is set
            if (stageId == null)
                throw new ApiException(400, "Missing required parameter 'stageId' when calling CaseManagementApi->PatchCasemanagementCaseStage");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseStage");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/stages/{stageId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (stageId != null) localVarPathParams.Add("stageId", this.Configuration.ApiClient.ParameterToString(stageId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseStage: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseStage: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseStage: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stage>(localVarStatusCode,
                localVarHeaders,
                (Stage) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stage)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update the attributes of a Stage. 
        /// 
        /// PatchCasemanagementCaseStage is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="body">Stage update.</param>
        /// <returns>Task of Stage</returns>
        
        public async System.Threading.Tasks.Task<Stage> PatchCasemanagementCaseStageAsync (string caseId, string stageId, StageUpdate body)
        {
             ApiResponse<Stage> localVarResponse = await PatchCasemanagementCaseStageAsyncWithHttpInfo(caseId, stageId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update the attributes of a Stage. 
        /// 
        /// PatchCasemanagementCaseStage is a preview method and is subject to both breaking and non-breaking changes at any time without notice
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="stageId">Stage identifier.</param>
        /// <param name="body">Stage update.</param>
        /// <returns>Task of ApiResponse (Stage)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Stage>> PatchCasemanagementCaseStageAsyncWithHttpInfo (string caseId, string stageId, StageUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseStage");
            
            // verify the required parameter 'stageId' is set
            if (stageId == null)
                throw new ApiException(400, "Missing required parameter 'stageId' when calling CaseManagementApi->PatchCasemanagementCaseStage");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseStage");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/stages/{stageId}";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));
            if (stageId != null) localVarPathParams.Add("stageId", this.Configuration.ApiClient.ParameterToString(stageId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseStage: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseStage: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseStage: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stage>(localVarStatusCode,
                localVarHeaders,
                (Stage) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stage)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update summary of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Summary update.</param>
        /// <returns>Case</returns>
        
        public Case PatchCasemanagementCaseSummary (string caseId, CaseSummaryUpdate body)
        {
             ApiResponse<Case> localVarResponse = PatchCasemanagementCaseSummaryWithHttpInfo(caseId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update summary of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Summary update.</param>
        /// <returns>ApiResponse of Case</returns>
        
        public ApiResponse< Case > PatchCasemanagementCaseSummaryWithHttpInfo (string caseId, CaseSummaryUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseSummary");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseSummary");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/summary";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseSummary: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseSummary: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseSummary: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update summary of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Summary update.</param>
        /// <returns>Task of Case</returns>
        
        public async System.Threading.Tasks.Task<Case> PatchCasemanagementCaseSummaryAsync (string caseId, CaseSummaryUpdate body)
        {
             ApiResponse<Case> localVarResponse = await PatchCasemanagementCaseSummaryAsyncWithHttpInfo(caseId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update summary of a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Summary update.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Case>> PatchCasemanagementCaseSummaryAsyncWithHttpInfo (string caseId, CaseSummaryUpdate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PatchCasemanagementCaseSummary");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseSummary");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/summary";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseSummary: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseSummary: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseSummary: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update the attributes of a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Caseplan update.</param>
        /// <returns>Caseplan</returns>
        
        public Caseplan PatchCasemanagementCaseplan (string caseplanId, CaseplanUpdate body)
        {
             ApiResponse<Caseplan> localVarResponse = PatchCasemanagementCaseplanWithHttpInfo(caseplanId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update the attributes of a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Caseplan update.</param>
        /// <returns>ApiResponse of Caseplan</returns>
        
        public ApiResponse< Caseplan > PatchCasemanagementCaseplanWithHttpInfo (string caseplanId, CaseplanUpdate body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PatchCasemanagementCaseplan");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseplan");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Caseplan>(localVarStatusCode,
                localVarHeaders,
                (Caseplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Caseplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update the attributes of a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Caseplan update.</param>
        /// <returns>Task of Caseplan</returns>
        
        public async System.Threading.Tasks.Task<Caseplan> PatchCasemanagementCaseplanAsync (string caseplanId, CaseplanUpdate body)
        {
             ApiResponse<Caseplan> localVarResponse = await PatchCasemanagementCaseplanAsyncWithHttpInfo(caseplanId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update the attributes of a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Caseplan update.</param>
        /// <returns>Task of ApiResponse (Caseplan)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Caseplan>> PatchCasemanagementCaseplanAsyncWithHttpInfo (string caseplanId, CaseplanUpdate body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PatchCasemanagementCaseplan");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseplan");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Caseplan>(localVarStatusCode,
                localVarHeaders,
                (Caseplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Caseplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update the attributes of a Stageplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan update.</param>
        /// <returns>Stageplan</returns>
        
        public Stageplan PatchCasemanagementCaseplanStageplan (string caseplanId, string stageplanId, StageplanUpdate body)
        {
             ApiResponse<Stageplan> localVarResponse = PatchCasemanagementCaseplanStageplanWithHttpInfo(caseplanId, stageplanId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update the attributes of a Stageplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan update.</param>
        /// <returns>ApiResponse of Stageplan</returns>
        
        public ApiResponse< Stageplan > PatchCasemanagementCaseplanStageplanWithHttpInfo (string caseplanId, string stageplanId, StageplanUpdate body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplan");
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplan");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplan");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplanStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseplanStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplanStageplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stageplan>(localVarStatusCode,
                localVarHeaders,
                (Stageplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stageplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update the attributes of a Stageplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan update.</param>
        /// <returns>Task of Stageplan</returns>
        
        public async System.Threading.Tasks.Task<Stageplan> PatchCasemanagementCaseplanStageplanAsync (string caseplanId, string stageplanId, StageplanUpdate body)
        {
             ApiResponse<Stageplan> localVarResponse = await PatchCasemanagementCaseplanStageplanAsyncWithHttpInfo(caseplanId, stageplanId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update the attributes of a Stageplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan update.</param>
        /// <returns>Task of ApiResponse (Stageplan)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Stageplan>> PatchCasemanagementCaseplanStageplanAsyncWithHttpInfo (string caseplanId, string stageplanId, StageplanUpdate body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplan");
            
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplan");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplan");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplanStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseplanStageplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplanStageplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stageplan>(localVarStatusCode,
                localVarHeaders,
                (Stageplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stageplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update the attributes of a Stepplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="body">Stepplan update.</param>
        /// <returns>Stepplan</returns>
        
        public Stepplan PatchCasemanagementCaseplanStageplanStepplan (string caseplanId, string stageplanId, string stepplanId, StepplanUpdate body)
        {
             ApiResponse<Stepplan> localVarResponse = PatchCasemanagementCaseplanStageplanStepplanWithHttpInfo(caseplanId, stageplanId, stepplanId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update the attributes of a Stepplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="body">Stepplan update.</param>
        /// <returns>ApiResponse of Stepplan</returns>
        
        public ApiResponse< Stepplan > PatchCasemanagementCaseplanStageplanStepplanWithHttpInfo (string caseplanId, string stageplanId, string stepplanId, StepplanUpdate body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplanStepplan");
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplanStepplan");
            // verify the required parameter 'stepplanId' is set
            if (stepplanId == null)
                throw new ApiException(400, "Missing required parameter 'stepplanId' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplanStepplan");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplanStepplan");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId}/stepplans/{stepplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));
            if (stepplanId != null) localVarPathParams.Add("stepplanId", this.Configuration.ApiClient.ParameterToString(stepplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplanStageplanStepplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseplanStageplanStepplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplanStageplanStepplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stepplan>(localVarStatusCode,
                localVarHeaders,
                (Stepplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stepplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update the attributes of a Stepplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="body">Stepplan update.</param>
        /// <returns>Task of Stepplan</returns>
        
        public async System.Threading.Tasks.Task<Stepplan> PatchCasemanagementCaseplanStageplanStepplanAsync (string caseplanId, string stageplanId, string stepplanId, StepplanUpdate body)
        {
             ApiResponse<Stepplan> localVarResponse = await PatchCasemanagementCaseplanStageplanStepplanAsyncWithHttpInfo(caseplanId, stageplanId, stepplanId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update the attributes of a Stepplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="stepplanId">Stepplan identifier.</param>
        /// <param name="body">Stepplan update.</param>
        /// <returns>Task of ApiResponse (Stepplan)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Stepplan>> PatchCasemanagementCaseplanStageplanStepplanAsyncWithHttpInfo (string caseplanId, string stageplanId, string stepplanId, StepplanUpdate body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplanStepplan");
            
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplanStepplan");
            
            // verify the required parameter 'stepplanId' is set
            if (stepplanId == null)
                throw new ApiException(400, "Missing required parameter 'stepplanId' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplanStepplan");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PatchCasemanagementCaseplanStageplanStepplan");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId}/stepplans/{stepplanId}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));
            if (stepplanId != null) localVarPathParams.Add("stepplanId", this.Configuration.ApiClient.ParameterToString(stepplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplanStageplanStepplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PatchCasemanagementCaseplanStageplanStepplan: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PatchCasemanagementCaseplanStageplanStepplan: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stepplan>(localVarStatusCode,
                localVarHeaders,
                (Stepplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stepplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Create a Case association. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Case association create request.</param>
        /// <returns>CaseAssociation</returns>
        
        public CaseAssociation PostCasemanagementCaseAssociations (string caseId, CaseAssociationCreate body)
        {
             ApiResponse<CaseAssociation> localVarResponse = PostCasemanagementCaseAssociationsWithHttpInfo(caseId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Create a Case association. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Case association create request.</param>
        /// <returns>ApiResponse of CaseAssociation</returns>
        
        public ApiResponse< CaseAssociation > PostCasemanagementCaseAssociationsWithHttpInfo (string caseId, CaseAssociationCreate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PostCasemanagementCaseAssociations");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseAssociations");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/associations";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseAssociations: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseAssociations: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseAssociations: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseAssociation>(localVarStatusCode,
                localVarHeaders,
                (CaseAssociation) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseAssociation)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Create a Case association. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Case association create request.</param>
        /// <returns>Task of CaseAssociation</returns>
        
        public async System.Threading.Tasks.Task<CaseAssociation> PostCasemanagementCaseAssociationsAsync (string caseId, CaseAssociationCreate body)
        {
             ApiResponse<CaseAssociation> localVarResponse = await PostCasemanagementCaseAssociationsAsyncWithHttpInfo(caseId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Create a Case association. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Case association create request.</param>
        /// <returns>Task of ApiResponse (CaseAssociation)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseAssociation>> PostCasemanagementCaseAssociationsAsyncWithHttpInfo (string caseId, CaseAssociationCreate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PostCasemanagementCaseAssociations");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseAssociations");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/associations";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseAssociations: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseAssociations: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseAssociations: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseAssociation>(localVarStatusCode,
                localVarHeaders,
                (CaseAssociation) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseAssociation)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Add a comment to a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Comment create request.</param>
        /// <returns>Comment</returns>
        
        public Comment PostCasemanagementCaseComments (string caseId, CommentCreate body)
        {
             ApiResponse<Comment> localVarResponse = PostCasemanagementCaseCommentsWithHttpInfo(caseId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Add a comment to a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Comment create request.</param>
        /// <returns>ApiResponse of Comment</returns>
        
        public ApiResponse< Comment > PostCasemanagementCaseCommentsWithHttpInfo (string caseId, CommentCreate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PostCasemanagementCaseComments");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseComments");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/comments";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseComments: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseComments: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseComments: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Comment>(localVarStatusCode,
                localVarHeaders,
                (Comment) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Comment)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Add a comment to a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Comment create request.</param>
        /// <returns>Task of Comment</returns>
        
        public async System.Threading.Tasks.Task<Comment> PostCasemanagementCaseCommentsAsync (string caseId, CommentCreate body)
        {
             ApiResponse<Comment> localVarResponse = await PostCasemanagementCaseCommentsAsyncWithHttpInfo(caseId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Add a comment to a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <param name="body">Comment create request.</param>
        /// <returns>Task of ApiResponse (Comment)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Comment>> PostCasemanagementCaseCommentsAsyncWithHttpInfo (string caseId, CommentCreate body)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PostCasemanagementCaseComments");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseComments");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/comments";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseComments: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseComments: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseComments: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Comment>(localVarStatusCode,
                localVarHeaders,
                (Comment) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Comment)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Create a Terminate Job for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>TerminateJob</returns>
        
        public TerminateJob PostCasemanagementCaseTerminateJobs (string caseId)
        {
             ApiResponse<TerminateJob> localVarResponse = PostCasemanagementCaseTerminateJobsWithHttpInfo(caseId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Create a Terminate Job for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>ApiResponse of TerminateJob</returns>
        
        public ApiResponse< TerminateJob > PostCasemanagementCaseTerminateJobsWithHttpInfo (string caseId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PostCasemanagementCaseTerminateJobs");

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/terminate/jobs";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseTerminateJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseTerminateJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseTerminateJobs: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<TerminateJob>(localVarStatusCode,
                localVarHeaders,
                (TerminateJob) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(TerminateJob)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Create a Terminate Job for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>Task of TerminateJob</returns>
        
        public async System.Threading.Tasks.Task<TerminateJob> PostCasemanagementCaseTerminateJobsAsync (string caseId)
        {
             ApiResponse<TerminateJob> localVarResponse = await PostCasemanagementCaseTerminateJobsAsyncWithHttpInfo(caseId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Create a Terminate Job for a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseId">Case identifier.</param>
        /// <returns>Task of ApiResponse (TerminateJob)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<TerminateJob>> PostCasemanagementCaseTerminateJobsAsyncWithHttpInfo (string caseId)
        { 
            // verify the required parameter 'caseId' is set
            if (caseId == null)
                throw new ApiException(400, "Missing required parameter 'caseId' when calling CaseManagementApi->PostCasemanagementCaseTerminateJobs");
            

            var localVarPath = "/api/v2/casemanagement/cases/{caseId}/terminate/jobs";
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
            if (caseId != null) localVarPathParams.Add("caseId", this.Configuration.ApiClient.ParameterToString(caseId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseTerminateJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseTerminateJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseTerminateJobs: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<TerminateJob>(localVarStatusCode,
                localVarHeaders,
                (TerminateJob) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(TerminateJob)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Add a data schema to a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>CaseplanDataSchema</returns>
        
        public CaseplanDataSchema PostCasemanagementCaseplanDataschemas (string caseplanId, CaseplanDataSchemaRequest body)
        {
             ApiResponse<CaseplanDataSchema> localVarResponse = PostCasemanagementCaseplanDataschemasWithHttpInfo(caseplanId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Add a data schema to a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>ApiResponse of CaseplanDataSchema</returns>
        
        public ApiResponse< CaseplanDataSchema > PostCasemanagementCaseplanDataschemasWithHttpInfo (string caseplanId, CaseplanDataSchemaRequest body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PostCasemanagementCaseplanDataschemas");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseplanDataschemas");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/dataschemas";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanDataschemas: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplanDataschemas: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanDataschemas: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanDataSchema>(localVarStatusCode,
                localVarHeaders,
                (CaseplanDataSchema) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanDataSchema)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Add a data schema to a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>Task of CaseplanDataSchema</returns>
        
        public async System.Threading.Tasks.Task<CaseplanDataSchema> PostCasemanagementCaseplanDataschemasAsync (string caseplanId, CaseplanDataSchemaRequest body)
        {
             ApiResponse<CaseplanDataSchema> localVarResponse = await PostCasemanagementCaseplanDataschemasAsyncWithHttpInfo(caseplanId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Add a data schema to a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>Task of ApiResponse (CaseplanDataSchema)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseplanDataSchema>> PostCasemanagementCaseplanDataschemasAsyncWithHttpInfo (string caseplanId, CaseplanDataSchemaRequest body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PostCasemanagementCaseplanDataschemas");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseplanDataschemas");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/dataschemas";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanDataschemas: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplanDataschemas: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanDataschemas: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanDataSchema>(localVarStatusCode,
                localVarHeaders,
                (CaseplanDataSchema) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanDataSchema)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Publish Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Caseplan</returns>
        
        public Caseplan PostCasemanagementCaseplanPublish (string caseplanId)
        {
             ApiResponse<Caseplan> localVarResponse = PostCasemanagementCaseplanPublishWithHttpInfo(caseplanId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Publish Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>ApiResponse of Caseplan</returns>
        
        public ApiResponse< Caseplan > PostCasemanagementCaseplanPublishWithHttpInfo (string caseplanId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PostCasemanagementCaseplanPublish");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/publish";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanPublish: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplanPublish: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanPublish: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Caseplan>(localVarStatusCode,
                localVarHeaders,
                (Caseplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Caseplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Publish Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of Caseplan</returns>
        
        public async System.Threading.Tasks.Task<Caseplan> PostCasemanagementCaseplanPublishAsync (string caseplanId)
        {
             ApiResponse<Caseplan> localVarResponse = await PostCasemanagementCaseplanPublishAsyncWithHttpInfo(caseplanId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Publish Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of ApiResponse (Caseplan)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Caseplan>> PostCasemanagementCaseplanPublishAsyncWithHttpInfo (string caseplanId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PostCasemanagementCaseplanPublish");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/publish";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanPublish: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplanPublish: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanPublish: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Caseplan>(localVarStatusCode,
                localVarHeaders,
                (Caseplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Caseplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Reposition a Stageplan within a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan reposition request.</param>
        /// <returns>Object</returns>
        
        public Object PostCasemanagementCaseplanStageplanReposition (string caseplanId, string stageplanId, StageplanReposition body)
        {
             ApiResponse<Object> localVarResponse = PostCasemanagementCaseplanStageplanRepositionWithHttpInfo(caseplanId, stageplanId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Reposition a Stageplan within a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan reposition request.</param>
        /// <returns>ApiResponse of Object</returns>
        
        public ApiResponse< Object > PostCasemanagementCaseplanStageplanRepositionWithHttpInfo (string caseplanId, string stageplanId, StageplanReposition body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PostCasemanagementCaseplanStageplanReposition");
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->PostCasemanagementCaseplanStageplanReposition");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseplanStageplanReposition");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId}/reposition";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanStageplanReposition: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplanStageplanReposition: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanStageplanReposition: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Reposition a Stageplan within a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan reposition request.</param>
        /// <returns>Task of Object</returns>
        
        public async System.Threading.Tasks.Task<Object> PostCasemanagementCaseplanStageplanRepositionAsync (string caseplanId, string stageplanId, StageplanReposition body)
        {
             ApiResponse<Object> localVarResponse = await PostCasemanagementCaseplanStageplanRepositionAsyncWithHttpInfo(caseplanId, stageplanId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Reposition a Stageplan within a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="stageplanId">Stageplan identifier.</param>
        /// <param name="body">Stageplan reposition request.</param>
        /// <returns>Task of ApiResponse (Object)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Object>> PostCasemanagementCaseplanStageplanRepositionAsyncWithHttpInfo (string caseplanId, string stageplanId, StageplanReposition body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PostCasemanagementCaseplanStageplanReposition");
            
            // verify the required parameter 'stageplanId' is set
            if (stageplanId == null)
                throw new ApiException(400, "Missing required parameter 'stageplanId' when calling CaseManagementApi->PostCasemanagementCaseplanStageplanReposition");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseplanStageplanReposition");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/stageplans/{stageplanId}/reposition";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (stageplanId != null) localVarPathParams.Add("stageplanId", this.Configuration.ApiClient.ParameterToString(stageplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanStageplanReposition: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplanStageplanReposition: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanStageplanReposition: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Object>(localVarStatusCode,
                localVarHeaders,
                (Object) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Object)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Create a Stageplan on a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Stageplan create request.</param>
        /// <returns>Stageplan</returns>
        
        public Stageplan PostCasemanagementCaseplanStageplans (string caseplanId, StageplanCreate body)
        {
             ApiResponse<Stageplan> localVarResponse = PostCasemanagementCaseplanStageplansWithHttpInfo(caseplanId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Create a Stageplan on a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Stageplan create request.</param>
        /// <returns>ApiResponse of Stageplan</returns>
        
        public ApiResponse< Stageplan > PostCasemanagementCaseplanStageplansWithHttpInfo (string caseplanId, StageplanCreate body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PostCasemanagementCaseplanStageplans");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseplanStageplans");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/stageplans";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanStageplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplanStageplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanStageplans: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stageplan>(localVarStatusCode,
                localVarHeaders,
                (Stageplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stageplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Create a Stageplan on a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Stageplan create request.</param>
        /// <returns>Task of Stageplan</returns>
        
        public async System.Threading.Tasks.Task<Stageplan> PostCasemanagementCaseplanStageplansAsync (string caseplanId, StageplanCreate body)
        {
             ApiResponse<Stageplan> localVarResponse = await PostCasemanagementCaseplanStageplansAsyncWithHttpInfo(caseplanId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Create a Stageplan on a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Stageplan create request.</param>
        /// <returns>Task of ApiResponse (Stageplan)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Stageplan>> PostCasemanagementCaseplanStageplansAsyncWithHttpInfo (string caseplanId, StageplanCreate body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PostCasemanagementCaseplanStageplans");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseplanStageplans");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/stageplans";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanStageplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplanStageplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanStageplans: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Stageplan>(localVarStatusCode,
                localVarHeaders,
                (Stageplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Stageplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Create Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Caseplan</returns>
        
        public Caseplan PostCasemanagementCaseplanVersions (string caseplanId)
        {
             ApiResponse<Caseplan> localVarResponse = PostCasemanagementCaseplanVersionsWithHttpInfo(caseplanId);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Create Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>ApiResponse of Caseplan</returns>
        
        public ApiResponse< Caseplan > PostCasemanagementCaseplanVersionsWithHttpInfo (string caseplanId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PostCasemanagementCaseplanVersions");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanVersions: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplanVersions: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanVersions: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Caseplan>(localVarStatusCode,
                localVarHeaders,
                (Caseplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Caseplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Create Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of Caseplan</returns>
        
        public async System.Threading.Tasks.Task<Caseplan> PostCasemanagementCaseplanVersionsAsync (string caseplanId)
        {
             ApiResponse<Caseplan> localVarResponse = await PostCasemanagementCaseplanVersionsAsyncWithHttpInfo(caseplanId);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Create Caseplan version. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <returns>Task of ApiResponse (Caseplan)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Caseplan>> PostCasemanagementCaseplanVersionsAsyncWithHttpInfo (string caseplanId)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PostCasemanagementCaseplanVersions");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/versions";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanVersions: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplanVersions: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplanVersions: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Caseplan>(localVarStatusCode,
                localVarHeaders,
                (Caseplan) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Caseplan)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Create a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan create request.</param>
        /// <returns>CaseplanCreateResponse</returns>
        
        public CaseplanCreateResponse PostCasemanagementCaseplans (CaseplanCreate body)
        {
             ApiResponse<CaseplanCreateResponse> localVarResponse = PostCasemanagementCaseplansWithHttpInfo(body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Create a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan create request.</param>
        /// <returns>ApiResponse of CaseplanCreateResponse</returns>
        
        public ApiResponse< CaseplanCreateResponse > PostCasemanagementCaseplansWithHttpInfo (CaseplanCreate body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseplans");

            var localVarPath = "/api/v2/casemanagement/caseplans";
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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplans: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanCreateResponse>(localVarStatusCode,
                localVarHeaders,
                (CaseplanCreateResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanCreateResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Create a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan create request.</param>
        /// <returns>Task of CaseplanCreateResponse</returns>
        
        public async System.Threading.Tasks.Task<CaseplanCreateResponse> PostCasemanagementCaseplansAsync (CaseplanCreate body)
        {
             ApiResponse<CaseplanCreateResponse> localVarResponse = await PostCasemanagementCaseplansAsyncWithHttpInfo(body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Create a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan create request.</param>
        /// <returns>Task of ApiResponse (CaseplanCreateResponse)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseplanCreateResponse>> PostCasemanagementCaseplansAsyncWithHttpInfo (CaseplanCreate body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseplans");
            

            var localVarPath = "/api/v2/casemanagement/caseplans";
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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplans: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplans: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanCreateResponse>(localVarStatusCode,
                localVarHeaders,
                (CaseplanCreateResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanCreateResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Query for Caseplans. 
        /// This endpoint supports two filtering modes. The recommended approach uses 'filters' (generic filter model) and 'attributes' (field projection). During the migration period, the legacy fields 'name', 'nameSearchType', and 'divisionIds' remain available as an alternative.
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan query request.</param>
        /// <returns>CaseplanQueryEntityListing</returns>
        
        public CaseplanQueryEntityListing PostCasemanagementCaseplansQuery (CaseplanQueryRequest body)
        {
             ApiResponse<CaseplanQueryEntityListing> localVarResponse = PostCasemanagementCaseplansQueryWithHttpInfo(body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Query for Caseplans. 
        /// This endpoint supports two filtering modes. The recommended approach uses 'filters' (generic filter model) and 'attributes' (field projection). During the migration period, the legacy fields 'name', 'nameSearchType', and 'divisionIds' remain available as an alternative.
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan query request.</param>
        /// <returns>ApiResponse of CaseplanQueryEntityListing</returns>
        
        public ApiResponse< CaseplanQueryEntityListing > PostCasemanagementCaseplansQueryWithHttpInfo (CaseplanQueryRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseplansQuery");

            var localVarPath = "/api/v2/casemanagement/caseplans/query";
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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplansQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplansQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplansQuery: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanQueryEntityListing>(localVarStatusCode,
                localVarHeaders,
                (CaseplanQueryEntityListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanQueryEntityListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Query for Caseplans. 
        /// This endpoint supports two filtering modes. The recommended approach uses 'filters' (generic filter model) and 'attributes' (field projection). During the migration period, the legacy fields 'name', 'nameSearchType', and 'divisionIds' remain available as an alternative.
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan query request.</param>
        /// <returns>Task of CaseplanQueryEntityListing</returns>
        
        public async System.Threading.Tasks.Task<CaseplanQueryEntityListing> PostCasemanagementCaseplansQueryAsync (CaseplanQueryRequest body)
        {
             ApiResponse<CaseplanQueryEntityListing> localVarResponse = await PostCasemanagementCaseplansQueryAsyncWithHttpInfo(body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Query for Caseplans. 
        /// This endpoint supports two filtering modes. The recommended approach uses 'filters' (generic filter model) and 'attributes' (field projection). During the migration period, the legacy fields 'name', 'nameSearchType', and 'divisionIds' remain available as an alternative.
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Caseplan query request.</param>
        /// <returns>Task of ApiResponse (CaseplanQueryEntityListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseplanQueryEntityListing>> PostCasemanagementCaseplansQueryAsyncWithHttpInfo (CaseplanQueryRequest body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCaseplansQuery");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/query";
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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplansQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCaseplansQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCaseplansQuery: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanQueryEntityListing>(localVarStatusCode,
                localVarHeaders,
                (CaseplanQueryEntityListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanQueryEntityListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Create a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case create request.</param>
        /// <returns>Case</returns>
        
        public Case PostCasemanagementCases (CaseCreate body)
        {
             ApiResponse<Case> localVarResponse = PostCasemanagementCasesWithHttpInfo(body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Create a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case create request.</param>
        /// <returns>ApiResponse of Case</returns>
        
        public ApiResponse< Case > PostCasemanagementCasesWithHttpInfo (CaseCreate body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCases");

            var localVarPath = "/api/v2/casemanagement/cases";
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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCases: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCases: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCases: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Create a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case create request.</param>
        /// <returns>Task of Case</returns>
        
        public async System.Threading.Tasks.Task<Case> PostCasemanagementCasesAsync (CaseCreate body)
        {
             ApiResponse<Case> localVarResponse = await PostCasemanagementCasesAsyncWithHttpInfo(body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Create a Case. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case create request.</param>
        /// <returns>Task of ApiResponse (Case)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<Case>> PostCasemanagementCasesAsyncWithHttpInfo (CaseCreate body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCases");
            

            var localVarPath = "/api/v2/casemanagement/cases";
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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCases: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCases: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCases: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<Case>(localVarStatusCode,
                localVarHeaders,
                (Case) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(Case)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Query for Case associations by interaction. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case association query request.</param>
        /// <returns>CaseAssociationQueryEntityListing</returns>
        
        public CaseAssociationQueryEntityListing PostCasemanagementCasesAssociationsQuery (CaseAssociationQuery body)
        {
             ApiResponse<CaseAssociationQueryEntityListing> localVarResponse = PostCasemanagementCasesAssociationsQueryWithHttpInfo(body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Query for Case associations by interaction. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case association query request.</param>
        /// <returns>ApiResponse of CaseAssociationQueryEntityListing</returns>
        
        public ApiResponse< CaseAssociationQueryEntityListing > PostCasemanagementCasesAssociationsQueryWithHttpInfo (CaseAssociationQuery body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCasesAssociationsQuery");

            var localVarPath = "/api/v2/casemanagement/cases/associations/query";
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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCasesAssociationsQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCasesAssociationsQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCasesAssociationsQuery: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseAssociationQueryEntityListing>(localVarStatusCode,
                localVarHeaders,
                (CaseAssociationQueryEntityListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseAssociationQueryEntityListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Query for Case associations by interaction. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case association query request.</param>
        /// <returns>Task of CaseAssociationQueryEntityListing</returns>
        
        public async System.Threading.Tasks.Task<CaseAssociationQueryEntityListing> PostCasemanagementCasesAssociationsQueryAsync (CaseAssociationQuery body)
        {
             ApiResponse<CaseAssociationQueryEntityListing> localVarResponse = await PostCasemanagementCasesAssociationsQueryAsyncWithHttpInfo(body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Query for Case associations by interaction. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case association query request.</param>
        /// <returns>Task of ApiResponse (CaseAssociationQueryEntityListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseAssociationQueryEntityListing>> PostCasemanagementCasesAssociationsQueryAsyncWithHttpInfo (CaseAssociationQuery body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCasesAssociationsQuery");
            

            var localVarPath = "/api/v2/casemanagement/cases/associations/query";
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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCasesAssociationsQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCasesAssociationsQuery: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCasesAssociationsQuery: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseAssociationQueryEntityListing>(localVarStatusCode,
                localVarHeaders,
                (CaseAssociationQueryEntityListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseAssociationQueryEntityListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Create a Case query job. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case query job create request.</param>
        /// <returns>CaseQueryJobResponse</returns>
        
        public CaseQueryJobResponse PostCasemanagementCasesQueryJobs (CaseQueryJobCreate body)
        {
             ApiResponse<CaseQueryJobResponse> localVarResponse = PostCasemanagementCasesQueryJobsWithHttpInfo(body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Create a Case query job. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case query job create request.</param>
        /// <returns>ApiResponse of CaseQueryJobResponse</returns>
        
        public ApiResponse< CaseQueryJobResponse > PostCasemanagementCasesQueryJobsWithHttpInfo (CaseQueryJobCreate body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCasesQueryJobs");

            var localVarPath = "/api/v2/casemanagement/cases/query/jobs";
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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCasesQueryJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCasesQueryJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCasesQueryJobs: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseQueryJobResponse>(localVarStatusCode,
                localVarHeaders,
                (CaseQueryJobResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseQueryJobResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Create a Case query job. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case query job create request.</param>
        /// <returns>Task of CaseQueryJobResponse</returns>
        
        public async System.Threading.Tasks.Task<CaseQueryJobResponse> PostCasemanagementCasesQueryJobsAsync (CaseQueryJobCreate body)
        {
             ApiResponse<CaseQueryJobResponse> localVarResponse = await PostCasemanagementCasesQueryJobsAsyncWithHttpInfo(body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Create a Case query job. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="body">Case query job create request.</param>
        /// <returns>Task of ApiResponse (CaseQueryJobResponse)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseQueryJobResponse>> PostCasemanagementCasesQueryJobsAsyncWithHttpInfo (CaseQueryJobCreate body)
        { 
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PostCasemanagementCasesQueryJobs");
            

            var localVarPath = "/api/v2/casemanagement/cases/query/jobs";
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
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCasesQueryJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PostCasemanagementCasesQueryJobs: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PostCasemanagementCasesQueryJobs: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseQueryJobResponse>(localVarStatusCode,
                localVarHeaders,
                (CaseQueryJobResponse) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseQueryJobResponse)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update a data schema on a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>CaseplanDataSchema</returns>
        
        public CaseplanDataSchema PutCasemanagementCaseplanDataschema (string caseplanId, string schemaKeyName, CaseplanDataSchemaRequest body)
        {
             ApiResponse<CaseplanDataSchema> localVarResponse = PutCasemanagementCaseplanDataschemaWithHttpInfo(caseplanId, schemaKeyName, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update a data schema on a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>ApiResponse of CaseplanDataSchema</returns>
        
        public ApiResponse< CaseplanDataSchema > PutCasemanagementCaseplanDataschemaWithHttpInfo (string caseplanId, string schemaKeyName, CaseplanDataSchemaRequest body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PutCasemanagementCaseplanDataschema");
            // verify the required parameter 'schemaKeyName' is set
            if (schemaKeyName == null)
                throw new ApiException(400, "Missing required parameter 'schemaKeyName' when calling CaseManagementApi->PutCasemanagementCaseplanDataschema");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PutCasemanagementCaseplanDataschema");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/dataschemas/{schemaKeyName}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (schemaKeyName != null) localVarPathParams.Add("schemaKeyName", this.Configuration.ApiClient.ParameterToString(schemaKeyName));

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
                throw new ApiException (localVarStatusCode, "Error calling PutCasemanagementCaseplanDataschema: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PutCasemanagementCaseplanDataschema: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PutCasemanagementCaseplanDataschema: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanDataSchema>(localVarStatusCode,
                localVarHeaders,
                (CaseplanDataSchema) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanDataSchema)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update a data schema on a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>Task of CaseplanDataSchema</returns>
        
        public async System.Threading.Tasks.Task<CaseplanDataSchema> PutCasemanagementCaseplanDataschemaAsync (string caseplanId, string schemaKeyName, CaseplanDataSchemaRequest body)
        {
             ApiResponse<CaseplanDataSchema> localVarResponse = await PutCasemanagementCaseplanDataschemaAsyncWithHttpInfo(caseplanId, schemaKeyName, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update a data schema on a draft Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="schemaKeyName">Schema key (for example \&quot;default\&quot;).</param>
        /// <param name="body">Data schema reference.</param>
        /// <returns>Task of ApiResponse (CaseplanDataSchema)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<CaseplanDataSchema>> PutCasemanagementCaseplanDataschemaAsyncWithHttpInfo (string caseplanId, string schemaKeyName, CaseplanDataSchemaRequest body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PutCasemanagementCaseplanDataschema");
            
            // verify the required parameter 'schemaKeyName' is set
            if (schemaKeyName == null)
                throw new ApiException(400, "Missing required parameter 'schemaKeyName' when calling CaseManagementApi->PutCasemanagementCaseplanDataschema");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PutCasemanagementCaseplanDataschema");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/dataschemas/{schemaKeyName}";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));
            if (schemaKeyName != null) localVarPathParams.Add("schemaKeyName", this.Configuration.ApiClient.ParameterToString(schemaKeyName));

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
                throw new ApiException (localVarStatusCode, "Error calling PutCasemanagementCaseplanDataschema: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PutCasemanagementCaseplanDataschema: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PutCasemanagementCaseplanDataschema: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<CaseplanDataSchema>(localVarStatusCode,
                localVarHeaders,
                (CaseplanDataSchema) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(CaseplanDataSchema)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



        /// <summary>
        /// Update the intake settings for a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Intake settings update.</param>
        /// <returns>IntakeSettingsListing</returns>
        
        public IntakeSettingsListing PutCasemanagementCaseplanIntakesettings (string caseplanId, IntakeSettingsUpdate body)
        {
             ApiResponse<IntakeSettingsListing> localVarResponse = PutCasemanagementCaseplanIntakesettingsWithHttpInfo(caseplanId, body);
             return localVarResponse.Data;
        }

        /// <summary>
        /// Update the intake settings for a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Intake settings update.</param>
        /// <returns>ApiResponse of IntakeSettingsListing</returns>
        
        public ApiResponse< IntakeSettingsListing > PutCasemanagementCaseplanIntakesettingsWithHttpInfo (string caseplanId, IntakeSettingsUpdate body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PutCasemanagementCaseplanIntakesettings");
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PutCasemanagementCaseplanIntakesettings");

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/intakesettings";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PutCasemanagementCaseplanIntakesettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PutCasemanagementCaseplanIntakesettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PutCasemanagementCaseplanIntakesettings: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<IntakeSettingsListing>(localVarStatusCode,
                localVarHeaders,
                (IntakeSettingsListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(IntakeSettingsListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }


        /// <summary>
        /// Update the intake settings for a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Intake settings update.</param>
        /// <returns>Task of IntakeSettingsListing</returns>
        
        public async System.Threading.Tasks.Task<IntakeSettingsListing> PutCasemanagementCaseplanIntakesettingsAsync (string caseplanId, IntakeSettingsUpdate body)
        {
             ApiResponse<IntakeSettingsListing> localVarResponse = await PutCasemanagementCaseplanIntakesettingsAsyncWithHttpInfo(caseplanId, body);
             return localVarResponse.Data;

        }

        /// <summary>
        /// Update the intake settings for a Caseplan. 
        /// 
        /// </summary>
        /// <exception cref="PureCloudPlatform.Client.V2.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="caseplanId">Caseplan identifier.</param>
        /// <param name="body">Intake settings update.</param>
        /// <returns>Task of ApiResponse (IntakeSettingsListing)</returns>
        
        public async System.Threading.Tasks.Task<ApiResponse<IntakeSettingsListing>> PutCasemanagementCaseplanIntakesettingsAsyncWithHttpInfo (string caseplanId, IntakeSettingsUpdate body)
        { 
            // verify the required parameter 'caseplanId' is set
            if (caseplanId == null)
                throw new ApiException(400, "Missing required parameter 'caseplanId' when calling CaseManagementApi->PutCasemanagementCaseplanIntakesettings");
            
            // verify the required parameter 'body' is set
            if (body == null)
                throw new ApiException(400, "Missing required parameter 'body' when calling CaseManagementApi->PutCasemanagementCaseplanIntakesettings");
            

            var localVarPath = "/api/v2/casemanagement/caseplans/{caseplanId}/intakesettings";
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
            if (caseplanId != null) localVarPathParams.Add("caseplanId", this.Configuration.ApiClient.ParameterToString(caseplanId));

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
                throw new ApiException (localVarStatusCode, "Error calling PutCasemanagementCaseplanIntakesettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode >= 300 && localVarStatusCode < 400)
                throw new ApiException.RedirectException (localVarStatusCode, "HTTP Redirect received calling PutCasemanagementCaseplanIntakesettings: " + localVarResponse.Content, localVarResponse.Content, localVarHeaders);
            else if (localVarStatusCode == 0)
                throw new ApiException (localVarStatusCode, "Error calling PutCasemanagementCaseplanIntakesettings: " + localVarResponse.ErrorMessage, localVarResponse.ErrorMessage);

            return new ApiResponse<IntakeSettingsListing>(localVarStatusCode,
                localVarHeaders,
                (IntakeSettingsListing) this.Configuration.ApiClient.Deserialize(localVarResponse, typeof(IntakeSettingsListing)),
                localVarResponse.Content,
                localVarResponse.StatusDescription);
        }



    }

}
