using System;
using System.Collections.Generic;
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
using System.Windows.Threading;

namespace foroosh
{
    /// <summary>
    /// Interaction logic for clock.xaml
    /// </summary>
    public partial class clock : UserControl
    {

        System.Timers.Timer mytime = new System.Timers.Timer();
       
        public clock()
        {
          
            InitializeComponent();
            persianCalendar.Content = calender.Text + " " + calender.SelectedDate.PersianDayOfWeek;
            mytime.Elapsed += new System.Timers.ElapsedEventHandler(time_elapsed);
            mytime.Enabled = true;
        }

        private void time_elapsed(object sender,System.Timers.ElapsedEventArgs e)
        {
            this.Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(() =>
                {
                    secondHand.Angle = DateTime.Now.Second * 6;
                    minuteHand.Angle = DateTime.Now.Minute * 6;
                    hourHand.Angle = (DateTime.Now.Hour * 30) + (DateTime.Now.Minute * 0.5);


                }));


           

        }
    }
}
