using System.Windows;

namespace Learning.Shell;

/// <summary>
/// Help ▸ Check for a new version (Ron, 2026-10-30, for every Store program). The asking is the Learning Core's
/// (<c>Learning.Wpf.StoreUpdates</c>, since the readiness round 2026-12-01; PLC+'s own copy from Accessibility+ is gone): a copy not
/// installed from the Store says it cannot check and offers the Store page. The Store ID stays here, where the packaging script
/// checks it is set before a Store build (packaging/make-msixupload.ps1).
/// </summary>
public static class StoreUpdates
{
    /// <summary>PLC+'s Store ID, from Partner Center 2026-11-05.</summary>
    public const string StoreId = "9NK6K23SSR27";
    /// <summary>PLC+ on the Microsoft Store.</summary>
    public const string StorePage = "https://apps.microsoft.com/detail/9NK6K23SSR27";

    public static Task CheckAsync(Window owner) => global::Learning.Wpf.StoreUpdates.CheckAsync(owner);
}
