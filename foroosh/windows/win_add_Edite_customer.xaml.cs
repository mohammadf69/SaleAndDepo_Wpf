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

namespace foroosh
{
    /// <summary>
    /// Interaction logic for win_add_customer.xaml
    /// </summary>
    public partial class win_add_Edite_customer : Window
    {
        public win_add_Edite_customer()
        {
            InitializeComponent();
        }

        public  byte win_type;
        public string cname;
        public string ctel;
        public string cAddress;
        public int Cid;
        anbarzamzamEntities db = new anbarzamzamEntities();
        private void Img_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        private void Btn_exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Btn_sabt_Click(object sender, RoutedEventArgs e)
        {
            if (!checknullable())
            {
                return;
            }

            try
            {
                switch (win_type)
                {
                    case 1:///////////////block new customer
                        {
                            /////////////////////////////////////ثبت در جدول مشتری
                            customer c = new customer();
                            c.customername = txt_customername.Text.Trim();
                            c.customertel = txt_tellcustomer.Text.Trim();
                            c.customeraddress = txt_customeraddress.Text.Trim();
                            c.startdate = lbl_date.Content.ToString();
                            c.userid = publicvariable.guserid;
                            c.customeractive = 1;
                            db.customers.Add(c);
                            db.SaveChanges();
                            MessageBox.Show("مشتری جدید با موفقیت ثبت شد", "ثبت", MessageBoxButton.OK, MessageBoxImage.Information);
                            break;
                        }
                    case 2:////////////////////////block update
                        {
                            customer cu = (from c in db.customers where c.customerid == this.Cid select c).SingleOrDefault();
                            cu.customername = txt_customername.Text.Trim();
                            cu.customertel = txt_tellcustomer.Text.Trim();
                            cu.customeraddress = txt_customeraddress.Text.Trim();
                            cu.userid = publicvariable.guserid;
                            ////cu.updatedate = lbl_date.Content.ToString();
                            db.SaveChanges();
                            MessageBox.Show(" اطلاعات با موفقیت بروز رسانی شد", "بروزرسانی", MessageBoxButton.OK, MessageBoxImage.Information);
                            break;
                        }
                }
            }
            catch
            {

                MessageBox.Show("در ارتباط با دیتا بیس مشکل به وجود امد لطفا دوباره سعی کنید", "اخطار", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                this.Close();
            }
           

        }
        private bool checknullable()
        {
            if (txt_customername.Text=="")
            {
                MessageBox.Show("نام مشتری خالی می باشد","اخطار",MessageBoxButton.OK,MessageBoxImage.Error);
                txt_customername.Focus();
                return false;
            }
            if (txt_tellcustomer.Text=="")
            {
                MessageBox.Show(" تلفن مشتری خالی است", "اخطار", MessageBoxButton.OK, MessageBoxImage.Error);
                txt_tellcustomer.Focus();
                return false;

            }
          
            return true;

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            ///////برای نمایش تاریخ و نام کاربری
            txt_customername.Focus();   
            lbl_username.Content = publicvariable.gusername + " " + publicvariable.guserfamily;
            lbl_date.Content = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text));
            /////////برای فعال کردن هماهنگی با  دکمه ویرایش
            switch (win_type)
            {
                case 2:
                txt_customername.Text = this.cname;
                 txt_tellcustomer.Text = this.ctel;
                 txt_customeraddress.Text = this.cAddress;

                    break;
            }
        }

        private void Txt_tellcustomer_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            //////ورود متن  فقط به صورت عدد
            Regex r = new Regex("[^0-9]+");
            e.Handled = r.IsMatch(e.Text);
        }
    }
}
