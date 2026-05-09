using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication1.Filters
{
    public class After_DuringFilter : Attribute, IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            throw new NotImplementedException();
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            throw new NotImplementedException();
        }
    }
}
