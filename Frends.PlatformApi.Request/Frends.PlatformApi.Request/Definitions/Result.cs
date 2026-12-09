namespace Frends.PlatformApi.Request.Definitions;

/// <summary>
/// Result class.
/// </summary>
public class Result
{
    /// <summary>
    /// Value indicating whether the Task was executed successfully and without errors.
    /// </summary>
    /// <example>true.</example>
    public bool Success { get; set; }

    /// <summary>
    /// Result data.
    /// </summary>
    /// <example>{"data":{"id":1,"value":"1-2-3-4-5","modified":"2024-01-25T07:56:27.147","modifier":"user","environment":{"id":51,"displayName":"Development"},"name":"test","rulesetIds":[],"requestLimit":100,"requestLimitPeriod":"Day"}}.</example>
    public dynamic Data { get; set; }

    /// <summary>
    /// The error that occurred during Task execution.
    /// </summary>
    /// <example>object { string Message, Exception AdditionalInfo }</example>
    public Error Error { get; set; }
}
