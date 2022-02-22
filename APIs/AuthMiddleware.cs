using APIs.DAL;
using System.Text;
using APIs.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace APIs
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext httpContext, API_Authentication context)
        {
            string authHeader = httpContext.Request.Headers["Authorization"];
            if (authHeader != null)
            {
                string auth = authHeader.Split(new char[] { ' ' })[1];
                Encoding encoding = Encoding.GetEncoding("UTF-8");
                var usernameAndPassword = encoding.GetString(Convert.FromBase64String(auth));
                string username = usernameAndPassword.Split(new char[] { ':' })[0];
                string password = usernameAndPassword.Split(new char[] { ':' })[1];
                if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                {
                    SqlParameter? Username = new("Username", username);
                    SqlParameter? Password = new("Password", password);
                    APIs.Models.Customer Customer = context.Customer.FromSqlRaw("EXEC dbo.Customer_Login  @Username, @Password", Username, Password).ToList().First();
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