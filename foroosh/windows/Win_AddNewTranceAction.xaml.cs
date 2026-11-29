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
    public partial class Win_AddNewTranceAction : Window
    {
        public Win_AddNewTranceAction()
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
           
            txt_count.Focus();
            /////////نمایش اطلاعات در لیبل ها
            title_name.Content = this.productname;
            lbl_usernaem.Content = publicvariable.gusername.Trim() + " " + publicvariable.guserfamily;
            lbl_date.Content = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text));
            ///////////////////////////خروجی  کمبو باگس
            cmb_invertory.SelectedIndex = 0;
            cmb_invertory.Items.Add("افزودن به موجودی");
            cmb_invertory.Items.Add("کسر از موجودی");

        }

        private void Txt_sell_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex r = new Regex("[^0-9]+");
            e.Handled = r.IsMatch(e.Text);
        }

      
        private bool nullablle()
        {
            if (txt_count.Text == "")
            {
                MessageBox.Show("لطفا  تعداد راوارد کنید", "خطا", MessageBoxButton.OK, MessageBoxImage.Warning);
                txt_count.Focus();
                return false;
            }
          
            return true;

        }

        private void Btn_sabt_Click_1(object sender, RoutedEventArgs e)
        {

            if (!nullablle())
            {
                return;
            }
            using (TransactionScope tn = new TransactionScope())
            {
                
                try {
                /////////////////ذخیره در دیتا بیس
              
                inventory  i= new inventory();
         
                i.inventorydate = lbl_date.Content.ToString();

                if (cmb_invertory.SelectedIndex == 0)
                {
                    i.inventorycount = Convert.ToInt64(txt_count.Text);
                }
                else if (cmb_invertory.SelectedIndex == 1)
                {
                    i.inventorycount = -Convert.ToInt64(txt_count.Text);
                }
                i.inventorydesc = txt_desc.Text;
                i.productid= this.productid;
                i.userid = publicvariable.guserid;
                

                db.inventories.Add(i);
                db.SaveChanges();
                    //////////////////////////////برای  بروز رسانی جول پروداکت
                    db.sp_updateinv_product(i.inventorycount, productid);
                    db.SaveChanges();
                    tn.Complete();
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