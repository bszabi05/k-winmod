namespace MyTool.Models
{
    /// <summary>
    /// Represents a pre-installed Windows application that can be safely uninstalled.
    /// </summary>
    public class BloatwareApp
    {
        public string Name { get; set; } = string.Empty;
        public string PackageName { get; set; } = string.Empty;
        public string PackageFullName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
