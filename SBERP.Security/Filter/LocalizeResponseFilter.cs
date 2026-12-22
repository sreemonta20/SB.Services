using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SBERP.Security.Helper;
using SBERP.Security.Models.Response;
using SBERP.Shared.Localization;

namespace SBERP.Security.Filter
{
    /// <summary>
    /// Global result filter: every <see cref="DataResponse"/> returned by an action leaves with a
    /// MessageCode and its Message in the request language (Accept-Language / sberp_lang / ui-culture).
    /// A plain string body that is a known English text (e.g. the model validation message) is
    /// translated as well. Runs also for results set by other filters (IAlwaysRunResultFilter).
    /// </summary>
    public sealed class LocalizeResponseFilter : IAlwaysRunResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is not ObjectResult objectResult) return;
            string language = SberpLanguage.For(context.HttpContext);
            switch (objectResult.Value)
            {
                case DataResponse response:
                    SecurityText.Localize(response, language);
                    break;
                case string text when SecurityText.CodeFor(text) is { } code:
                    objectResult.Value = SecurityText.Get(code, language);
                    break;
            }
        }

        public void OnResultExecuted(ResultExecutedContext context) { }
    }
}
