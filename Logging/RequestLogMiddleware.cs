// Middleware that logs request path and status code
public class RequestLogMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ILogger<RequestLogMiddleware> _logger;

	public RequestLogMiddleware(RequestDelegate next, ILogger<RequestLogMiddleware> logger) 
	{
		_next = next;
		_logger = logger;
	}

	public async Task InvokeAsync(HttpContext context) 
	{
		var msg = $"Request on {context.Request.Path}, Response code: {context.Response.StatusCode}";
		_logger.LogInformation(msg);
		
		await _next(context);
	}
}