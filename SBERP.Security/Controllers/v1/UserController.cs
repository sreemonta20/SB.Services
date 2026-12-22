using Asp.Versioning;
using SBERP.Security.Filter;
using SBERP.Security.Helper;
using SBERP.Security.Models.Configuration;
using SBERP.Security.Models.Request;
using SBERP.Security.Models.Response;
using SBERP.Security.Service;
using SBERP.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using System.Text.Json.Nodes;
using SBERP.Security.Models.Base;
using System.Security.Claims;

namespace SBERP.Security.Controllers.v1
{
    /// <summary>
    /// This API Controller contains specific create and update user, get all user profile, get all user profile by id, save or update user profile, and delete user profile methods.
    /// </summary>
    [ApiVersion("1.0")]
    [Authorize]
    [Route(ConstantSupplier.CTRLER_ROUTE_PATH_NAME_VERSION_ONE)]
    [ApiController]
    [EnableCors(ConstantSupplier.CORSS_POLICY_NAME)]
    [RequireScreen(Screens.Profiles)]
    public class UserController : ControllerBase
    {
        #region Variable declaration & constructor initialization
        private readonly IUserService _userService;
        private readonly ISecurityLogService _securityLogService;
        private readonly ITokenService _tokenService;
        public UserController(IUserService userService, ISecurityLogService securityLogService, ITokenService tokenService)
        {
            _userService = userService;
            _securityLogService = securityLogService;
            _tokenService = tokenService;
        }
        #endregion

        /// <summary>The screen right, or the caller's own profile.</summary>
        private bool MayChangeProfile(string? profileId, ScreenAction action) =>
            User.HasScreen(Screens.Profiles, action) || User.IsOwnProfile(profileId);

        private ObjectResult NoPermission() => StatusCode(StatusCodes.Status403Forbidden, new DataResponse
        {
            Success = false,
            Message = ConstantSupplier.GLOBAL_ERR_AUTH_FAILED_NO_PERMISSION_MSG,
            MessageType = Enum.EnumResponseType.Error,
            ResponseCode = StatusCodes.Status403Forbidden,
            Result = null
        });

        #region AppUser related all http methods
        // POST api/v1/User/createUpdateAppUser
        /// <summary>
        /// <br>This method is used to create or update application user for getting user credential to use the application. Also it creates salt key to save</br> 
        /// <br>the password with proper hasing during the creating and updating the application user.</br>
        /// </summary>
        /// <param name="request"></param>
        /// <returns>object</returns>
        [HttpPost]
        [Route(ConstantSupplier.POST_APP_USER_ROUTE_NAME)]
        [ServiceFilter(typeof(ValidateModelAttribute))]
        public async Task<object> CreateUpdateAppUserAsync(AppUserRequest request)
        {
            _securityLogService.LogInfo(ConstantSupplier.SAVEUP_APP_USER_STARTED_INFO_MSG);
            _securityLogService.LogInfo(string.Format(ConstantSupplier.SAVEUP_APP_USER_REQ_MSG, LogSafe.Serialize(request, Formatting.Indented)));
            DataResponse response;
            try
            {
                response = await _userService.CreateUpdateAppUserAsync(request);
            }
            catch (Exception Ex)
            {
                _securityLogService.LogError(string.Format(ConstantSupplier.SAVEUP_APP_USER_EXCEPTION_MSG, LogSafe.Serialize(Ex.Message, Formatting.Indented)));
                return new DataResponse
                {
                    Message = ConstantSupplier.GLOBAL_ERR_UNEXPECTED_MSG,
                    Success = false,
                    MessageType = Enum.EnumResponseType.Error,
                    ResponseCode = (int)HttpStatusCode.InternalServerError,
                    Result = null
                };
            }
            _securityLogService.LogInfo(string.Format(ConstantSupplier.SAVEUP_APP_USER_RES_MSG, LogSafe.Serialize(response, Formatting.Indented)));
            return response;
        }
        #endregion

