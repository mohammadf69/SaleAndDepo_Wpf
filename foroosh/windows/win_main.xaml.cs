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
using foroosh.Madule;
using DataAccessLayer;

namespace foroosh.windows
{
    /// <summary>
    /// Interaction logic for win_main.xaml
    /// </summary>
    public partial class win_main : Window
    {
        public win_main()
        {
            InitializeComponent();
        }
        anbarzamzamEntities db = new anbarzamzamEntities();
        private void Btn_ErtebatBaMa(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Contact information is not configured.", "Contact", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void Btn_exit(object sender, RoutedEventArgs e)
        {
            //////////////////////////ثبت سیسیتم خروج از سیستم
            db.sp_update_exittime(publicvariable.guserid, string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text)) + "-" + string.Format("{0:HH:mm:dd}", DateTime.Now)); 
            db.SaveChanges();
            System.Environment.Exit(0);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            lbl_name.Content = publicvariable.gusername;
            lbl_family.Content = publicvariable.guserfamily;
            /////////////////////////////////////////
            lbl_time.Content = string.Format("{0:HH:mm:dd}", DateTime.Now);

            setwindow();
            ////////////////////نمایش داخل مستطیل ها
            ///نمایش کل فاکتور
            var query = (from i in db.invoices select i);
            var result = query.ToList();
            lbl_total_invoice.Content = result.Count();
            //////////////////////////////
            //////////نمایش اخرین فاکتور
            lbl_number_invoice.Content = result[result.Count - 1].invoiceid;
            //////////////////////////
            //////////////نمایش پرفروش ترین کالا
            var query1 = db.sp_porfroosh_kala().ToList();
            lbl_best_selleing_product.Content = query1[0].ProductName;
        }
        private void btn_showuser_click(object sender, RoutedEventArgs e)
        {
            /////نمایش فرم تعریف کاربران
            var query = from ua in db.user_access where ua.userid == publicvariable.guserid where ua.systempartid == 11 select ua;
            var result = query.ToList();
            if (result.Count>0)
            {
                win_users win_u = new win_users();
                win_u.ShowDialog();

            }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید","توجه",MessageBoxButton.OK,MessageBoxImage.Information);
            }


          
        }
        private void btn_newpass_click(object sender, RoutedEventArgs e)
        {
            /////تعیین سطح دسترسی تغییر پسورد
            var query = from i in db.user_access where i.userid == publicvariable.guserid where i.systempartid == 13 select i;
            var result = query.ToList();
            if (result.Count>0)
            {
                WinSetNewPassword WNST = new WinSetNewPassword();
                WNST.ShowDialog();
            }
           




        }
        private void btn_showcustomer_click(object sender, RoutedEventArgs e)
        {
            /////////نمایش  و ثبت مشتری
            var query = from i in db.user_access where i.userid == publicvariable.guserid where i.systempartid == 15 select i;
            var result = query.ToList();
            if (result.Count>0)
            {
                win_customer w_c = new win_customer();
                w_c.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }
        private void btnshow_Entre_Exit(object sender, RoutedEventArgs e)
        {
            ///////کنترل ورود و خروج کاربران
            var query = from i in db.user_access where i.userid == publicvariable.guserid where i.systempartid == 16 select i;
            var result = query.ToList();
            if (result.Count>0)
            {
                Win_ShowUserLog WN = new Win_ShowUserLog();
                WN.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void setwindow()
        {
            this.MaxHeight = 640;
            this.MinWidth = 640;
            this.MaxWidth = 1200;
            this.MinWidth = 1200;

        }

        private void Ribbon_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void Ribbon_Collapsed(object sender, RoutedEventArgs e)
        {

        }

        private void Window_Closed(object sender, EventArgs e)
        {
            //////////////////////////ثبت سیسیتم خروج از سیستم
            db.sp_update_exittime(publicvariable.guserid, string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text)) + "-" + string.Format("{0:HH:mm:dd}",DateTime.Now));
            db.SaveChanges();
            System.Environment.Exit(0);
        }
        private void btnshow_product_click(object sender, RoutedEventArgs e)
        {
            /////////سطح دسترسی نمای ش محصولات
            var query = from i in db.user_access where i.userid == publicvariable.guserid where i.systempartid == 8 select i;
            var result = query.ToList();
            if (result.Count>0)
            {
                win_product win_p = new win_product();
                win_p.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void click_wininvoice(object sender, RoutedEventArgs e)
        {
            /////سطح دسترسی برا نمایش فاکتور
            var query = from i in db.user_access where i.userid == publicvariable.guserid where i.systempartid == 19 select i;
            var result = query.ToList();
            if (result.Count>0)
            {
                win__invoice wvoice = new win__invoice();
                wvoice.Invoicetype = 1;
                wvoice.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void click_show_invoice(object sender, RoutedEventArgs e)
        {
            //////تعیین سطح دسترسی مشاهد فاکتور
            var query = from i in db.user_access where i.userid == publicvariable.guserid where i.systempartid == 19 select i;
            var result = query.ToList();
            if (result.Count>0)
            {
                win_showinvoice ws = new win_showinvoice();
                ws.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void click_show_report(object sender, RoutedEventArgs e)
        {
        }

        private void btn_show_reportlist_click(object sender, RoutedEventArgs e)
        {
            ////تعیین سطح دسترسی گزارشات پایه
            var query = from i in db.user_access where i.userid == publicvariable.guserid where i.systempartid == 26 select i;
            var result = query.ToList();
            if (result.Count>0)
            {
                win_reportlist wr = new win_reportlist();
                wr.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void RibbonButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void new_cahrt_foroosh(object sender, RoutedEventArgs e)
        {
            //////تعیین سطح دسترسی برای نمایش چارت
            var query = from i in db.user_access where i.userid == publicvariable.guserid where i.systempartid == 7 select i;
            var result = query.ToList();
            if (result.Count>0)
            {
                Win_froosh_chart wfc = new Win_froosh_chart();
                wfc.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void click_addsystem_part(object sender, RoutedEventArgs e)
        {
            ///////تعریف اجزای سیسیتم
            var query = from i in db.user_access where i.userid == publicvariable.guserid where i.systempartid == 14 select i;
            var result = query.ToList();
            if (result.Count>0)
            {
                wsystem_part sp = new wsystem_part();
                sp.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
            }


        }

        private void click_access_system_part(object sender, RoutedEventArgs e)
        {
            //////تعیین سطح دسترسی کاربران
            var query = from i in db.user_access where i.userid == publicvariable.guserid where i.systempartid == 12 select i;
            var result = query.ToList();
            if (result.Count>0)
            {
                win_users wu = new win_users();
                wu.btn_newuser.Visibility = Visibility.Hidden;
                wu.btn_edituser.Visibility = Visibility.Hidden;
                wu.btn_delluser.Visibility = Visibility.Hidden;
                wu.btn_user_access.Visibility = Visibility.Visible;
                wu.ShowDialog();
            }
           

        

        }

        private void btn_khorooj(object sender, RoutedEventArgs e)
        {
            System.Environment.Exit(0);
        }
    }
}
