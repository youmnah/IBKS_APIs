using APIs_BAL;
using Microsoft.AspNetCore.Mvc;

namespace APIs.Controllers
{
    [Route("API")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjects _IProjects;
        public ProjectsController(IProjects IProjects)
        {
            _IProjects = IProjects;
        }

        [HttpGet("GetProjects")]
        public async Task<IActionResult> GetProjects()
        {
            int CustomerID = Convert.ToInt32(HttpContext.Items["CustomerID"]);
            return Ok(await _IProjects.GetProjects(CustomerID));
        }

        [HttpGet("GetProject/{id}")]
        public async Task<IActionResult> GetProject(int id)
        {
            int CustomerID = Convert.ToInt32(HttpContext.Items["CustomerID"]);
            return Ok(await _IProjects.GetProject(CustomerID, id));
        }

        [HttpGet("DeleteProject/{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            int CustomerID = Convert.ToInt32(HttpContext.Items["CustomerID"]);
            return Ok(await _IProjects.DeleteProject(CustomerID, id));
        }

        [HttpGet("GetExpensesTypeList")]
        public async Task<IActionResult> GetExpensesTypeList()
        {
            return Ok(await _IProjects.GetExpensesTypeList());
        }

        [HttpGet("GetStatusList")]
        public async Task<IActionResult> GetStatusList()
        {
            return Ok(await _IProjects.GetStatusList());
        }

        [HttpPost("ProjectSave")]
        public async Task<IActionResult> ProjectSave([FromBody] PostProjectDetails ProjectDetails)
        {
            int CustomerID = Convert.ToInt32(HttpContext.Items["CustomerID"]);
            return Ok(await _IProjects.ProjectSave(CustomerID, ProjectDetails));
        }
    }
}