        #region AppUserProfile related all http methods
        // GET api/v1/RoleMenu/getAllAppUserProfilePagingWithSearch
        /// <summary>
        /// It used to get all user profile based on the search text or term.Sample param:{"SearchTerm":"Admin","SortColumnName":"","SortColumnDirection":"ASC","PageNumber":1,"PageSize":10}
        /// </summary>
        /// <param name="param"></param>
        /// <returns>
        /// <see cref="Task{object}"/>
        /// </returns>
        [HttpGet]
        [Route(ConstantSupplier.GET_ALL_USER_PROFILE_PAGING_WITH_SEARCH_TERM_ROUTE_NAME)]
        [ServiceFilter(typeof(ValidateModelAttribute))]
        public async Task<object> GetAllAppUserProfilePagingWithSearchAsync([FromQuery] string param)
        {
            _securityLogService.LogInfo(ConstantSupplier.GETALL_USER_PROFILE_PAGING_SEARCH_STARTED_INFO_MSG);
            DataResponse response;
            _securityLogService.LogInfo(string.Format(ConstantSupplier.GETALL_USER_PROFILE_PAGING_SEARCH_REQ_MSG, LogSafe.Serialize(param, Formatting.Indented)));
            try
            {
                #region ADO.NET Codeblock
                PagingSearchFilter? oPagingSearchFilter = JsonConvert.DeserializeObject<PagingSearchFilter>(param);
                PagingResult<AppUserProfileResponse>? userprofileList = await _userService.GetAllAppUserProfilePagingWithSearchAsync(oPagingSearchFilter);
                if (Utilities.IsNull(userprofileList))
                {
                    return new DataResponse { Success = false, Message = ConstantSupplier.GET_ALL_USER_PROFILE_PAGING_SEARCH_RESULT_EMPTY_MSG, MessageType = Enum.EnumResponseType.Error, ResponseCode = (int)HttpStatusCode.NotFound, Result = null };
                }
                response = new DataResponse { Success = true, Message = ConstantSupplier.GET_ALL_USER_PROFILE_PAGING_SEARCH_RESULT_SUCCESS_MSG, MessageType = Enum.EnumResponseType.Success, ResponseCode = (int)HttpStatusCode.Found, Result = userprofileList };
                #endregion
            }
            catch (Exception Ex)
            {
                _securityLogService.LogError(string.Format(ConstantSupplier.GETALL_USER_PROFILE_PAGING_SEARCH_EXCEPTION_MSG, LogSafe.Serialize(Ex.Message, Formatting.Indented)));
                _securityLogService.LogError(string.Format(ConstantSupplier.GETALL_USER_PROFILE_PAGING_SEARCH_INNER_EXCEPTION_MSG, LogSafe.Serialize(Ex, Formatting.Indented)));
                return new DataResponse
                {
                    Success = false,
                    Message = ConstantSupplier.GLOBAL_ERR_UNEXPECTED_MSG,
                    MessageType = Enum.EnumResponseType.Error,
                    ResponseCode = (int)HttpStatusCode.InternalServerError,
                    Result = null
                };
            }
            _securityLogService.LogInfo(string.Format(ConstantSupplier.GETALL_USER_PROFILE_PAGING_SEARCH_RES_MSG, LogSafe.Serialize(response, Formatting.Indented)));
            return response;
        }

