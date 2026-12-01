using System.Windows;

namespace CarLogger
{
    public partial class ModelWindow : Window
    {
        private ILogger _logger;
        private IDateTimeGenerator _dateTimeGenerator;

        public ModelWindow(ILogger logger, IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();

            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;
        }

        private void btnSuv_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button SUV was pressed", _dateTimeGenerator);
        }

        private void btnTruck_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button Truck was pressed", _dateTimeGenerator);
        }

        private void btnSedan_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button Sedan was pressed", _dateTimeGenerator);
        }
    }
}