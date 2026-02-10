using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace AtlasOfMoments.Api.ApplicationExtensions;

/// <summary>
/// Provides utilities for running the application host with error handling and logging.
/// </summary>
[ExcludeFromCodeCoverage]
internal static class HostRunner
{
    /// <summary>
    /// Runs the application host with proper error handling and logging.
    /// </summary>
    /// <param name="hostAction">The action that configures and runs the host.</param>
    /// <returns>A task representing the host execution.</returns>
    public static async Task RunAsync(Func<Task> hostAction)
    {
        try
        {
            await hostAction();
        }
        catch (Exception ex)
        {
            // Log the error to console since logging infrastructure might not be set up yet
            Console.WriteLine($"Application startup failed: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            
            // Re-throw to ensure proper exit code
            throw;
        }
    }
    
    /// <summary>
    /// Runs the application host with proper error handling, logging, and custom error handling.
    /// </summary>
    /// <param name="hostAction">The action that configures and runs the host.</param>
    /// <param name="errorHandler">Custom error handler for startup failures.</param>
    /// <returns>A task representing the host execution.</returns>
    public static async Task RunAsync(Func<Task> hostAction, Action<Exception> errorHandler)
    {
        try
        {
            await hostAction();
        }
        catch (Exception ex)
        {
            // Call custom error handler first
            errorHandler?.Invoke(ex);
            
            // Log the error to console as fallback
            Console.WriteLine($"Application startup failed: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            
            // Re-throw to ensure proper exit code
            throw;
        }
    }
}
