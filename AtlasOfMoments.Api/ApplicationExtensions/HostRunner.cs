using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Serilog;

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
            // Log the error using Serilog if available, otherwise to console
            Log.Fatal(ex, "Application startup failed");

            // Also log to console since logging infrastructure might not be set up yet
            Console.WriteLine($"Application startup failed: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");

            // Re-throw to ensure proper exit code
            throw;
        }
        finally
        {
            // Ensure Serilog is flushed and disposed
            await Log.CloseAndFlushAsync();
        }
    }
}
