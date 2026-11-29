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
using SAPBusinessObjects.WPF.Viewer;

namespace foroosh
{
    /// <summary>
    /// Interaction logic for win_users.xaml
    /// </summary>
    public partial class win_showinvoice : Window
    {
        public win_showinvoice()
        {
            InitializeComponent();
        }
        anbarzamzamEntities database = new anbarzamzamEntities();
        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
        private void imge_close(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Rectangle_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        //////////////////متد ارتباط با پایگاه داده نمایش در دیتا گرید

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            txt_name.Focus();
            showinvoiceinfo(searchstatement);
        }

        private void Image_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        ///////////////تابع ساخت شرط برای نمایش در دیتا گرید 
        private void showinvoiceinfo(Func<string> searchinvoice)
        {
            var query = database.Database.SqlQuery<vw_invoice>("select * from vw_invoice where 1=1 "  + searchinvoice());
            var i = query.ToList();
            dataGrid_showinvoice.ItemsSource = i;


        }
        private string searchstatement()
        {
            string searchstring = " and invoicedate  between '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(c_az.Text)) + " ' and '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(c_ta.Text)) + "'";
            if (txt_name.Text != "")
            {
                searchstring += " and customername like '%" + txt_name.Text.Trim() + "%'";

            }
            if (txt_tell.Text != "")
            {
                searchstring += " and customertel like '%" + txt_tell.Text.Trim() + "%'";
            }
            if (txt_address.Text != "")
            {
                searchstring += " and customeraddress like '%" + txt_address.Text.Trim() + "%'";
            }
            if (rdb_allforosh.IsChecked == true)
            {
                searchstring += " and invoicetype=1";
            }
            else if (rdb_all_return.IsChecked == true)
            {
                searchstring += " and invoicetype=2";
            }


            return searchstring;
        }



        private void Image_search_MouseDown(object sender, MouseButtonEventArgs e)
        {

            showinvoiceinfo(searchstatement);

        }








        private void Btn_newinvoice_Click(object sender, RoutedEventArgs e)
        {
            win__invoice wa = new win__invoice();
            wa.Invoicetype = 1;
            wa.ShowDialog();
            showinvoiceinfo(searchstatement);
        }

        private void Btn_editinvioce_Click(object sender, RoutedEventArgs e)
        {
            object item = dataGrid_showinvoice.SelectedItem;
            win__invoice wa = new win__invoice
            {
                Invoicetype = 2//////edite
            };

            if (item == null)
            {
                MessageBox.Show("لطفا یک ردیف را انتخاب کنید", "فاکتور", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                wa.Custmoername = (dataGrid_showinvoice.SelectedCells[1].Column.GetCellContent(item) as TextBlock).Text;
                wa.Invoicedate = (dataGrid_showinvoice.SelectedCells[4].Column.GetCellContent(item) as TextBlock).Text;
                wa.Invoiced_foroosh = Convert.ToInt64((dataGrid_showinvoice.SelectedCells[6].Column.GetCellContent(item) as TextBlock).Text);
                wa.Invoice_kharid = Convert.ToInt64((dataGrid_showinvoice.SelectedCells[7].Column.GetCellContent(item) as TextBlock).Text);
                wa.Invoiceid = Convert.ToInt64((dataGrid_showinvoice.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
                wa.ShowDialog();
                showinvoiceinfo(searchstatement);
            }

        }

        private void Btn_invioce_return_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("ایا از برگشت شدن فاکتور مطمئن هستید", "برگشت فاکتور ", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    object item = dataGrid_showinvoice.SelectedItem;
                    int customerid;
                    customerid = Convert.ToInt32((dataGrid_showinvoice.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);

                    var query = (from i in database.invoices where i.invoiceid == customerid select i).SingleOrDefault();
                    query.invoicetype = 2;
                    database.SaveChanges();
                    MessageBox.Show("فاکتور با موفقیت مرجو ع شد", "فاکتور", MessageBoxButton.OK, MessageBoxImage.Information);
                    showinvoiceinfo(searchstatement);

                }
                catch
                {
                    MessageBox.Show("در ثبت اطلاعات مشکلی به وجود امد", "فاکتور", MessageBoxButton.OK, MessageBoxImage.Information);

                }
            }
        }

        private void Btn_invioce_print_Click(object sender, RoutedEventArgs e)
        {
            try
            {



                object item = dataGrid_showinvoice.SelectedItem;
                if (item != null)
                {
                    win_showReport w_sn = new win_showReport();
                    int getinvoiceid = Convert.ToInt32((dataGrid_showinvoice.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
                    ////////////////////////////ارسال پارامتر به فرم گزارش
                    //////////////////شمار فاکتور
                    w_sn.param[0] = Convert.ToString((dataGrid_showinvoice.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
                    ///////////////////نام مشتری
                    w_sn.param[1] = Convert.ToString((dataGrid_showinvoice.SelectedCells[1].Column.GetCellContent(item) as TextBlock).Text);
                    //////////////////////تلفن
                    w_sn.param[2] = Convert.ToString((dataGrid_showinvoice.SelectedCells[2].Column.GetCellContent(item) as TextBlock).Text);
                    ////////////////////ادرس
                    w_sn.param[3] = Convert.ToString((dataGrid_showinvoice.SelectedCells[3].Column.GetCellContent(item) as TextBlock).Text);
                    /////////////////////تاریخ
                    w_sn.param[4] = Convert.ToString((dataGrid_showinvoice.SelectedCells[4].Column.GetCellContent(item) as TextBlock).Text);
                    ////////////////////نوع فاکتور
                    w_sn.param[5] = Convert.ToString((dataGrid_showinvoice.SelectedCells[5].Column.GetCellContent(item) as TextBlock).Text);
                    /////////////////////////////////مبلغ فروش
                    w_sn.param[6] = Convert.ToString((dataGrid_showinvoice.SelectedCells[6].Column.GetCellContent(item) as TextBlock).Text);
                    w_sn.getformula = "{vw_invoice.invoiceid} =" + getinvoiceid;
                    w_sn.Reportname = "invoice_report.rpt";
                    CrystalReportsViewer reportsViewer = new CrystalReportsViewer();
                    reportsViewer.Owner = Window.GetWindow(this);
                    w_sn.ShowDialog();
                    Window.GetWindow(this);
                }
            }
            catch
            {

                MessageBox.Show("در پرینت گزارش مشکلی به وجود امد");
            }
    }

        private void Btn_sendsms_Click(object sender, RoutedEventArgs e)
        {
            ////////////////تعیین سطح دسترسی
            var queey = from i in database.user_access where i.userid == publicvariable.guserid where i.systempartid == 40 select i;
            var result = queey.ToList();
            if (result.Count>0)
            {
                win_sendsms ws = new win_sendsms();
                ws.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما اجازه ورود به این قسمت را ندارید", "اجازه", MessageBoxButton.OK, MessageBoxImage.Information);
            }
         
        }
    }
}