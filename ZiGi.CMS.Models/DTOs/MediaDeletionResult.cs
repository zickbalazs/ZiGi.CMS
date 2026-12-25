namespace ZiGi.CMS.Models.DTOs;

public class MediaDeletionResult
{
    public bool Success { get; set; }
    public string? ErrorType { get; set; }
    public string? ErrorMessage { get; set; }
}