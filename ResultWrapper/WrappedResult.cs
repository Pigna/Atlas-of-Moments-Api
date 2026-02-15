using System.Diagnostics.CodeAnalysis;

namespace ResultWrapper;

/// <summary>
/// Helper class for creating error results.
/// </summary>
/// <remarks>
/// Provides alternatives to the implicit conversion operator for creating error results.
/// </remarks>
public static class WrappedResult
{
    /// <summary>
    /// Creates a success result.
    /// </summary>
    /// <param name="value">The success value.</param>
    /// <returns>A result containing the success value.</returns>
    public static WrappedResult<TValue, TErrorCode> Success<TValue, TErrorCode>(TValue value)
        where TErrorCode : Enum
    {
        return new WrappedResult<TValue, TErrorCode>(value);
    }

    /// <summary>
    /// Creates an error result with a default error message.
    /// </summary>
    /// <param name="errorValue">The error value.</param>
    /// <returns>A result containing the error value.</returns>
    public static WrappedResult<TValue, TErrorCode> Error<TValue, TErrorCode>(TErrorCode errorValue)
        where TErrorCode : Enum
    {
        return new WrappedResult<TValue, TErrorCode>(errorValue);
    }

    /// <summary>
    /// Creates an error result.
    /// </summary>
    /// <param name="errorValue">The error value.</param>
    /// <param name="errorObject">The error object.</param>
    /// <returns>A result containing the error value.</returns>
    public static WrappedResult<TValue, TErrorCode> Error<TValue, TErrorCode>(TErrorCode errorValue, object errorObject)
        where TErrorCode : Enum
    {
        return new WrappedResult<TValue, TErrorCode>(errorValue, errorObject);
    }
}

/// <summary>
/// A discriminated union for error handling. Contains either a success value or an error code and value.
/// </summary>
/// <typeparam name="TValue">The type for a successful result.</typeparam>
/// <typeparam name="TErrorCode">The (enum) code for an error result.</typeparam>
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
[SuppressMessage("Usage", "CA2225:Operator overloads have named alternates",
    Justification = "The named alternatives are provided in the non-generic ResultWrapper class."
)]
public class WrappedResult<TValue, TErrorCode>
    where TErrorCode : Enum
{
    private const string FallbackErrorMessage = "An error occurred";

    internal WrappedResult(TErrorCode errorCode, object errorValue)
    {
        ErrorCode = errorCode;
        ErrorValue = errorValue;
        IsError = true;
    }

    internal WrappedResult(TErrorCode errorCode)
    {
        ErrorCode = errorCode;
        IsError = true;
    }

    internal WrappedResult(TValue value)
    {
        Value = value;
        IsError = false;
    }

    /// <summary>
    /// Indicates if the result is an error.
    /// </summary>
    public bool IsError { get; }

    /// <summary>
    /// Indicates if the result is successful.
    /// </summary>
    public bool IsSuccess => !IsError;

    /// <summary>
    /// Returns the error value if the result is an error. Otherwise, it is null.
    /// </summary>
    public TErrorCode? ErrorCode { get; }

    /// <summary>
    /// Returns the value if the result is successful.
    /// </summary>
    public TValue Value { get; } = default!;

    /// <summary>
    /// Returns the error object if the result is an error.
    /// </summary>
    public object ErrorValue { get; } = null!;

    /// <summary>
    /// Convenience method to get an error message, which uses the ToString() on the ErrorValue.
    /// </summary>
    public string ErrorMessage => ErrorValue?.ToString() ?? FallbackErrorMessage;

    /// <summary>
    /// Returns the error value as a specific type.
    /// </summary>
    /// <typeparam name="TError"></typeparam>
    /// <exception cref="NotSupportedException"></exception>
    /// <exception cref="InvalidCastException"></exception>
    public TError ErrorValueAs<TError>()
    {
        if (!IsError)
        {
            throw new NotSupportedException("Cannot get error value from a success result.");
        }

        if (ErrorValue is TError error)
        {
            return error;
        }

        throw new InvalidCastException($"Cannot cast {ErrorValue.GetType()} to {typeof(TError)}");
    }

    /// <summary>
    /// Matches the result to the appropriate function based on whether it's a success or an error.
    /// </summary>
    /// <typeparam name="TResult">The type of the result to return.</typeparam>
    /// <param name="onSuccess">Function to execute when the result is a success.</param>
    /// <param name="onError">Function to execute when the result is an error.</param>
    /// <returns>The result of the appropriate function.</returns>
    public TResult Match<TResult>(Func<TValue, TResult> onSuccess, Func<TErrorCode, TResult> onError)
    {
        return IsSuccess
            ? onSuccess(Value)
            : onError(ErrorCode!);
    }

    /// <summary>
    /// Creates a success result.
    /// </summary>
    /// <param name="value">The success value.</param>
    /// <returns>A result containing the success value.</returns>
    public static implicit operator WrappedResult<TValue, TErrorCode>(TValue value)
    {
        return new WrappedResult<TValue, TErrorCode>(value);
    }

    /// <summary>
    /// Creates an error result with a default error value.
    /// </summary>
    /// <param name="errorCode">The error code</param>
    /// <returns>A result containing the error value.</returns>
    public static implicit operator WrappedResult<TValue, TErrorCode>(TErrorCode errorCode)
    {
        return new WrappedResult<TValue, TErrorCode>(errorCode);
    }

    /// <summary>
    /// Creates an error result with the given error value.
    /// </summary>
    /// <param name="errorTuple">Tuple containing the error code and the error value</param>
    /// <returns>A result containing the error code and error value.</returns>
    public static implicit operator WrappedResult<TValue, TErrorCode>((TErrorCode ErrorCode, object ErrorValue) errorTuple)
    {
        return new WrappedResult<TValue, TErrorCode>(errorTuple.ErrorCode, errorTuple.ErrorValue);
    }

    /// <summary>
    /// Converts the result to the success value.
    /// </summary>
    /// <param name="wrapper">The success result.</param>
    /// <returns>The success value.</returns>
    public static implicit operator TValue(WrappedResult<TValue, TErrorCode> wrapper)
    {
        return wrapper.Value;
    }
}