        // GET api/v1/User/getAppUserProfileById
        /// <summary>
        /// This method used to get a specific user details by supplying user id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>object</returns>
        [HttpGet]
        [Route(ConstantSupplier.GET_APP_USER_PROFILE_ROUTE_NAME)]
        [ServiceFilter(typeof(ValidateModelAttribute))]
        [AuthenticatedOnly] // screen rights, or one's own profile: checked in the action
        public async Task<object> GetAppUserProfileByIdAsync([FromQuery] string id)
        {
            if (!MayChangeProfile(id, ScreenAction.View))
                return NoPermission();
            _securityLogService.LogInfo(ConstantSupplier.GET_USER_PROFILE_BY_ID_STARTED_INFO_MSG);
            _securityLogService.LogInfo(string.Format(ConstantSupplier.GET_USER_PROFILE_BY_ID_REQ_MSG, LogSafe.Serialize(id, Formatting.Indented)));
            DataResponse response;
            try
            {
                #region EF Codeblock
                response = await _userService.GetAppUserProfileByIdAsync(id);
                #endregion

            }
            catch (Exception Ex)
            {
                _securityLogService.LogError(string.Format(ConstantSupplier.GET_USER_PROFILE_BY_ID_EXCEPTION_MSG, LogSafe.Serialize(Ex.Message, Formatting.Indented)));
                _securityLogService.LogError(string.Format(ConstantSupplier.GET_USER_PROFILE_BY_ID_INNER_EXCEPTION_MSG, LogSafe.Serialize(Ex, Formatting.Indented)));
                return new DataResponse
                {
                    Message = ConstantSupplier.GLOBAL_ERR_UNEXPECTED_MSG,
                    Success = false,
                    MessageType = Enum.EnumResponseType.Error,
                    ResponseCode = (int)HttpStatusCode.InternalServerError,
                    Result = null
                };
            }
            _securityLogService.LogInfo(string.Format(ConstantSupplier.GET_USER_PROFILE_BY_ID_RES_MSG, LogSafe.Serialize(response, Formatting.Indented)));
            return response;
        }

        // POST api/v1/User/createUpdateAppUserProfile
        /// <summary>
        /// This method is being used for registering new user and updating old user. Except the password update during the updating details.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>object</returns>
        [HttpPost]
        [Route(ConstantSupplier.POST_APP_USER_PROFILE_ROUTE_NAME)]
        [ServiceFilter(typeof(ValidateModelAttribute))]
        [AuthenticatedOnly] // screen rights, or one's own profile: checked in the action
        public async Task<object> CreateUpdateAppUserProfileAsync(AppUserProfileRegisterRequest request)
        {
            bool isCreate = request.ActionName == ConstantSupplier.SAVE_KEY;
            bool hasScreenRight = User.HasScreen(Screens.Profiles, isCreate ? ScreenAction.Create : ScreenAction.Update);
            // without the screen right a user may only edit their own details, never their role or status
            bool selfService = !hasScreenRight && !isCreate && User.IsOwnProfile(request.Id);
            if (!hasScreenRight && !selfService)
                return NoPermission();
            _securityLogService.LogInfo(ConstantSupplier.SAVEUP_APP_USER_PROFILE_STARTED_INFO_MSG);
            _securityLogService.LogInfo(string.Format(ConstantSupplier.SAVEUP_APP_USER_PROFILE_REQ_MSG, LogSafe.Serialize(request, Formatting.Indented)));
            DataResponse response;
            try
            {
                response = await _userService.CreateUpdateAppUserProfileAsync(request, selfService);
            }
            catch (Exception Ex)
            {
                _securityLogService.LogError(string.Format(ConstantSupplier.SAVEUP_APP_USER_PROFILE_EXCEPTION_MSG, LogSafe.Serialize(Ex.Message, Formatting.Indented)));
                _securityLogService.LogError(string.Format(ConstantSupplier.SAVEUP_APP_USER_PROFILE_INNER_EXCEPTION_MSG, LogSafe.Serialize(Ex, Formatting.Indented)));
                return new DataResponse
                {
                    Message = ConstantSupplier.GLOBAL_ERR_UNEXPECTED_MSG,
                    Success = false,
                    MessageType = Enum.EnumResponseType.Error,
                    ResponseCode = (int)HttpStatusCode.InternalServerError,
                    Result = null
                };
            }
            _securityLogService.LogInfo(string.Format(ConstantSupplier.SAVEUP_APP_USER_PROFILE_RES_MSG, LogSafe.Serialize(response, Formatting.Indented)));
            return response;
        }

