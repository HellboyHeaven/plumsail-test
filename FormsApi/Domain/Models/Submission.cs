using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

public class Submission
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public required string Type {get; set;} = "";
    public string FieldsJson { get; set; } = "{}";
       
    [NotMapped]
    public Dictionary<string, object> Fields 
    { 
        get => string.IsNullOrEmpty(FieldsJson) 
            ? new Dictionary<string, object>() 
            : JsonSerializer.Deserialize<Dictionary<string, object>>(FieldsJson) 
                ?? new Dictionary<string, object>();
        set => FieldsJson = JsonSerializer.Serialize(value);
    }
}
