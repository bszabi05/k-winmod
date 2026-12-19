using MyTool.Engines;
using MyTool.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyTool.Services
{
    /// <summary>
    /// Facade service for managing Windows startup applications.
    /// </summary>
    public class StartupService
    {
        private readonly StartupEngine _startupEngine = new StartupEngine();

        /// <summary>
        /// Scans all Windows startup locations and returns detected startup entries.
        /// </summary>
        public async Task<List<StartupItem>> GetStartupItemsAsync()
        {
            return await _startupEngine.GetStartupItemsAsync();
        }

        /// <summary>
        /// Enables or disables a startup entry using Windows StartupApproved state.
        /// </summary>
        public async Task<bool> SetStartupItemEnabledAsync(StartupItem item, bool enable)
        {
            return await _startupEngine.SetStartupItemEnabledAsync(item, enable);
        }

        /// <summary>
        /// Permanently deletes a startup entry from Registry or Startup folder.
        /// </summary>
        public async Task<bool> DeleteStartupItemAsync(StartupItem item)
        {
            return await _startupEngine.DeleteStartupItemAsync(item);
        }
    }
}
