using System;

namespace AtlasOfMoments.Core.Constants;

/// <summary>
/// Constants for authentication and authorization.
/// </summary>
public static class AuthConstants
{
    /// <summary>
    /// Static user ID used for all operations until authentication is implemented.
    /// All created items will be associated with this user account.
    /// </summary>
    public static readonly Guid DefaultUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");
}

