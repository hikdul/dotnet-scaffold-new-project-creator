namespace __P__.Core.Security;

/// <summary>
/// Dynamic permissions checked by <c>[CanDo(Permissions.X)]</c> on API endpoints.
/// Add one value per protected capability. Values are stored by name, so
/// renaming a value is a data migration.
/// </summary>
public enum Permissions
{
    /// <summary>Example permission. Replace it with real ones.</summary>
    ManageSettings = 1,
}
