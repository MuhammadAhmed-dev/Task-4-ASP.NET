public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    public RequestLoggingMiddleware(RequestDelegate next)
    {
        //constructor injection for the next middleware in the pipeline
        _next = next;   
    }
    //HttpContext = all info about request + response
    public async Task InvokeAsync(HttpContext context)
    {
        var start = DateTime.UtcNow;

        await _next(context);
        var elapsed = DateTime.UtcNow - start;
        Console.WriteLine(
            //basically status code and time taken for request to complete
            $"{context.Request.Method} {context.Request.Path} => {context.Response.StatusCode} in {elapsed.TotalMilliseconds} ms"
        );
    }
}