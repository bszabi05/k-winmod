using MyTool.Engines;
using MyTool.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyTool.Services
{
    /// <summary>
    /// Facade service coordinating bloatware discovery and removal operations.
    /// </summary>
    public class BloatwareService
    {
        private readonly BloatwareEngine _bloatwareEngine = new BloatwareEngine();

        /// <summary>
        /// Retrieves all currently installed removable bloatware applications.
        /// </summary>
        public async Task<List<BloatwareApp>> GetInstalledBloatwareAsync()
        {
            return await _bloatwareEngine.GetInstalledBloatwareAsync();
        }

        /// <summary>
        /// Uninstalls the specified Windows Appx bloatware package.
        /// </summary>
        public async Task<bool> RemoveBloatwareAsync(BloatwareApp app)
        {
            return await _bloatwareEngine.RemoveBloatwareAsync(app);
        }
    }
}
