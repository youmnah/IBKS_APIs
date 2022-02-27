using APIs_BAL;
using System.Text;
using APIs_DAL.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace APIs_DAL.Repository
{
    public class RepositoryCustomer : ICustomer
    {
        private readonly APIsDBContext _context;

        public RepositoryCustomer(APIsDBContext context)
        {
            _context = context;
        }

        public Customer AuthCustomer(string authHeader)
        {
            string auth = authHeader.Split(new char[] { ' ' })[1];
            Encoding encoding = Encoding.GetEncoding("UTF-8");
            var usernameAndPassword = encoding.GetString(Convert.FromBase64String(auth));
            string username = usernameAndPassword.Split(new char[] { ':' })[0];
            string password = usernameAndPassword.Split(new char[] { ':' })[1];
            Customer Customer = new();
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                SqlParameter? Username = new("Username", username);
                SqlParameter? Password = new("Password", password);
                Customer = _context.Customer.FromSqlRaw("EXEC dbo.Customer_Login  @Username, @Password", Username, Password).ToList().First();
            }
            return Customer;
        }
    }
}