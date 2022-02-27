namespace APIs_BAL
{
    public interface IProjects
    {
        Task<IEnumerable<Project>> GetProjects(int customer);
        Task<ProjectDetails> GetProject(int customer, int id);
        Task<string> DeleteProject(int customer, int id);
        Task<IEnumerable<ExpensesTypeList>> GetExpensesTypeList();
        Task<IEnumerable<StatusList>> GetStatusList();
        Task<string> ProjectSave(int customer, PostProjectDetails ProjectDetails);
    }
}