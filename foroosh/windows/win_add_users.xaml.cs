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
using DataAccessLayer;
using foroosh.Madule;
using System.Text.RegularExpressions;
using System.Security.Cryptography;

namespace foroosh
{
    /// <summary>
    /// Interaction logic for win_add_customer.xaml
    /// </summary>
    public partial class win_add_user : Window
    {
        public win_add_user()
        {
            InitializeComponent();
        }
        /// /////////////////برای  استفاده کردن از خاصیت و تعیین جدول برای ویرایش
        public int userid { get; set; }
        public byte win_type { get; set; }
        public string username { get; set; }
        public string userfamily { get; set; }
        public string usertel { get; set; }
        public byte age { get; set; }
        public string usergender { get; set; }
        public string Uusername { get; set; }
        /// ////////////////////////////ب

        anbarzamzamEntities db = new anbarzamzamEntities();
        private void Img_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }





        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txt_name.Focus();
            switch (win_type)
            {
                case 1:
                    {
                        break;
                    }
                case 2:
                    {

                        /////////برای نمایش در قسمت ویرایش
                        txt_name.Text = username;
                        txt_userfamily.Text = userfamily;
                        txt_usertell.Text = usertel;
                        txt_userage.Text = age.ToString();
                        txt_username.Text = Uusername;
                        txt_username.IsEnabled = false;
                        txtpassword.Password = "**********";
                        txtpassword.IsEnabled = false;
                        if (usergender == "خانم")
                        {
                            Rdb_Woman.IsChecked = true;

                        }
                        else
                        {
                            Rdb_Man.IsChecked = true;
                        }
                        break;
                    }
        }
        }

        private void Txt_tellcustomer_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
          
        }

        private void Txt_usertell_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            //////ورود متن  فقط به صورت عدد
            Regex r = new Regex("[^0-9]+");
            e.Handled = r.IsMatch(e.Text);
        }

        private void Txt_userage_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            //////ورود متن  فقط به صورت عدد
            Regex r = new Regex("[^0-9]+");
            e.Handled = r.IsMatch(e.Text);
        }

        private void Btn_exituser_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Btn_sabtuser_Click(object sender, RoutedEventArgs e)
        {
            if (!cheacknulable())
            {
                return;
            }

            try
            {

                if (win_type == 1)
                {
                    ///////////////////////////////////////////////////////////////////////چک  کردن username تکراری
                    var query = from i in db.users
                                where i.userusername == txt_username.Text.Trim()
                                select i;
                    var result = query.ToList();
                    if (result.Count > 0)
                    {
                        MessageBox.Show("نام کابر از قبل وچود دارد", "ثبت کاربر", MessageBoxButton.OK, MessageBoxImage.Information);
                        txt_username.Focus();
                        return;
                    }
                    ///////////////////////////////////الگوریتم رمز نگاری برای پسورد
                    SHA256CryptoServiceProvider sha2 = new SHA256CryptoServiceProvider();
                    byte[] B1;
                    byte[] B2;
                    B1 = UTF8Encoding.UTF8.GetBytes(txtpassword.Password.Trim());
                    B2 = sha2.ComputeHash(B1);
                    string userpasswordhashed = BitConverter.ToString(B2);
                    ////////////////////////////////////////////////////////////////////////ثبت کاربر جدید
                    user u = new user();
                    u.username = txt_name.Text.Trim();
                    u.userfamily = txt_userfamily.Text.Trim();
                    u.usertell = txt_usertell.Text.Trim();
                    u.userage = Convert.ToByte(txt_userage.Text.Trim());
                    u.userusername = txt_username.Text.Trim();
                    u.userpassword = userpasswordhashed;

                    if (Rdb_Man.IsChecked == true)
                    {
                        u.usergender = 1;
                    }
                    else
                    {
                        u.usergender = 2;
                    }
                    u.useractive = 1;
                    u.userstartdate = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender1.Text));
                    db.users.Add(u);
                    db.SaveChanges();
                    MessageBox.Show("کاربر جدید ثبت شد", "ثبت کاربر", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else if(win_type==2)

                {
                    user ul = (from i in db.users where i.userid == userid select i).SingleOrDefault();
                    ul.username = txt_name.Text.Trim();
                    ul.userfamily = txt_userfamily.Text.Trim();
                    ul.userage = Convert.ToByte(txt_userage.Text.Trim());
                    ul.usertell = txt_usertell.Text.Trim();

                    if (Rdb_Man.IsChecked == true)
                    {
                        ul.usergender = 1;
                    }
                    else if (Rdb_Woman.IsChecked == true)
                    {
                        ul.usergender = 2;
                    }
                    db.SaveChanges();

                    MessageBox.Show("بروز رسانی انجام شد", "ویرایش", MessageBoxButton.OK, MessageBoxImage.Information);

                }
            }

            catch
            {
                MessageBox.Show("در سیستم مشکلی به وجود امد.لطفا دوباره تلاش کنید", "خطا", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                this.Close();

            }
            
        }
        private bool cheacknulable()
        {
            if (txt_name.Text=="")
            {
                MessageBox.Show("نام کاربری خالی است", "اخطار", MessageBoxButton.OK, MessageBoxImage.Warning);
                txt_name.Focus();
                return false;
            }
            if (txt_userfamily.Text=="")
            {
                MessageBox.Show("فامیل کاربر خالی است", "اخطار", MessageBoxButton.OK, MessageBoxImage.Warning);
                txt_userfamily.Focus();
                return false;
            }
            if (txt_usertell.Text=="")
            {
                MessageBox.Show("تلفن کاربری خالی است", "اخطار", MessageBoxButton.OK, MessageBoxImage.Warning);
                txt_usertell.Focus();
                return false;
            }
            if (txt_userage.Text=="")
            {
                MessageBox.Show("سن کاربری خالی است", "اخطار", MessageBoxButton.OK, MessageBoxImage.Warning);
                txt_userage.Focus();
                return false;
            }
            if (txt_username.Text=="")
            {
                MessageBox.Show("نام کاربری خالی است", "اخطار", MessageBoxButton.OK, MessageBoxImage.Warning);
                txt_username.Focus();
                return false;
            }
            if (txtpassword.Password=="")
            {
                MessageBox.Show("رمزعبور خالی است", "اخطار", MessageBoxButton.OK, MessageBoxImage.Warning);
                txt_username.Focus();
                return false;
            }
            return true;

        }
    }
}
