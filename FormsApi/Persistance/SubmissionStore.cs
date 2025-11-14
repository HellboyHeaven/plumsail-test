public class SubmissionStore : ISubmissionStore
{
    private readonly AppDbContext _db;

    public SubmissionStore(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Submission> AddAsync(Submission submission)
    {
        _db.Submissions.Add(submission);
        await _db.SaveChangesAsync();
        return submission;
    }

    public IQueryable<Submission> GetAllAsync()
        => _db.Submissions.OrderByDescending(s => s.CreatedAt);

    // public IQueryable<Submission> SearchAsync(string term)
    // {
    //     term = term?.ToLower() ?? "";
    //     return _db.Submissions
    //         .Where(s => s.Fields.Values.Any(s => s.ToString().ToLower().Contains(term)))
    //         .OrderByDescending(s => s.CreatedAt);
    // }

    
}
