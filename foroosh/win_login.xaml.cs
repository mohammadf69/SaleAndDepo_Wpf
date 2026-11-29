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
using System.Windows.Shapes;
using foroosh.windows;
using Microsoft.Win32;
using foroosh.Madule;
using DataAccessLayer;
using System.Security.Cryptography;
using System.Net;

namespace foroosh
{
    /// <summary>
    /// Interaction logic for win_login.xaml
    /// </summary>
    public partial class win_login : Window
    {
        public win_login()
        {
            InitializeComponent();
        }
        anbarzamzamEntities db = new anbarzamzamEntities();
        private void Btn_enter_Click(object sender, RoutedEventArgs e)
        {
            /////////////////////////////////////////////////استفاده از  الگوریتم رمزنگاری برای پسوورد
            SHA256CryptoServiceProvider sha2 = new SHA256CryptoServiceProvider();
            byte[] B1;
            byte[] B2;
            B1 = UTF8Encoding.UTF8.GetBytes(password.Password.Trim());
            B2 = sha2.ComputeHash(B1);
            string userpasswordhashed = BitConverter.ToString(B2);
            ////////////////////////////////////////////////اتصال به جدول user
            var query = from u in db.users
            where u.useractive==1
            where u.userusername==txt_user.Text.Trim()
            where u.userpassword== userpasswordhashed
                        select u;
            var user = query.ToList();
            ///////////////////////////////////////////////////////برسی کردن نام کاربری
            if (user.Count==1)
            {
                RegistryKey usernamekey = Registry.CurrentUser.CreateSubKey("software\\foroosh");

                try
                {
                    usernamekey.SetValue("usernameregistery", txt_user.Text.Trim());
                    /////بدست اوردن مشخصات کاربر واد شده
                    publicvariable.gusername = user[0].username;
                    publicvariable.guserfamily = user[0].userfamily;
                    publicvariable.guserid = user[0].userid;


                    /////////////////////////////////بدست اوردن اطلاعات کامپیوتر واسم کامپیوتر
                    string computername = Environment.MachineName;
                    string ipname = "";
                    //IPHostEntry IPE = Dns.GetHostEntry(computername);
#pragma warning disable CS0618 // Type or member is obsolete
                    IPHostEntry IPE = Dns.GetHostByName(computername);
#pragma warning restore CS0618 // Type or member is obsolete
                    IPAddress[] IPA = IPE.AddressList;
                    ipname = IPA[0].ToString();
                    /////////////////////////////////////////ثبت اطلاعات  ورود وخروج کاربران
                    UserLog UL = new UserLog();
                    UL.ComputerName = computername;
                    UL.IPAddress = ipname;
                    UL.UserID = publicvariable.guserid;
                    UL.InterDateTime = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text)) + "-" + string.Format("{0:HH:mm:dd}", DateTime.Now);
                    db.UserLogs.Add(UL);
                    db.SaveChanges();


                 }
                catch 
                {

                    MessageBox.Show("درهنگام ورودکاربر به سیستم مشکلی به وجود امد");
                }
                finally
                {

                    usernamekey.Close();
                }


                this.Close();
            }
            else
            {
                MessageBox.Show("با این نام کاربری وهیچ کاربر فعلی یافت نشد", "سیستم ورود", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }
        }

        private void Btn_exit_Click(object sender, RoutedEventArgs e)
        {
            System.Environment.Exit(0);

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ///دستورات ریجستری
          
            setdate();
            ///تنظیم کرسر بر رو نام کاربری////
            password.Focus();

            
          
        }

        private void setdate()
        {

            day_name.Content = calendar.SelectedDate.PersianDayOfWeek;
            day_num.Content = calendar.SelectedDate.Day;
            mounth.Content = calendar.SelectedDate.MonthAsPersianMonth;
            year.Content = calendar.SelectedDate.Year;
        }

        private void Rectangle_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
    }
}
