using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

[ApiController]
[Route("api/[controller]")]
public class SubmissionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SubmissionsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] SubmissionRequest request, ISubmissionService service)
    {
        var result = await service.Add(request.Type, request.Data);
        return Ok(result.ToSubmissionResponse());
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(ISubmissionStore store)
    {
        var list = store.GetAllAsync();
        return Ok(list.ToSubmissionResponse());
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? term, ISubmissionService service)
    {
        var results = service.Search(term);
        return Ok(results.ToSubmissionResponse());
    }
}
