using APIs.DAL;
using APIs.Models;
using System.Data;
using System.Reflection;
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
                    SqlParameter? CustomerID =new("CustomerID", HttpContext.Items["CustomerID"]);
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


        [HttpGet("DeleteProject/{id}")]
        public async Task<ActionResult<string>> DeleteProject(int id)
        {
            string res = "";
            try
            {
                if (HttpContext.Items["CustomerID"] != null && id > 0)
                {              
                    SqlParameter? ProjectID = new("ProjectID", id);
                    SqlParameter? CustomerID = new("CustomerID", HttpContext.Items["CustomerID"]);
                    res = (await _context.StringResponse.FromSqlRaw("EXEC dbo.Project_Delete  @ProjectID", ProjectID).ToListAsync()).First().Resp;
                }
            }
            catch { res = "ERROR"; }
            return res;
        }

        [HttpGet("GetExpensesTypeList")]
        public async Task<ActionResult<IEnumerable<ExpensesTypeList>>> GetExpensesTypeList()
        {
            SqlParameter? CustomerID = new();
            if (HttpContext.Items["CustomerID"] != null)
            {
                CustomerID = new("CustomerID", HttpContext.Items["CustomerID"]);
            }
            return await _context.ExpensesTypeList.FromSqlRaw("EXEC dbo.Project_ExpensesTypeList").ToListAsync();
        }

        [HttpGet("GetStatusList")]
        public async Task<ActionResult<IEnumerable<StatusList>>> GetStatusList()
        {
            SqlParameter? CustomerID = new();
            if (HttpContext.Items["CustomerID"] != null)
            {
                CustomerID = new("CustomerID", HttpContext.Items["CustomerID"]);
            }
            return await _context.StatusList.FromSqlRaw("EXEC dbo.Project_StatusList").ToListAsync();
        }

        [HttpPost("ProjectSave")]
        public async Task<ActionResult<string>> ProjectSave([FromBody] PostProjectDetails ProjectDetails)
        {
            string res = "";
            SqlParameter? CustomerID = new();
            if (HttpContext.Items["CustomerID"] != null)
            {
                CustomerID = new("CustomerID", HttpContext.Items["CustomerID"]);
                SqlParameter? ProjectID = new("ProjectID", ProjectDetails.Project.ProjectID);
                SqlParameter? ProjectName = new("ProjectName", ProjectDetails.Project.ProjectName);
                SqlParameter? Budget = new("Budget", ProjectDetails.Project.Budget);
                SqlParameter? StartDate = new("StartDate", ProjectDetails.Project.StartDate);
                StartDate.SqlDbType  = SqlDbType.DateTime;
                SqlParameter? EndDate = new("EndDate", ProjectDetails.Project.EndDate);
                EndDate.SqlDbType = SqlDbType.DateTime;
                SqlParameter? StatusID = new("StatusID", ProjectDetails.Project.StatusID);
                DataTable table = ToDataTable(ProjectDetails.ExpensesList);
                SqlParameter? Expenses = new SqlParameter("@Expenses", SqlDbType.Structured);
                Expenses.Value = table;
                Expenses.TypeName = "[dbo].[Project_Expenses_Type]";
                res = (await _context.StringResponse.FromSqlRaw("EXEC dbo.Project_Save @CustomerID, @ProjectID, @ProjectName, @Budget, " +
                    "@StartDate, @EndDate, @StatusID, @Expenses",
                    CustomerID, ProjectID, ProjectName, Budget, StartDate, EndDate, StatusID, Expenses).ToListAsync()).First().Resp;
            }
            else res = "ERROR";
            return res;
        }

        public DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            //put a breakpoint here and check datatable
            return dataTable;
        }
    }
}