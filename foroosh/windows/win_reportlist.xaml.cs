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

namespace foroosh
{
    /// <summary>
    /// Interaction logic for win_reportlist.xaml
    /// </summary>
    public partial class win_reportlist : Window
    {
        public win_reportlist()
        {
            InitializeComponent();
        }
        anbarzamzamEntities db = new anbarzamzamEntities();
        win_showReport wn;
        public string getlistveiwname;
        private void Image_clsoe_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
     

        }

        private void Btn_report_Click(object sender, RoutedEventArgs e)
        {
            wn = new win_showReport();
            wn.Reportname = getlistveiwname;
        
            wn.getformula = report_formulla();
           
            wn.ShowDialog();
        }
        private string report_formulla()
        {

            string formula = "";
            switch(getlistveiwname)
            {
                case "customerlist.rpt":
                    {
                        if (rdb_all.IsChecked==true)
                        {
                            formula += "";
                        }
                        else if (rdb_active.IsChecked==true)
                        {
                            formula += "{ vw_customers.customeractive} = 1";
                        }
                        else
                        {
                            formula += "{vw_customers.customeractive} = 2";
                        }
                        
                        return formula;
                    }
                case "users.rpt":
                    {
                        if (rdb_all_2.IsChecked==true)
                        {
                            formula = "";
                        }
                        else if(rdb_active_2.IsChecked==true)
                        {
                            formula += "{vw_users.useractive} = 1";
                        }
                        else
                        {
                            formula += "{vw_users.useractive} = 2";
                        }
                        break;
                    }
                case "forooah_koli.rpt":
                    {
                        wn.param[0] = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender_az_invoice.Text));
                        wn.param[1] = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender_ta_invioce.Text));


                        formula = "{vw_invoice.invoicedate} in ' " + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender_az_invoice.Text)) + "' to '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender_ta_invioce.Text)) + "'";
                        if (rdbinvoice_all.IsChecked==true)
                        {
                            formula += "";
                        }
                        else if (rdbinvoice_sell.IsChecked==true)
                        {
                            formula += " and {vw_invoice.invoicetype} = 1";
                        }
                        else if(rdbinvoice_return.IsChecked==true)
                        {
                            formula += " and {vw_invoice.invoicetype} = 2";
                        }
                        if (cmb_customer_select_invoice.SelectedValue!=null)
                        {
                            formula += " and {vw_invoice.customerid} =" + cmb_customer_select_invoice.SelectedValue;
                        }
                    
                      
                        break;
                    }
                case "forooah_koli_customer.rpt":
                    {
                        wn.param[0] = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender_az_invoice.Text));
                        wn.param[1] = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender_ta_invioce.Text));


                        formula = "{vw_invoice.invoicedate} in ' " + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender_az_invoice.Text)) + "' to '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender_ta_invioce.Text)) + "'";
                        if (rdbinvoice_all.IsChecked == true)
                        {
                            formula += "";
                        }
                        else if (rdbinvoice_sell.IsChecked == true)
                        {
                            formula += " and {vw_invoice.invoicetype} = 1";
                        }
                        else if (rdbinvoice_return.IsChecked == true)
                        {
                            formula += " and {vw_invoice.invoicetype} = 2";
                        }
                        
                        if (cmb_customer_select_invoice.SelectedValue != null)
                        {
                            formula += " and {vw_invoice.customerid} =" + cmb_customer_select_invoice.SelectedValue;
                        }


                        break;
                    }
                case "product.rpt":
                    {
                        if (rdb_all_product.IsChecked==true)
                        {
                            formula += "";
                        }
                        else if (rdb_active_product.IsChecked==true)
                        {
                            formula += "{vw_procuct.productactive} = 1";
                        }
                        else if (rdb_deactive_product.IsChecked==true)
                        {
                            formula += "{vw_procuct.productactive} = 2";
                        }
                        break;
                    }
            }
            return formula;

        }
    

        private void Btn_exit_Copy_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        

        private void ListView_report_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            /////////////////////////برای گزارش مشتری
            if (listView_report.SelectedIndex == 2)
            {
                groupbox_condition1.Visibility = Visibility.Visible;
                groupbox_condition2.Visibility = Visibility.Hidden;
                groupbox_condition3.Visibility = Visibility.Hidden;
                getlistveiwname = "customerlist.rpt";
            }
          ///////////////////////////////برای گزارش کاربرها
             if (listView_report.SelectedIndex==3)
            {
                groupbox_condition1.Visibility = Visibility.Hidden;
                groupbox_condition2.Visibility = Visibility.Visible;
                groupbox_condition3.Visibility = Visibility.Hidden;
                getlistveiwname = "users.rpt";
            }
         ////////////////////////////////برای گزارش فروش کلی
            if (listView_report.SelectedIndex==9)
            {
               
                groupbox_condition1.Visibility = Visibility.Hidden;
                groupbox_condition2.Visibility = Visibility.Hidden;
                groupBox_foroosh_kolii.Visibility = Visibility.Visible;
                groupbox_condition3.Visibility = Visibility.Hidden;
                cmb_customer_select_invoice.ItemsSource = db.customers.ToList();
                cmb_customer_select_invoice.DisplayMemberPath = "customername";
                cmb_customer_select_invoice.SelectedValuePath = "customerid";
                getlistveiwname = "forooah_koli.rpt";
            }
            else
            {
                groupBox_foroosh_kolii.Visibility = Visibility.Hidden;

            }
            ///////برای گزارش محصوبل
            if (listView_report.SelectedIndex==4)
            {
                getlistveiwname = "product.rpt";
                groupbox_condition3.Visibility = Visibility.Visible;
                groupbox_condition1.Visibility = Visibility.Hidden;
                groupbox_condition2.Visibility = Visibility.Hidden;
                groupBox_foroosh_kolii.Visibility = Visibility.Hidden;
            }
            else
            {
                groupbox_condition3.Visibility = Visibility.Hidden;
            }
            if (listView_report.SelectedIndex==10)
            {
                groupbox_condition1.Visibility = Visibility.Hidden;
                groupbox_condition2.Visibility = Visibility.Hidden;
                groupBox_foroosh_kolii.Visibility = Visibility.Visible;
                groupbox_condition3.Visibility = Visibility.Hidden;
                cmb_customer_select_invoice.ItemsSource = db.customers.ToList();
                cmb_customer_select_invoice.DisplayMemberPath = "customername";
                cmb_customer_select_invoice.SelectedValuePath = "customerid";
                getlistveiwname = "forooah_koli_customer.rpt";
            }
        }

        private void index10(object sender, MouseButtonEventArgs e)
        {
            groupbox_condition1.Visibility = Visibility.Hidden;
            groupbox_condition2.Visibility = Visibility.Hidden;
            groupBox_foroosh_kolii.Visibility = Visibility.Visible;
            groupbox_condition3.Visibility = Visibility.Hidden;
            cmb_customer_select_invoice.ItemsSource = db.customers.ToList();
            cmb_customer_select_invoice.DisplayMemberPath = "customername";
            cmb_customer_select_invoice.SelectedValuePath = "customerid";
            getlistveiwname = "forooah_koli_customer.rpt";
        }

        private void index2(object sender, MouseButtonEventArgs e)
        {
            groupbox_condition1.Visibility = Visibility.Visible;
            groupbox_condition2.Visibility = Visibility.Hidden;
            groupbox_condition3.Visibility = Visibility.Hidden;
            getlistveiwname = "customerlist.rpt";
        }

        private void index3(object sender, MouseButtonEventArgs e)
        {
            groupbox_condition1.Visibility = Visibility.Hidden;
            groupbox_condition2.Visibility = Visibility.Visible;
            groupbox_condition3.Visibility = Visibility.Hidden;
            getlistveiwname = "users.rpt";
        }

        private void index4(object sender, MouseButtonEventArgs e)
        {

            getlistveiwname = "product.rpt";
            groupbox_condition3.Visibility = Visibility.Visible;
            groupbox_condition1.Visibility = Visibility.Hidden;
            groupbox_condition2.Visibility = Visibility.Hidden;
            groupBox_foroosh_kolii.Visibility = Visibility.Hidden;
        }

        private void index9(object sender, MouseButtonEventArgs e)
        {
            groupbox_condition1.Visibility = Visibility.Hidden;
            groupbox_condition2.Visibility = Visibility.Hidden;
            groupBox_foroosh_kolii.Visibility = Visibility.Visible;
            groupbox_condition3.Visibility = Visibility.Hidden;
            cmb_customer_select_invoice.ItemsSource = db.customers.ToList();
            cmb_customer_select_invoice.DisplayMemberPath = "customername";
            cmb_customer_select_invoice.SelectedValuePath = "customerid";
            getlistveiwname = "forooah_koli.rpt";
        }
    }
}
