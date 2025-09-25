namespace LibraryWebAPI.Utils.DatabaseCleanup;

/// <summary>
/// 
/// </summary>
public interface ITokenCleanupService
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    Task ClearRevokedTokensAsync();
}