using System.Diagnostics.CodeAnalysis;

// Suppress CA1062 for handler methods - request objects are validated by ASP.NET Core model binding
[assembly: SuppressMessage("Usage", "CA1062:Validate arguments of public methods", Justification = "Request objects are validated by ASP.NET Core model binding and Mediator", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Core")]

// Suppress CA1031 for handlers - we catch all exceptions to return structured error responses
[assembly: SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Handlers must catch all exceptions to return structured error responses to API clients", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Core")]

// Suppress CA1056 - URLs are intentionally strings for API DTOs (easier serialization/deserialization)
[assembly: SuppressMessage("Design", "CA1056:URI properties should not be strings", Justification = "URLs are kept as strings in DTOs for API compatibility and easier JSON serialization", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Core")]

// Suppress CA1002 - List<T> is used in DTOs for simpler API contracts
[assembly: SuppressMessage("Design", "CA1002:Do not expose generic lists", Justification = "List<T> is used intentionally in DTOs for simpler API contracts and compatibility", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Core")]

// Suppress CA1819 - byte[] arrays are used for backward compatibility in legacy upload endpoints
// Note: New code should use StreamMediaUploadRequest with Stream instead for better performance
[assembly: SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "byte[] is used for legacy upload compatibility; new streaming endpoints use Stream for better performance", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Core")]