        // DELETE api/v1/User/deleteAppUserProfile
        /// <summary>
        /// It deletes user details by supplying the user id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>object</returns>
        [HttpDelete]
        [Route(ConstantSupplier.DEL_APP_USER_PROFILE_ROUTE_NAME)]
        [ServiceFilter(typeof(ValidateModelAttribute))]
        public async Task<object> DeleteAppUserProfileAsync([FromQuery] string id)
        {
            _securityLogService.LogInfo(ConstantSupplier.DEL_APP_USER_PROFILE_STARTED_INFO_MSG);
            _securityLogService.LogInfo(string.Format(ConstantSupplier.DEL_APP_USER_PROFILE_REQ_MSG, LogSafe.Serialize(id, Formatting.Indented)));
            DataResponse response;
            try
            {
                response = await _userService.DeleteAppUserProfileAsync(id);
            }
            catch (Exception Ex)
            {
                _securityLogService.LogError(string.Format(ConstantSupplier.DEL_APP_USER_PROFILE_EXCEPTION_MSG, LogSafe.Serialize(Ex.Message, Formatting.Indented)));
                return new DataResponse
                {
                    Message = ConstantSupplier.GLOBAL_ERR_UNEXPECTED_MSG,
                    Success = false,
                    MessageType = Enum.EnumResponseType.Error,
                    ResponseCode = (int)HttpStatusCode.InternalServerError,
                    Result = null
                };
            }
            _securityLogService.LogInfo(string.Format(ConstantSupplier.DEL_APP_USER_PROFILE_RES_MSG, LogSafe.Serialize(response, Formatting.Indented)));
            return response;
        }
        // PUT api/v1/User/updatePreferredLanguage   body: { "Language": "ar" }
        /// <summary>
        /// Saves the caller's interface language ("en" or "ar") on their own profile. The profile comes from
        /// the access token (pid claim), never from the body; the language is returned at the next login.
        /// </summary>
        [HttpPut]
        [Route(ConstantSupplier.PUT_UPDATE_PREFERRED_LANGUAGE_ROUTE_NAME)]
        [AuthenticatedOnly] // any signed-in user, for their own profile only
        public async Task<IActionResult> UpdatePreferredLanguageAsync([FromBody] PreferredLanguageRequest? request)
        {
            if (!Guid.TryParse(User.FindFirst(SberpClaims.ProfileId)?.Value, out Guid profileId))
                return StatusCode(StatusCodes.Status401Unauthorized, SecurityText.Response(false, nameof(ConstantSupplier.APP_USER_PROFILE_MENU_INVALID_TOKEN_MSG),
                    Enum.EnumResponseType.Error, StatusCodes.Status401Unauthorized));
            try
            {
                DataResponse response = await _userService.UpdatePreferredLanguageAsync(profileId, request?.Language);
                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception Ex)
            {
                _securityLogService.LogError($"UpdatePreferredLanguage Exception: {Ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new DataResponse { Success = false, Message = ConstantSupplier.GLOBAL_ERR_UNEXPECTED_MSG, MessageType = Enum.EnumResponseType.Error, ResponseCode = (int)HttpStatusCode.InternalServerError, Result = null });
            }
        }
        #endregion

        #region AppUserProfile photo http methods
        // POST api/v1/User/uploadAppUserProfilePhoto  (multipart/form-data: Id, File, CreateUpdateBy)
        /// <summary>
        /// Uploads (or replaces) the photo of a user profile. Only JPG / PNG up to PhotoStorage:MaxFileSizeKB are accepted;
        /// the file is stored as {ProfilePhotoId}.jpg|png under PhotoStorage:RootPath/UserProfileFolder.
        /// </summary>
        [HttpPost]
        [Route(ConstantSupplier.POST_APP_USER_PROFILE_PHOTO_ROUTE_NAME)]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(ConstantSupplier.APP_USER_PROFILE_PHOTO_REQUEST_LIMIT)]
        [RequestFormLimits(MultipartBodyLengthLimit = ConstantSupplier.APP_USER_PROFILE_PHOTO_REQUEST_LIMIT)]
        [AuthenticatedOnly] // screen rights, or one's own profile: checked in the action
        public async Task<object> UploadAppUserProfilePhotoAsync([FromForm] AppUserProfilePhotoRequest request)
        {
            _securityLogService.LogInfo($"UploadAppUserProfilePhoto api method started for profile {request?.Id}.");
            if (!MayChangeProfile(request?.Id, ScreenAction.Update))
                return NoPermission();
            if (request?.File == null || request.File.Length == 0)
                return new DataResponse { Success = false, Message = ConstantSupplier.APP_USER_PROFILE_PHOTO_FILE_REQUIRED, MessageType = Enum.EnumResponseType.Warning, ResponseCode = (int)HttpStatusCode.BadRequest, Result = null };
            try
            {
                await using Stream content = request.File.OpenReadStream();
                return await _userService.UploadAppUserProfilePhotoAsync(request.Id!, content, request.File.Length, request.CreateUpdateBy);
            }
            catch (Exception Ex)
            {
                _securityLogService.LogError($"UploadAppUserProfilePhoto Exception: {Ex.Message}");
                return new DataResponse { Success = false, Message = ConstantSupplier.GLOBAL_ERR_UNEXPECTED_MSG, MessageType = Enum.EnumResponseType.Error, ResponseCode = (int)HttpStatusCode.InternalServerError, Result = null };
            }
        }

