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
using System.Text.RegularExpressions;
using System.Transactions;

namespace foroosh
{
    /// <summary>
    /// Interaction logic for Win_AddNewPrice.xaml
    /// </summary>
    public partial class Win_AddNewPrice : Window
    {
        public Win_AddNewPrice()
        {
            InitializeComponent();
        }
        public string productname;
        public int productid;
        anbarzamzamEntities db = new anbarzamzamEntities();
        private void Btn_exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Image2_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txt_purch.Focus();
            /////////نمایش اطلاعات در لیبل ها
            title_name.Content = this.productname;
            lbl_usernaem.Content = publicvariable.gusername.Trim() + " " + publicvariable.guserfamily;
            lbl_date.Content = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text));


        }

        private void Txt_sell_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex r = new Regex("[^0-9]+");
            e.Handled = r.IsMatch(e.Text);
        }

        private void Btn_sabt_Click(object sender, RoutedEventArgs e)
        {




        }
        private bool nullablle()
        {
            if (txt_sell.Text == "")
            {
                MessageBox.Show("لطفا  قیمت را پر کنید", "خطا", MessageBoxButton.OK, MessageBoxImage.Warning);
                txt_sell.Focus();
                return false;
            }
            else if (txt_purch.Text=="")
            {
                MessageBox.Show("لطفا  قیمت را پر کنید", "خطا", MessageBoxButton.OK, MessageBoxImage.Warning);
                txt_purch.Focus();
                return false;
            }
            return true;

        }

        private void Btn_sabt_Click_1(object sender, RoutedEventArgs e)
        {
            using (TransactionScope ts = new TransactionScope())
            {
                if (!nullablle())
                {
                    return;
                }
                try
                {
                    ////////////////////////////////////////////////////ثبت قیمت جدید
                    productprice pp = new productprice();
                    pp.productpricesell = Convert.ToInt32(txt_sell.Text.Trim());
                    pp.productpricepurch = Convert.ToInt64(txt_purch.Text.Trim());
                 
                    pp.productpricedate = lbl_date.Content.ToString();
                    pp.productpricedesc = txt_desc.Text.Trim();
                    pp.productid = this.productid;
                    pp.userid = publicvariable.guserid;
                    db.productprices.Add(pp);
                    db.SaveChanges();
                    ///////////////////////////////////////////////////////////////////////بروزرسانی قیمت جدید
                    db.sp_updatefee_product(productid, Convert.ToInt32(txt_sell.Text.Trim()),Convert.ToInt64(txt_purch.Text.Trim()));
                    db.SaveChanges();
                    


                    ts.Complete();
                    MessageBox.Show("اطلاعات با موفقیت ثبت شد", "ثبت اطلااعات", MessageBoxButton.OK, MessageBoxImage.Information);


                }
                catch
                {

                    MessageBox.Show("در ثبت اطلاعات مشکلی به وجود امد", "خطا", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                finally
                {
                    this.Close();
                }



            }
        }
    }
}