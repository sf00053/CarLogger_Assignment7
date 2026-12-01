using System.Windows;

namespace CarLogger
{
    public partial class MakeWindow : Window
    {
        private ILogger _logger;
        private IDateTimeGenerator _dateTimeGenerator;

        public MakeWindow(ILogger logger, IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();

            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;
        }

        private void btnToyota_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Make button Toyota was pressed", _dateTimeGenerator);
        }

        private void btnFord_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Make button Ford was pressed", _dateTimeGenerator);
        }

        private void btnHonda_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Make button Honda was pressed", _dateTimeGenerator);
        }
    }
}