using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using foroosh.windows;

namespace foroosh
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void app_startup(object sender,StartupEventArgs e)
        {
            win_login w_n = new win_login();
            w_n.ShowDialog();
            win_main win_m = new win_main();
            win_m.ShowDialog();

        }
    }
}
