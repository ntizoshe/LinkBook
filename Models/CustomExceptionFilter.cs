//E- COMMERCE SYSTEM = ASP.NET CORE MVC ASSIGNMENT 2025



//                 Surname & Initials                 Student Number
// Progremmers    : MS Ntiwane                        221044424
//                : ML Mashele                        223057667
//                : DP Nkuna                          222002054
//                : RF Selepe                         220034826
//                : P  Khosa                          222001623
//                : N  Ndlovu                         223038645

using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc;

namespace ASPNETCore_DB.Models
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        private readonly IModelMetadataProvider _modelMetadataProvider;

        public CustomExceptionFilter(IModelMetadataProvider modelMetadataProvider)
        {
            _modelMetadataProvider = modelMetadataProvider;
        }

        public void OnException(ExceptionContext context)
        {
            var result = new ViewResult { ViewName = "CustomError" };
            result.ViewData = new ViewDataDictionary(_modelMetadataProvider,
            context.ModelState);
            result.ViewData.Add("Exception", context.Exception);

            // Here we can pass additional detailed data via ViewData
            context.ExceptionHandled = true; // mark exception as handled
            context.Result = result;
        }
    }

}
