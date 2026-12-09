namespace AYMAN.Brain.Storage.Validation;

/// <summary>
/// Shared input validation for storage services.
/// Limits must match the column sizes in AymanDbContext.
/// </summary>
public static class InputValidator
{
    public const int MaxUserIdLength = 100;
    public const int MaxMemoryKeyLength = 200;
    public const int MaxMemoryValueLength = 4000;

    public static void ValidateUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException(
                "User ID madhan ma noqon karo.",
                nameof(userId));

        if (userId.Trim().Length > MaxUserIdLength)
            throw new ArgumentException(
                $"User ID kama badnaan karo {MaxUserIdLength} characters.",
                nameof(userId));
    }
}
