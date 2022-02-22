using APIs.DAL;
using APIs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace APIs.Controllers
{
    [Route("API")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly API_GetProjects _context;

        public ProjectsController(API_GetProjects context)
        {
            _context = context;
        }

        [HttpGet("GetProjects")]
        public async Task<ActionResult<IEnumerable<Project>>> GetProjects()
        {           
            SqlParameter? CustomerID = new();
            if (HttpContext.Items["CustomerID"] != null)
            {
                CustomerID = new("CustomerID", HttpContext.Items["CustomerID"]);
            }
            return await _context.Projects.FromSqlRaw("EXEC dbo.Customer_ProjectsList  @CustomerID", CustomerID).ToListAsync();            
        }

        [HttpGet("GetProject/{id}")]
        public async Task<ActionResult<ProjectDetails>> GetProject(int id)
        {
            ProjectDetails projectDetails = new();
            try
            {
                if (HttpContext.Items["CustomerID"] != null && id > 0)
                {
                    SqlParameter? ProjectID = new("ProjectID", id);
                    SqlParameter? CustomerID = new();
                    CustomerID = new("CustomerID", HttpContext.Items["CustomerID"]);
                    Project project = (await _context.Projects.FromSqlRaw("EXEC dbo.Project_Get @CustomerID, @ProjectID", CustomerID, ProjectID).ToListAsync()).First();
                    if (project != null)
                    {
                        List<ExpensesList> Expenses = await _context.ExpensesList.FromSqlRaw("EXEC dbo.Project_ExpensesList @ProjectID", ProjectID).ToListAsync();
                        projectDetails = new()
                        {
                            Project = project,
                            ExpensesList = Expenses
                        };
                    }
                }
            }
            catch { projectDetails = new(); }
            return projectDetails;
        }
    }
}