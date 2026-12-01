using System.Windows;

namespace CarLogger
{
    public partial class MainWindow : Window
    {
        // THESE TWO LINES CONTROL THE WHOLE PROGRAM. CHANGE ONLY THESE TO SWAP COMPONENTS.
        private ILogger _logger = new MessageBoxLogger();
        private IDateTimeGenerator _dateTimeGenerator = new NowDateTimeGenerator();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnMake_Click(object sender, RoutedEventArgs e)
        {
            MakeWindow window = new MakeWindow(_logger, _dateTimeGenerator);
            window.Owner = this;
            window.ShowDialog();
        }

        private void btnModel_Click(object sender, RoutedEventArgs e)
        {
            ModelWindow window = new ModelWindow(_logger, _dateTimeGenerator);
            window.Owner = this;
            window.ShowDialog();
        }

        private void btnYear_Click(object sender, RoutedEventArgs e)
        {
            YearWindow window = new YearWindow(_logger, _dateTimeGenerator);
            window.Owner = this;
            window.ShowDialog();
        }
    }
}