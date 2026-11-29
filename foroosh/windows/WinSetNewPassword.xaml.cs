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
using System.Security.Cryptography;
using DataAccessLayer;
namespace foroosh
{
    /// <summary>
    /// Interaction logic for WinSetNewPassword.xaml
    /// </summary>
    public partial class WinSetNewPassword : Window
    {
        public WinSetNewPassword()
        {
            InitializeComponent();
        }
        anbarzamzamEntities db = new anbarzamzamEntities();
        private void Btn_exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ImgExit_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            passold.Focus();
            lbl_users.Content = publicvariable.gusername + " " + publicvariable.guserfamily;
        }

        private void Btn_sabt_Click(object sender, RoutedEventArgs e)
        {
            if (passnew.Password==""||passold.Password=="")
            {
                MessageBox.Show("رمز  قدیم  یا مرز جدید نباید خالی باشد", "هشدار", MessageBoxButton.OK, MessageBoxImage.None);
                return;
            }
            try
            {
                SHA256CryptoServiceProvider sha_oldpass = new SHA256CryptoServiceProvider();
                byte[] b1_oldpass;
                byte[] b2_oldpass;
                b1_oldpass = UTF8Encoding.UTF8.GetBytes(passold.Password.Trim());
                b2_oldpass = sha_oldpass.ComputeHash(b1_oldpass);
                string useroldpass = BitConverter.ToString(b2_oldpass);
                var query = (from i in db.users
                             where i.userid == publicvariable.guserid
                             where i.userpassword == useroldpass
                             select i);
                var result = query.ToList();
                if (result.Count==0)
                {
                      MessageBox.Show("رمز عبور قدیمی اشتباه وارد شده است", "هشدار", MessageBoxButton.OK, MessageBoxImage.None);
                return;
                }
                else if (result.Count==1)
                {
                    SHA256CryptoServiceProvider sha_newpass = new SHA256CryptoServiceProvider();
                    byte[] b1_newpass;
                    byte[] b2_newpass;
                    b1_newpass = UTF8Encoding.UTF8.GetBytes(passnew.Password.Trim());
                    b2_newpass = sha_newpass.ComputeHash(b1_newpass);
                    string usernewpass = BitConverter.ToString(b2_newpass);
                    /////////////////////////////////////////////برای به روز رسانی وثبت در جدول
                    var upasswordquery = (from i in db.users where i.userid == publicvariable.guserid select i).SingleOrDefault();
                    upasswordquery.userpassword = usernewpass;
                    db.SaveChanges();
                    MessageBox.Show("اطلاعات به ثبت رسید", "ثبت", MessageBoxButton.OK, MessageBoxImage.Information);
                   
                    this.Close();



                }
            }
            catch 
            {
                MessageBox.Show("در ثبت اطلاعات مشکلی به وجود امده است", "هشدار", MessageBoxButton.OK, MessageBoxImage.None);
                this.Close();
            }
          
            
        }
    }
}
