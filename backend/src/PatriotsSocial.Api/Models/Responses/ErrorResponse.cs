namespace PatriotsSocial.Api.Models.Responses;

/// <summary>
/// Standard error response wrapper for all API errors
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Error details including code, message, and optional validation errors
    /// </summary>
    public ErrorDetail Error { get; set; } = new();
}

/// <summary>
/// Detailed error information
/// </summary>
public class ErrorDetail
{
    /// <summary>
    /// Error code for programmatic error handling
    /// </summary>
    public string Code { get; set; } = string.Empty;
    
    /// <summary>
    /// Human-readable error message
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// Optional validation errors for field-level issues
    /// </summary>
    public List<ValidationError>? Details { get; set; }
}

/// <summary>
/// Field-level validation error
/// </summary>
public class ValidationError
{
    /// <summary>
    /// Name of the field that failed validation
    /// </summary>
    public string Field { get; set; } = string.Empty;
    
    /// <summary>
    /// Validation error message for this field
    /// </summary>
    public string Message { get; set; } = string.Empty;
}
