using System.Windows;

namespace CarLogger
{
    public partial class YearWindow : Window
    {
        private ILogger _logger;
        private IDateTimeGenerator _dateTimeGenerator;

        public YearWindow(ILogger logger, IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();

            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;
        }

        private void btn2024_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2024 was pressed", _dateTimeGenerator);
        }

        private void btn2025_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2025 was pressed", _dateTimeGenerator);
        }

        private void btn2026_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2026 was pressed", _dateTimeGenerator);
        }
    }
}