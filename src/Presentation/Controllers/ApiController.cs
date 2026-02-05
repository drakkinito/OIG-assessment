using Application.Common.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class ApiController : ControllerBase
    {
        protected IActionResult HandleResult(Result result)
        {
            return result.IsSuccess ? NoContent() : MapFailure(result.Error);
        }

        protected IActionResult HandleResult<T>(Result<T> result)
        {
            return result.IsSuccess ? Ok(result.Value) : MapFailure(result.Error);
        }

        private IActionResult MapFailure(Error error)
        {
            return error.Code switch
            {
                "Organization.NotFound" or 
                "Organization.ParentNotFound" or

                "User.NotFound" or
                "User.CreatorNotFound" or
                "User.AdminNotFound" or

                "Role.NotFound" or
                "Role.EditorNotFound" 
                    => NotFound(error),

                "Organization.HasChildren" or 
                "Organization.SelfParenting" or 
                "Validation.Error" or

                "User.HigherRankRequired" or
                "User.RoleRankTooHigh" or
                "User.EmailExists" or
                "User.AccessDenied" or
                "User.InsufficientRoleRights" or

                "Role.NoRolesAssigned" or
                "Role.InsufficientRankToEdit" or
                "Role.CannotAssignHigherRank" or
                "Role.InsufficientPermissions"
                    => BadRequest(error),

                _ => BadRequest(error)
            };
        }
    }
}
