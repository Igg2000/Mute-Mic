using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Gma.System.MouseKeyHook;
using Microsoft.Win32;
using NAudio.CoreAudioApi;

namespace Mute_Mic
{
    public partial class MainWindow : Window
    {
        MMDeviceEnumerator enumerator;
        MMDevice mic;
        ToastWindow toastWindow;
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            // Obtener el dispositivo de captura predeterminado (micrófono)
            enumerator = new MMDeviceEnumerator();
            mic = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);
            setHotKeys();
            setUIMuted(mic.AudioEndpointVolume.Mute);

            TrayIcon.TrayLeftMouseDown += (sender, e) => RestoreWindow();

            //Minimizar al abrir
            this.Hide();

            // Minimizar a la bandeja al cerrar
            this.StateChanged += (s, e) =>
            {
                if (this.WindowState == WindowState.Minimized)
                {
                    this.Hide();
                }
            };
        }


        private void setHotKeys()
        {
            //Esto es usando el paquete de nugget de GlobalMouseKeyHook
            var muteCombination = Combination.FromString("Control+M");
            Action actionMute = () => { mute(); };

            var assignment = new Dictionary<Combination, Action>
            {
                {muteCombination, actionMute},
            };
            Hook.GlobalEvents().OnCombination(assignment);
        }

        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            mute();
        }

        //// Esta forma no lo pilla si la app no tiene el foco
        //private void Window_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.Key == Key.M && Keyboard.Modifiers == ModifierKeys.Control)
        //    {
        //        mute();
        //    }
        //}

        private void mute()
        {
            
            bool isMuted = mic.AudioEndpointVolume.Mute;
            mic.AudioEndpointVolume.Mute = !isMuted; // Alternar estado
            isMuted = mic.AudioEndpointVolume.Mute;
            setUIMuted(isMuted);

            Console.WriteLine($"Micrófono {(isMuted ? "muteado" : "desmuteado")}.");
            // Mostrar notificación
            string message = !isMuted ? "Micrófono activado 🎙️" : "Micrófono muteado 🔇";
            if (toastWindow != null) { toastWindow.Close(); }
            Application.Current.Dispatcher.Invoke(() =>
            {
                toastWindow = new ToastWindow(message);
            });
        }

        private void setUIMuted(bool isMuted)
        {
            String colorHEX;
            String borderColorHEX;
            String textLabel;

            if (isMuted)
            {
                colorHEX = "#C0392B";
                borderColorHEX = "#E74C3C";
                textLabel = "Muteado";
            } else
            {
                colorHEX = "#16A085";
                borderColorHEX = "#1ABC9C";
                textLabel = "Encendido";
            }

            MutedColor.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorHEX));
            MutedColor.Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(borderColorHEX));
            MutedLabel.Content = textLabel;

            // Actualizar el botón
            MuteButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorHEX));

            // Acceder a los elementos dentro del template del botón
            MuteButton.ApplyTemplate(); // Asegurar que el template esté aplicado

            var template = MuteButton.Template;
            if (template != null)
            {
                // Buscar la línea de mute (X) y el texto de estado
                var muteLine = template.FindName("MuteLine", MuteButton) as System.Windows.Shapes.Path;
                var statusText = template.FindName("StatusText", MuteButton) as TextBlock;

                if (isMuted)
                {
                    // Mostrar la X de mute
                    if (muteLine != null)
                        muteLine.Visibility = Visibility.Visible;
                    if (statusText != null)
                        statusText.Text = "Muteado";
                }
                else
                {
                    // Ocultar la X de mute
                    if (muteLine != null)
                        muteLine.Visibility = Visibility.Collapsed;
                    if (statusText != null)
                        statusText.Text = "Encendido";
                }
            }
        }

        // Comandos para el menú del ícono
        private void ToggleMute(object sender, RoutedEventArgs e)
        {
            mute();
        }
        
        private void WindowsStartup(object sender, RoutedEventArgs e)
        {
            RegistryKey rk = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
            rk.SetValue("Mic Mute", System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
        }

        private void RestoreWindow()
        {
            Application.Current.MainWindow.WindowState = WindowState.Normal;
            //Application.Current.MainWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            //// Centra manualmente la ventana
            //Application.Current.MainWindow.Left = (SystemParameters.PrimaryScreenWidth - this.Width) / 2 - 200;
            //Application.Current.MainWindow.Top = (SystemParameters.PrimaryScreenHeight - this.Height) / 2 - 200;
            //Application.Current.MainWindow.WindowState = WindowState.Normal;
            Application.Current.MainWindow.Show();
            Application.Current.MainWindow.Activate();
        }

        private void ExitApp(object sender, RoutedEventArgs e)
        {
            TrayIcon.Dispose();
            Application.Current.Shutdown();
        }
    }
}
