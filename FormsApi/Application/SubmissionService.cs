
using System.Linq.Expressions;

public class SubmissionService(ISubmissionStore store) : ISubmissionService
{
    public  Task<Submission> Add(string type, Dictionary<string, object> data)
    {
        var submission = new Submission
        {
            Type = type,
            Fields = data
        };
        return store.AddAsync(submission);
    }

    public IQueryable<Submission> Search(string? term)
    {
        term = term?.ToLower() ?? "";
        if (string.IsNullOrWhiteSpace(term))
        {
            return store.GetAllAsync();
        }
    
        var searchLower = term.ToLower();
        Expression<Func<Submission, bool>> condition = s => s.FieldsJson.Contains(searchLower, StringComparison.OrdinalIgnoreCase);
        return store.GetAllAsync().Where(condition);
    }
}