using System.Diagnostics.CodeAnalysis;

// Suppress CA1062 for wrapper methods - parameters are validated by caller
[assembly: SuppressMessage("Usage", "CA1062:Validate arguments of public methods", Justification = "Function parameters in result wrapper are validated by the caller", Scope = "namespaceanddescendants", Target = "~N:ResultWrapper")]

