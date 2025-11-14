public record SubmissionResponse(Guid Id, DateTime CreatedAt, string Type, Dictionary<string, object> Data);

public static class SubmissionMapper
{
    public static SubmissionResponse ToSubmissionResponse(this Submission submission)
    {
        return new SubmissionResponse(submission.Id, submission.CreatedAt, submission.Type, submission.Fields);
    }

    public static IEnumerable<SubmissionResponse> ToSubmissionResponse(this IEnumerable<Submission> submission)
    {
        return submission.Select(s => s.ToSubmissionResponse());
    }

}