using Hanson.Common.Utils;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc;
using RTWatchM_API.Contracts;

namespace RTWatchM_API
{
    internal static class Extension
    {

        /// <summary>
        /// 自定錯誤回應內容
        /// </summary>
        /// <param name="value"></param>
        /// <param name="code"><see cref="StatusCodes"/></param>
        /// <param name="message">要顯示的訊息</param>
        /// <returns></returns>
        internal static ActionResult ErrorResponse(this ControllerBase value, int code, string message)
        {
            return value.StatusCode(code, new ErrorContract(code, message));
        }

        internal static List<string> GetErrorMessage(this ModelStateDictionary state)
        {
            var errorMessages = state.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return errorMessages;
        }


        public static bool IsValidError(this ModelStateDictionary modelState, out List<string> errors)
        {
            errors = modelState.GetErrorMessage();
            return errors.Any();
        }

    }
}
    
