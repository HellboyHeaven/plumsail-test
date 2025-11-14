public interface ISubmissionService
{
    public Task<Submission> Add(string type, Dictionary<string, object> submission);
    public IQueryable<Submission> Search(string? term);
}