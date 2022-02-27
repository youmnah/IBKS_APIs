using APIs_BAL;

namespace APIs
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;
        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext httpContext, ICustomer ICustomer)
        {
            string authHeader = httpContext.Request.Headers["Authorization"];
            if (authHeader != null)
            {
                Customer Customer = ICustomer.AuthCustomer(authHeader);
                if (Customer.CustomerID > 0)
                {
                    httpContext.Response.StatusCode = 200;
                    httpContext.Items.Add("CustomerID", Customer.CustomerID);
                }
                else
                {
                    httpContext.Response.StatusCode = 401;
                    return httpContext.Response.WriteAsJsonAsync<string>(Customer.ResponseMessage);
                }              
            }
            else
                httpContext.Response.StatusCode = 401;
            
            return _next(httpContext);
        }
    }

    public static class AuthMiddlewareExtensions
    {
        public static IApplicationBuilder UseMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthMiddleware>();
        }
    }
}