using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;

namespace ElsoProba
{
    enum merre { jobbra, balra, fel, le };
    public partial class MainWindow : Window
    {
        bool fel, le, jobb, bal;

        DispatcherTimer jatekTimer = new DispatcherTimer();

        public static int playerSpeed = 4;
        public static System.Windows.Media.ImageSourceConverter converter = new System.Windows.Media.ImageSourceConverter();
        public MainWindow()
        {
            this.InitializeComponent();


            jatekTimer.Tick += jatekTimerEvent;
            jatekTimer.Interval = TimeSpan.FromMilliseconds(16);
            jatekTimer.Start();
            this.KeyDown += MainWindow_KeyDown;
            this.KeyUp += MainWindow_KeyUp;
        }

        private void MainWindow_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.W:
                    fel = false;
                    BOBBY.Source = (ImageSource)converter.ConvertFrom(new Uri("/ElsoProba;component/Assets/Images/bobby_hatra.png", UriKind.Relative));
                    break;
                case Key.S:
                    le = false;
                    BOBBY.Source = (ImageSource)converter.ConvertFrom(new Uri("/ElsoProba;component/Assets/Images/bobby_elore.png", UriKind.Relative));
                    break;
                case Key.A:
                    bal = false;
                    BOBBY.Source = (ImageSource)converter.ConvertFrom(new Uri("/ElsoProba;component/Assets/Images/bobby_balra.png", UriKind.Relative));
                    break;
                case Key.D:
                    jobb = false;
                    BOBBY.Source = (ImageSource)converter.ConvertFrom(new Uri("/ElsoProba;component/Assets/Images/bobby_jobbra.png", UriKind.Relative));
                    break;
            }
        }
        private void CenterImage(object sender, SizeChangedEventArgs e)
        {
            if (MyCanvas.ActualWidth > 0 && Hatter.ActualWidth > 0)
            {
                double left = (MyCanvas.ActualWidth - Hatter.ActualWidth) / 2;
                double top = (MyCanvas.ActualHeight - Hatter.ActualHeight) / 2;

                Canvas.SetLeft(Hatter, left);
                //Canvas.SetTop(Hatter, top);
            }
        }

        private void jatekTimerEvent(object sender, EventArgs e)
        {
            try
            {
                double balPoz = Canvas.GetLeft(BOBBY);
                if (double.IsNaN(balPoz)) balPoz = 0;

                double felsoPoz = Canvas.GetTop(BOBBY);
                if (double.IsNaN(felsoPoz)) felsoPoz = 0;

                if (bal == true)
                {
                    Canvas.SetLeft(BOBBY, balPoz - playerSpeed);
                }
                if (jobb == true)
                {
                    Canvas.SetLeft(BOBBY, balPoz + playerSpeed);
                }
                if (fel == true)
                {
                    Canvas.SetTop(BOBBY, felsoPoz - playerSpeed);
                }
                if (le == true)
                {
                    Canvas.SetTop(BOBBY, felsoPoz + playerSpeed);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba a timerben : " + ex.Message);
            }

        }


        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.W:
                    if (!fel) BOBBY.Source = (ImageSource)converter.ConvertFrom(new Uri("/ElsoProba;component/Assets/Images/bobby_gifs/bobby_fel_megy.gif", UriKind.Relative));
                    fel = true;
                    break;
                case Key.S:
                    if (!le) BOBBY.Source = (ImageSource)converter.ConvertFrom(new Uri("/ElsoProba;component/Assets/Images/bobby_gifs/bobby_le_megy.gif", UriKind.Relative));

                    le = true;
                    break;
                case Key.A:
                    if (!bal) BOBBY.Source = (ImageSource)converter.ConvertFrom(new Uri("/ElsoProba;component/Assets/Images/bobby_gifs/bobby_balra_megy.gif", UriKind.Relative));
                    bal = true;
                    break;
                case Key.D:
                    if (!jobb) BOBBY.Source = (ImageSource)converter.ConvertFrom(new Uri("/ElsoProba;component/Assets/Images/bobby_gifs/bobby_jobbra_megy.gif", UriKind.Relative));
                    jobb = true;
                    break;

            }


        }
    }
}
