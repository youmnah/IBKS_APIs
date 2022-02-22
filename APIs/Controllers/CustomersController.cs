using APIs.DAL;
using Microsoft.AspNetCore.Mvc;

namespace APIs.Controllers
{
    [Route("API")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly API_Authentication _context;

        public CustomersController(API_Authentication context)
        {
            _context = context;
        }

        [HttpGet("Customer_Login")]
        public ActionResult<int> Customer_Login(int id)
        {
            int CustomerID = 0;
            if (HttpContext.Items["CustomerID"] != null)
            {
                CustomerID = Convert.ToInt32(HttpContext.Items["CustomerID"]);
            }
            return CustomerID;
        }        
    }
}