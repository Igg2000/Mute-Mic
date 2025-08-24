using System;
using System.Windows;
using System.Windows.Threading;


namespace Mute_Mic
{
    public partial class ToastWindow : Window
    {
        private DispatcherTimer _timer;

        public ToastWindow(string message)
        {
            InitializeComponent();
            ToastMessage.Text = message;
            PositionWindow(); // Posiciona en la esquina inferior derecha
            ShowToast();
        }

        private void PositionWindow()
        {
            // Posiciona la ventana en la esquina inferior derecha
            var desktopWorkingArea = SystemParameters.WorkArea;
            this.Left = desktopWorkingArea.Right - this.Width - 10;
            this.Top = desktopWorkingArea.Bottom - this.Height - 10;
        }

        private void ShowToast()
        {
            this.Show();
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(3); // Duración de la notificación
            _timer.Tick += (sender, e) => { this.Close(); _timer.Stop(); };
            _timer.Start();
        }
    }
}