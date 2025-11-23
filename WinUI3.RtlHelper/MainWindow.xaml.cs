using Microsoft.UI.Xaml;
using System.Globalization;
using WinUI3.RtlHelper.Helpers;

namespace WinUI3.RtlHelper
{
    public sealed partial class MainWindow : Window
    {
        private bool _isRtl;

        public MainWindow()
        {
            this.InitializeComponent();
            InitializeWindow();
        }

        private void InitializeWindow()
        {
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            var userLanguage = CultureInfo.CurrentUICulture;
            _isRtl = userLanguage.TextInfo.IsRightToLeft;

            ApplyFlowDirection();
        }

        private void OnToggleDirectionClicked(object sender, RoutedEventArgs e)
        {
            _isRtl = !_isRtl;
            ApplyFlowDirection();
        }

        private void ApplyFlowDirection()
        {
            this.SetLayoutDirection(_isRtl);
            RootGrid.FlowDirection = _isRtl ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

            ToggleDirectionButton.Content = _isRtl ? "Switch to LTR Mode" : "החלף למצב RTL";
        }
    }
}