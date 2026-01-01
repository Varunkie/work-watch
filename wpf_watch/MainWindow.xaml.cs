using System.Diagnostics;
using System.Media;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace wpf_watch
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer _dispatcherTimer;

        private int _workTime;
        private int _restTime;

        private int _currentMinutes;
        private int _currentSeconds;

        private bool _shouldMinimize;
        private int _warningTime;

        private bool _workActivity;
        private bool _isWorking;
        private bool _isPaused;
        private bool _showContinue;

        public MainWindow()
        {
            InitializeComponent();

            _dispatcherTimer = new DispatcherTimer();
            _dispatcherTimer.Tick += new EventHandler(Dispatcher_Tick);
            _dispatcherTimer.Interval = new TimeSpan(0, 0, 0, 1, 0);
        }

        public void StartWatch(int workTime, int restTime)
        {
            if (_isWorking) return;
            _isWorking = true;

            ConfigPanel.Visibility = Visibility.Hidden;
            ActionPanel.Visibility = Visibility.Visible;

            _dispatcherTimer.Start();
            _workActivity = false;
            _workTime = workTime;
            _restTime = restTime;

            StartActivity();
            PopulateWatch();
        }

        public void StopWatch()
        {
            if (!_isWorking) return;
            _isWorking = false;

            ConfigPanel.Visibility = Visibility.Visible;
            ActionPanel.Visibility = Visibility.Hidden;

            _dispatcherTimer.Stop();
        }

        public void PauseWatch()
        {
            if (_isPaused) return;
            _isPaused = true;

            PauseButton.Content = "Resume";
            ShowInTaskbar = true;

            _dispatcherTimer.Stop();
        }

        public void ResumeWatch()
        {
            if (!_isPaused) return;
            _isPaused = false;

            PauseButton.Content = "Pause";

            _dispatcherTimer.Start();
        }

        private void UpdateWatch()
        {
            if (_warningTime > 0)
            {
                _warningTime -= 1;
                if (_warningTime <= 0)
                {
                    HideByWarn();
                }
            }

            if (_currentSeconds > 0)
            {
                _currentSeconds -= 1;
                if (_currentSeconds <= 0 
                    && _currentMinutes <= 0)
                {
                    SwitchActivity();
                }
            }
            else
            {
                if (_currentMinutes > 0)
                {
                    _currentMinutes -= 1;
                    _currentSeconds = 59;
                }
                else
                {
                    _currentMinutes = 0;
                    _currentSeconds = 0;
                    SwitchActivity();
                }
            }

            if (_currentSeconds < 5 && _currentMinutes <= 0)
            {
                SystemSounds.Exclamation.Play();
            }

            PopulateWatch();
        }

        private void PopulateWatch()
        {
            if (_currentMinutes < 10)
            {
                MinTextBox.Text = $"0{_currentMinutes}";
            }
            else
            {
                MinTextBox.Text = _currentMinutes.ToString();
            }

            if (_currentSeconds < 10)
            {
                SecTextBox.Text = $"0{_currentSeconds}";
            }
            else
            {
                SecTextBox.Text = _currentSeconds.ToString();
            }

            if (_warningTime > 0)
            {
                if (_shouldMinimize)
                {
                    WarnLabel.Content = $"Minimizing in {_warningTime} seconds...";
                }
                else
                {
                    WarnLabel.Content = $"Beep! Timeout!";
                }
            }
        }

        private void SwitchActivity()
        {
            if (_workActivity) StopActivity();
            else ContinueActivity();
        }

        private void StartActivity()
        {
            if (_workActivity) return;
            _workActivity = true;

            PauseButton.Content = "Pause";
            ActionImage.Source = WorkImage.Source;
            ActionLabel.Content = "Work!!!";
            WarnLabel.Visibility = Visibility.Visible;

            _currentMinutes = _workTime;
            _currentSeconds = 5;

            _showContinue = false;
            _shouldMinimize = true;
            _warningTime = 5;
        }

        private void StopActivity()
        {
            if (!_workActivity) return;
            _workActivity = false;

            ActionImage.Source = RestImage.Source;
            ActionLabel.Content = "Rest!!!";
            WindowState = WindowState.Maximized;
            WarnLabel.Visibility = Visibility.Visible;

            _currentMinutes = _restTime;
            _currentSeconds = 59;

            _showContinue = false;
            _shouldMinimize = false;
            _warningTime = 3;
        }

        private void ContinueActivity()
        {
            PauseButton.Content = "Continue?";

            _showContinue = true;
        }

        private void HideByWarn()
        {
            WarnLabel.Visibility = Visibility.Hidden;
            if (_shouldMinimize) WindowState = WindowState.Minimized;
        }

        private bool IsNumber(string text)
        {
            Regex regex = new Regex("[^0-9]+"); // Adjust regex for desired number format
            return regex.IsMatch(text);
        }

        private void Dispatcher_Tick(object sender, EventArgs e)
        {
            if (_showContinue) return;

            UpdateWatch();
        }

        private void WorkTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = IsNumber(e.Text);
        }

        private void RestTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = IsNumber(e.Text);
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(WorkTextBox.Text, out int workTime)
                && int.TryParse(RestTextBox.Text, out int restTime))
            {
                System.Console.WriteLine($"Work: {workTime}");
                StartWatch(workTime, restTime);
            }
            else
            {
                // Error handling
            }
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            StopWatch();
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            if (_showContinue)
            {
                StartActivity();
                PopulateWatch();
            }
            else
            {
                if (!_isPaused)
                {
                    PauseWatch();
                }
                else
                {
                    ResumeWatch();
                }
            }
        }
    }
}