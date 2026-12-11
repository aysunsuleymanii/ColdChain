using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ComplianceService.Web.ExceptionHandling;

// catches any unhandled exception from any endpoint.
// to treat specifi errors differently, we need to add different handlers to the middleware.
public class GlobalExceptionHandler : IExceptionHandler
{
    // this function is marked as async because the response goes through network and with await the thread will be available to serve other requests.
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        httpContext.Response.StatusCode = 500;
        ProblemDetails detail = new ProblemDetails(); // it is a standard for API errors
        detail.Title = "Internal Server Error!";
        
        await httpContext.Response.WriteAsJsonAsync(detail, cancellationToken);
        return true; // tells the exceptions middleware that this error is handled
    }
}