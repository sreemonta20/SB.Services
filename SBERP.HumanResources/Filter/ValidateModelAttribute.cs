using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SBERP.HumanResources.Helper;
using SBERP.Shared.Localization;

namespace SBERP.HumanResources.Filter
{
    /// <summary>
    /// Catches null arguments and model state errors before they reach the
    /// controller body. Registered via ServiceFilter on each action.
    /// </summary>
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext ctx)
        {
            if (ctx.ActionArguments.Any(kv => kv.Value == null))
            {
                ctx.Result = new BadRequestObjectResult(
                    HrMessages.Text(nameof(ConstantSupplier.REQUIRED_PARAMETER_NOT_EMPTY)));
                return;
            }

            if (!ctx.ModelState.IsValid)
            {
                var message = string.Join(" | ", ctx.ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                if (string.IsNullOrEmpty(message))
                    message = HrMessages.Text(nameof(ConstantSupplier.REQUIRED_PARAMETER_NOT_EMPTY));

                ctx.Result = new BadRequestObjectResult(message);
            }
        }

        /// <summary>
        /// [ApiController]'s automatic 400 for an invalid model: the usual ValidationProblemDetails (title,
        /// status, errors), with the title in the request language plus "message" and "messageCode"
        /// (GLOBAL_ERR_VALIDATION) like every other HR response. The per-field texts stay as declared.
        /// </summary>
        public static IActionResult InvalidModelStateResponse(ActionContext ctx)
        {
            var text = SharedText.Get(SharedText.ValidationFailed);
            var problem = new ValidationProblemDetails(ctx.ModelState)
            {
                Title = text,
                Status = StatusCodes.Status400BadRequest
            };
            problem.Extensions["message"] = text;
            problem.Extensions["messageCode"] = SharedText.ValidationFailed;
            return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
        }
    }
}
