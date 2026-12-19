using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using MyTool.Models;
using MyTool.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace MyTool.Pages
{
    public sealed partial class BloatwarePage : Page
    {
        private readonly BloatwareService _bloatwareService = new BloatwareService();
        private ObservableCollection<BloatwareApp> _apps = new ObservableCollection<BloatwareApp>();

        public BloatwarePage()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Loads removable bloatware apps when navigating to the page.
        /// </summary>
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await LoadBloatwareAsync();
        }

        private async Task LoadBloatwareAsync()
        {
            LoadingRing.IsActive = true;
            RefreshButton.IsEnabled = false;
            EmptyStateBanner.Visibility = Visibility.Collapsed;
            SummaryText.Text = "Scanning installed Windows packages...";

            try
            {
                var list = await _bloatwareService.GetInstalledBloatwareAsync();
                _apps = new ObservableCollection<BloatwareApp>(list);
                BloatwareList.ItemsSource = _apps;
                UpdateSummary();
            }
            catch (Exception ex)
            {
                LoggerService.LogError("Error loading bloatware list in UI", ex);
                SummaryText.Text = "Failed to scan installed packages.";
            }
            finally
            {
                LoadingRing.IsActive = false;
                RefreshButton.IsEnabled = true;
            }
        }

        private void UpdateSummary()
        {
            int count = _apps.Count;
            if (count == 0)
            {
                SummaryText.Text = "0 removable bloatware apps detected.";
                EmptyStateBanner.Visibility = Visibility.Visible;
            }
            else
            {
                SummaryText.Text = $"{count} removable bloatware app(s) detected";
                EmptyStateBanner.Visibility = Visibility.Collapsed;
            }
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadBloatwareAsync();
            MainWindow.Instance.ShowNotification("Installed apps list refreshed.");
        }

        // Prompts user confirmation and uninstalls the selected Appx package
        private async void UninstallApp_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not BloatwareApp app)
                return;

            var dialog = new ContentDialog
            {
                Title = "Uninstall Application",
                Content = $"Are you sure you want to uninstall '{app.Name}'?\n\nPackage: {app.PackageName}\n\nYou can always reinstall it later from the Microsoft Store if needed.",
                PrimaryButtonText = "Uninstall",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result != ContentDialogResult.Primary)
                return;

            btn.IsEnabled = false;
            MainWindow.Instance.ShowNotification($"Uninstalling '{app.Name}'...");

            bool success = await _bloatwareService.RemoveBloatwareAsync(app);
            if (success)
            {
                _apps.Remove(app);
                UpdateSummary();
                MainWindow.Instance.ShowNotification($"'{app.Name}' uninstalled successfully!");
            }
            else
            {
                btn.IsEnabled = true;
                MainWindow.Instance.ShowNotification($"Failed to uninstall '{app.Name}'. Check Logs for details.");
            }
        }
    }
}
