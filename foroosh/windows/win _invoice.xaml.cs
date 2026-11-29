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
using System.Transactions;
using System.Text.RegularExpressions;

namespace foroosh
{
    /// <summary>
    /// Interaction logic for win__invoice.xaml
    /// </summary>
    public partial class win__invoice : Window
    {
        public win__invoice()
        {
            InitializeComponent();
        }
        anbarzamzamEntities db = new anbarzamzamEntities();
        private void Img_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }
        public long Invoiceid { get; set; }

        public string Custmoername { get; set; }
        public string Invoicedate { get; set; }
        public long Invoiced_foroosh { get; set; }
        public long Invoice_kharid { get; set; }
        public byte Invoicetype { get; set; }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            if (Invoicetype == 1)
            {

                ///////////نمایش اطلاعات مشتری
                showinviceinformatiion();
                ////////////نمایش اطلاعات فاکتور
                showcustomer(searchstring_customer);
                ////////////////نمایش  کالا
                showproduct(search_product);
                ///////////////////////غیر فعال کردن دکمه ها
                btn_sabt_product_.IsEnabled = false;
                btn_select_product.IsEnabled = false;
                btn_close_invoice.IsEnabled = false;
            }
            else if (Invoicetype==2)
            {
                //////////////////////نمایش جدول مشتریان بدون اینکه بتوان انها را تغییر داد
                showcustomer(searchstring_customer);
                dataGrid_customer.IsEnabled = false;

                ////////////////////مخفی کردن دکمه ایجاد فاکتور
                button.Visibility = Visibility.Hidden;
                ////////////////نمایش اطلاعات فاکتور
                lbl_invoiceid.Content = this.Invoiceid;
                lbl_invoice_date.Content = Invoicedate;
                lbl_customername.Content = Custmoername;
                lbl_invoiceprice.Content = Invoiced_foroosh;
                lbl_invoiceprice_purch.Content = Invoice_kharid;
                lbl_username.Content = publicvariable.gusername + " " + publicvariable.guserfamily;
                win_showinvoice wn = new win_showinvoice();
                btn_close_invoice.Content = "به روز رسانی فاکتور";
                ////////////////////////////////////////////////////////////////////////////////////////
                ////////////////////////////////////////نمایش کالاها
                showproduct(search_product);
                showproductorederd();
            }
        }

        private void showproduct(Func<string> search_product)
        {
            var query = db.Database.SqlQuery<vw_procuct>("select * from vw_procuct where 1=1 and  productactive = 1" + search_product());
            var p = query.ToList();
            dataGrid_product.ItemsSource = p;
        }
        private string search_product()
        {
            string serarchstring = "";

            if (txt_productname.Text != "")
            {
                serarchstring += " and ProductName like '%" + txt_productname.Text.Trim() + "%'";
            }


            return serarchstring;
        }

        private void showinviceinformatiion()
        {
            lbl_username.Content = publicvariable.gusername + " " + publicvariable.guserfamily;
            lbl_invoice_date.Content = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text));
        }

        private void showcustomer(Func<string> searchin_customer)
        {
            var query = db.Database.SqlQuery<vw_customers>(" select * from vw_customers where 1=1 and customeractive=1 " + searchin_customer());

            var u = query.ToList();
            dataGrid_customer.ItemsSource = u;


        }
        private string searchstring_customer()
        {
            string searchstring = "";
            if (txt_customername.Text != "")
            {
                searchstring += " and customername like '%" + txt_customername.Text.Trim() + "%'";
            }
            if (txt_customertell.Text != "")
            {
                searchstring += " and customertel like '%" + txt_customertell.Text.Trim() + "%'";
            }


            return searchstring;
        }

        private void Image5_MouseDown(object sender, MouseButtonEventArgs e)
        {
            showcustomer(searchstring_customer);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            object item = dataGrid_customer.SelectedItem;
            if (item == null)
            {
                MessageBox.Show("لطفا ابتدا مشتری را انتخاب کنید", "توجه", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
            using (TransactionScope td = new TransactionScope())
            {


                try
                {
                    ////////////////////////////////////////////////////////////////////ایجاد فکتور جدید

                    invoice i = new invoice();
                    i.customerid = Convert.ToInt32((dataGrid_customer.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
                    i.invoiceprice_purch = 0;
                    i.invoiceprice = 0;
                    i.userid = publicvariable.guserid;
                    i.invoicedate = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text));
                    db.invoices.Add(i); db.SaveChanges();
                    ///////////////////////////////////////////////////////
                    ////////////////////////////////////////////////////نمایش اطلاعات کاربر در قسمت هی مربوطه
                    lbl_customername.Content = (dataGrid_customer.SelectedCells[1].Column.GetCellContent(item) as TextBlock).Text;
                    var query = db.Database.SqlQuery<invoice>("select top 1 *  from invoice order by invoiceid desc ");
                    var result = query.ToList();
                    this.Invoiceid = result[0].invoiceid;
                    lbl_invoiceid.Content = this.Invoiceid;
                    ////////////////////////دستور فعال کردن دکمه ها
                    btn_select_product.IsEnabled = true;

                    ///////////////////////////////////////
                    btn_close_invoice.IsEnabled = true;
                    td.Complete();
                }
                catch
                {

                    MessageBox.Show("در ایجادفا کتور جدید خطای رخ داده است ", "هشدار", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
                finally
                {

                    button.IsEnabled = false;
                }



            }
        }

        private void imgs_product_MouseDown(object sender, MouseButtonEventArgs e)
        {
            showproduct(search_product);
        }

        private void Txt_customertell_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            ////////////////خاصیت شماره گذاشتن
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void Txt_producctcount_order_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            //////////////خاصیت شماره گذاشتن
            Regex regex1 = new Regex("[^0-9]+");
            e.Handled = regex1.IsMatch(e.Text);
        }

        private void Btn_select_product_Click(object sender, RoutedEventArgs e)
        {
            object item = dataGrid_product.SelectedItem;
            if (item == null)
            {
                MessageBox.Show("لطفا یک کالا را انتخاب کنید", "توجه", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
            else
            {
                lbl_productname.Content = (dataGrid_product.SelectedCells[1].Column.GetCellContent(item));
                lbl_supluy.Content = Convert.ToInt64((dataGrid_product.SelectedCells[4].Column.GetCellContent(item) as TextBlock).Text);
                lbl_productfee.Content = Convert.ToInt64((dataGrid_product.SelectedCells[2].Column.GetCellContent(item) as TextBlock).Text);
                lbl_productprice_purch.Content = Convert.ToInt64((dataGrid_product.SelectedCells[3].Column.GetCellContent(item) as TextBlock).Text);

                btn_sabt_product_.IsEnabled = true;
                lbl_productid.Content = ((dataGrid_product.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
            }
        }

        private void Btn_sabt_product__Click(object sender, RoutedEventArgs e)
        {
            if (txt_producctcount_order.Text == "")
            {
                MessageBox.Show("لطفا  تعداد محصول را وارد کنید", "توجه", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
            //////////////////////////////////////مقایسه  تعداد کالای سفارش شده با موجودی
            object item = dataGrid_product.SelectedItem;
            long productcountorder = Convert.ToInt64(txt_producctcount_order.Text.Trim());
            long productstock = Convert.ToInt64((dataGrid_product.SelectedCells[4].Column.GetCellContent(item) as TextBlock).Text);

            if (productcountorder > productstock)
            {
                MessageBox.Show("تعداد سفارش از موجودی بیشتراست", "توجه", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }
            

            using (TransactionScope ts = new TransactionScope())
            {
                
                try
                {

                    /////////////////////////////////////////////////بررسی موجود  بودن کالا ذر فاکتور

                    var query = (from i_s in db.invoiceitems
                                 where i_s.invoiceid == this.Invoiceid
                                 select i_s);
                    var result = query.ToList();
                    for (int i = 0; i < result.Count; i++)
                    {
                        if (result[i].productid == Convert.ToInt32(lbl_productid.Content))
                        {
                            MessageBox.Show("این کالا از قبل در این فاکتور موجود می باشد,برای ویرایش مقادیر این محصول ابتدا ان را حذف کنید", "هشدار", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }



                    ////////////////////////////////////////////////ثبت محصول

                    Object Item = dataGrid_product.SelectedItem;
                    invoiceitem ii = new invoiceitem();
                    Byte unit = 0;
                    ii.invoiceitemcount = Convert.ToInt64(txt_producctcount_order.Text.Trim());
                    ii.productid = Convert.ToInt32((dataGrid_product.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text);
                    ii.invoiceitemfeecell = Convert.ToInt64((dataGrid_product.SelectedCells[2].Column.GetCellContent(Item) as TextBlock).Text);
                    ii.invoiceitempurchfee = Convert.ToInt64((dataGrid_product.SelectedCells[3].Column.GetCellContent(Item) as TextBlock).Text);
                    ii.invoiceid = this.Invoiceid;
                   
                    if (rdb_num.IsChecked == true)
                    {
                        unit = 1;
                    }
                    else if (rdb_meter.IsChecked == true)
                    {
                        unit = 2;
                    }
                    else if (rdb_num_box.IsChecked == true)
                    {
                        unit = 3;
                    }
                    else if (rdb_num_device.IsChecked == true)
                    {
                        unit = 4;
                    }
                    ii.unit = unit;
                    db.invoiceitems.Add(ii);
                    db.SaveChanges();
                    ////////////////////////////////////////////////
                    /////////////////////////بروزرسانی موجودی کالا
                    db.sp_update_product_laststock(-Convert.ToInt64(txt_producctcount_order.Text.Trim()), ii.productid);
                    ///////////////نمایش  کالاهای سفرش شده

                    lbl_invoiceprice.Content = Convert.ToInt64(lbl_invoiceprice.Content) + Convert.ToInt64(txt_producctcount_order.Text.Trim()) * Convert.ToInt64(lbl_productfee.Content);
                    lbl_invoiceprice_purch.Content = Convert.ToInt64(lbl_invoiceprice_purch.Content) + Convert.ToInt64(txt_producctcount_order.Text.Trim()) * Convert.ToInt64(lbl_productprice_purch.Content);  
                    showproductorederd();
                    showproduct(search_product);
                    ts.Complete();
                }


                catch
                {
                    MessageBox.Show("در ثبت اطلاعات مشکلی به وجود امده است", "توجه", MessageBoxButton.OK, MessageBoxImage.Question);

                }
                finally
                {

  
                    lbl_productname.Content = "...";
                    lbl_productfee.Content = "...";
                    lbl_supluy.Content = "...";
                    txt_producctcount_order.Text = "";
                    btn_sabt_product_.IsEnabled = false;
                    lbl_productid.Content = "....";
              


                }
            }
        }
        private void showproductorederd()
        {
            var query = db.Database.SqlQuery<vw_invoiceitem>("select * from  vw_invoiceitem where invoiceid =" + this.Invoiceid);
            var i = query.ToList();
            dataGrid_product_order.ItemsSource = i;

        }

        private void Btn_dell_Click(object sender, RoutedEventArgs e)
        {
            object item = dataGrid_product_order.SelectedItem;
            if (item == null)
            {
                MessageBox.Show("لطفا یک  کالا ابتدا انتخاب کنید", "حذف", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
           
            int getproductid = Convert.ToInt32((dataGrid_product_order.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
            int getproductcount = Convert.ToInt32((dataGrid_product_order.SelectedCells[4].Column.GetCellContent(item) as TextBlock).Text);
            long getproductprice = Convert.ToInt32((dataGrid_product_order.SelectedCells[2].Column.GetCellContent(item) as TextBlock).Text);
            long getproductpricepurch= Convert.ToInt32((dataGrid_product_order.SelectedCells[3].Column.GetCellContent(item) as TextBlock).Text);
            using (TransactionScope ts = new TransactionScope())
               
            {
                try
                {
                    //////حذف کالا با استفاده از  linq
                    if (MessageBox.Show("ایا میخواهید این محصول از فاکتور حذف شود", "توجه", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {

                        var dellquery = (from i in db.invoiceitems
                                         where i.productid == getproductid
                                         where i.invoiceid == this.Invoiceid
                                         select i).SingleOrDefault();
                        db.invoiceitems.Remove(dellquery);
                        db.SaveChanges();
                        showproductorederd();
                        ////////////////بروزرسانی موجودی
                        db.sp_update_product_laststock(getproductcount, getproductid);
                        /////////////////////بروزرسانی جدول کالا
                        showproduct(search_product);
                        //////////////////////بروز رسانی مبلغ فاکتور
                        lbl_invoiceprice.Content = Convert.ToInt64(lbl_invoiceprice.Content) - (getproductprice * getproductcount);
                        lbl_invoiceprice_purch.Content = Convert.ToInt64(lbl_invoiceprice_purch.Content) - (getproductpricepurch * getproductcount);
                        ts.Complete();
                    }
                }
                catch
                {
                    MessageBox.Show("در ثبت اطلاعات مشکلی به وجود امده است", "توجه", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;
                }
            }
        }

        private void Btn_close_invoice_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("ایا از بستن فاکتور اطمینان دارید","بستن فاکتور",MessageBoxButton.YesNo)==MessageBoxResult.Yes)
            {
                try
                {
                    invoice invoice = (from i in db.invoices where i.invoiceid == this.Invoiceid select i).SingleOrDefault();
                    invoice.invoiceprice = Convert.ToInt64(lbl_invoiceprice.Content);
                    invoice.invoiceprice_purch = Convert.ToInt64(lbl_invoiceprice_purch.Content);
                    invoice.invoicetype = 1;

                    db.SaveChanges();
                    MessageBox.Show("فاکتور با موفقیت بسته شد", "بستن فاکتور", MessageBoxButton.OK, MessageBoxImage.Information);



                }
                catch 
                {
                    MessageBox.Show("در ثبت اطلاعات مشکلی به وجود امده است", "توجه", MessageBoxButton.OK, MessageBoxImage.Question);
                    return;

                }
                finally
                {
                    clearform();
                }
            }
        }

        private void clearform()
        {
          
            txt_customername.Text = "";
            txt_customertell.Text="";
            button.IsEnabled = true;
            lbl_customername.Content = "....";
            lbl_invoiceid.Content = "....";
            lbl_invoiceprice.Content = "0";
            lbl_invoiceprice_purch.Content = "0";
            
            txt_productname.Text = "";
            btn_select_product.IsEnabled = false;
            btn_sabt_product_.IsEnabled = false;
            lbl_productname.Content = "...";
            lbl_supluy.Content = "....";
            lbl_productfee.Content = "...";
            txt_producctcount_order.Text = "";
            lbl_productprice_purch.Content = "0";
            lbl_productid.Content = "0";
            this.Invoiceid = 0;
            dataGrid_product_order.ItemsSource = null;
            dataGrid_product_order.Items.Clear();
            showcustomer(searchstring_customer);
            showproduct(search_product);
        }
    }
}


 