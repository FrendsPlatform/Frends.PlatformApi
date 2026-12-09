namespace Frends.PlatformApi.Request.Definitions;

/// <summary>
/// Error that occurred during the task.
/// </summary>
public class Error
{
    /// <summary>
    /// Summary of the error.
    /// </summary>
    /// <example>Request failed with status code 401 Unauthorized.</example>
    public string Message { get; set; }

    /// <summary>
    /// Additional information about the error, the exception that caused the failure.
    /// </summary>
    /// <example>System.Exception</example>
    public Exception AdditionalInfo { get; set; }
}