        /// <summary>
        /// Streams the profile photo (image/jpeg or image/png). 204 No Content when the profile has no photo, so the
        /// client shows the default avatar. The ETag is the ProfilePhotoId, which changes on every upload.
        /// </summary>
        [HttpGet]
        [Route(ConstantSupplier.GET_APP_USER_PROFILE_PHOTO_ROUTE_NAME)]
        [AuthenticatedOnly] // photos of colleagues are visible to any signed-in user
        public async Task<IActionResult> GetAppUserProfilePhotoAsync([FromQuery] string id)
        {
            var photo = await _userService.GetAppUserProfilePhotoAsync(id);
            if (photo == null)
                return NoContent();
            Response.Headers.CacheControl = "private, no-cache";
            return File(photo.Content, photo.ContentType, lastModified: null,
                entityTag: new Microsoft.Net.Http.Headers.EntityTagHeaderValue($"\"{photo.PhotoId:N}\""));
        }

        /// <summary>Removes the profile photo; the default avatar is shown again.</summary>
        [HttpDelete]
        [Route(ConstantSupplier.DEL_APP_USER_PROFILE_PHOTO_ROUTE_NAME)]
        [AuthenticatedOnly] // screen rights, or one's own profile: checked in the action
        public async Task<object> RemoveAppUserProfilePhotoAsync([FromQuery] string id, [FromQuery] string? updatedBy)
        {
            if (!MayChangeProfile(id, ScreenAction.Update))
                return NoPermission();
            try
            {
                return await _userService.RemoveAppUserProfilePhotoAsync(id, User.FindFirst(SberpClaims.ProfileId)?.Value ?? updatedBy);
            }
            catch (Exception Ex)
            {
                _securityLogService.LogError($"RemoveAppUserProfilePhoto Exception: {Ex.Message}");
                return new DataResponse { Success = false, Message = ConstantSupplier.GLOBAL_ERR_UNEXPECTED_MSG, MessageType = Enum.EnumResponseType.Error, ResponseCode = (int)HttpStatusCode.InternalServerError, Result = null };
            }
        }
        #endregion
    }
}
