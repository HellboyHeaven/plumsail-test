public interface ISubmissionStore
{
    Task<Submission> AddAsync(Submission submission);
    IQueryable<Submission> GetAllAsync();
}