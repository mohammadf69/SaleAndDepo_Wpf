using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Text;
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
namespace foroosh
{
    /// <summary>
    /// Interaction logic for win_users.xaml
    /// </summary>
    public partial class win_customer : Window
    {
        public win_customer()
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
            showcustomerinfo();
        }

        private void Image_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }
      
        ///////////////تابع ساخت شرط برای نمایش در دیتا گرید 
        private void showcustomerinfo()
        {
            var sql = new StringBuilder(
                "SELECT * FROM vw_customers WHERE startdate BETWEEN @startDate AND @endDate");
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@startDate", Convert.ToDateTime(c_az.Text)),
                new SqlParameter("@endDate", Convert.ToDateTime(c_ta.Text))
            };

            if (!string.IsNullOrWhiteSpace(txt_name.Text))
            {
                sql.Append(" AND customername LIKE @customerName");
                parameters.Add(new SqlParameter("@customerName", "%" + txt_name.Text.Trim() + "%"));
            }

            if (!string.IsNullOrWhiteSpace(txt_address.Text))
            {
                sql.Append(" AND customeraddress LIKE @customerAddress");
                parameters.Add(new SqlParameter("@customerAddress", "%" + txt_address.Text.Trim() + "%"));
            }

            if (!string.IsNullOrWhiteSpace(txt_tell.Text))
            {
                sql.Append(" AND customertel LIKE @customerTel");
                parameters.Add(new SqlParameter("@customerTel", "%" + txt_tell.Text.Trim() + "%"));
            }

            if (rdb_active.IsChecked == true)
            {
                sql.Append(" AND customeractive = @customerActive");
                parameters.Add(new SqlParameter("@customerActive", 1));
            }
            else if (rdb_deactive.IsChecked == true)
            {
                sql.Append(" AND customeractive = @customerActive");
                parameters.Add(new SqlParameter("@customerActive", 2));
            }

            var rows = database.Database.SqlQuery<vw_customers>(sql.ToString(), parameters.ToArray()).ToList();
            dataGrid_customer.ItemsSource = rows;
        }
    

        private void Image_search_MouseDown(object sender, MouseButtonEventArgs e)
        {

            showcustomerinfo(search);

        }

        private void Btn_newcustomer_Click(object sender, RoutedEventArgs e)
        {
            /////تعییین سطح دسترسی ثبت مشتری جدید
            var query = from i in database.user_access where i.userid == publicvariable.guserid where i.systempartid == 30 select i;
            var result = query.ToList();
            if (result.Count>0)
            {
                win_add_Edite_customer win_a_c = new win_add_Edite_customer();
                win_a_c.win_type = 1;///باری ثبت مشتری جدید
                win_a_c.ShowDialog();
                showcustomerinfo(search);
            }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
            }


        }

        private void Btn_editcustomer_Click(object sender, RoutedEventArgs e)
        {
            /////تعیین سطح ویرایش مشتری
            var query = from i in database.user_access where i.userid == publicvariable.guserid where i.systempartid == 31 select i;
            var result = query.ToList();
            if (result.Count > 0)
            { 

                object item = dataGrid_customer.SelectedItem;
            win_add_Edite_customer win_a_c = new win_add_Edite_customer();
            win_a_c.win_type = 2;///باری ویرایش مشتری جدید
           
            win_a_c.Cid = Convert.ToInt32((dataGrid_customer.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
            win_a_c.cname = (dataGrid_customer.SelectedCells[1].Column.GetCellContent(item) as TextBlock).Text;
            win_a_c.ctel = (dataGrid_customer.SelectedCells[2].Column.GetCellContent(item) as TextBlock).Text;
            win_a_c.cAddress= (dataGrid_customer.SelectedCells[3].Column.GetCellContent(item) as TextBlock).Text;
             win_a_c.ShowDialog();
            showcustomerinfo(search);
            }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Btn_delluser_Click(object sender, RoutedEventArgs e)
        {
            /////تعیین سطح حذف مشتری
            var query = from i in database.user_access where i.userid == publicvariable.guserid where i.systempartid == 32 select i;
            var result = query.ToList();
            if (result.Count > 0)
            {

                
                    if (MessageBox.Show("ایا از غیرفعال کردن محصول اطمینان دارید؟", "غیرفعال کردن کاربر", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        object item = dataGrid_customer.SelectedItem;
                        int customerid;
                        customerid = Convert.ToInt32((dataGrid_customer.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);

                        customer c = (from i in database.customers where i.customerid == customerid select i).SingleOrDefault();
                        c.customeractive = 2;
                        database.SaveChanges();
                        MessageBox.Show("محصول با موفقیت غیرفعال شد", "ویرایش", MessageBoxButton.OK, MessageBoxImage.Information);
                        showcustomerinfo(search);
                    }
              
                }
            else
            {
                MessageBox.Show("شما به این بخش دسترسی ندارید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void btn_active_click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("ایا از فعال کردن مشتری اطمینان دارید؟", "غیرفعال کردن کاربر", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                object item = dataGrid_customer.SelectedItem;
                int customerid;
                customerid = Convert.ToInt32((dataGrid_customer.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);

                customer c = (from i in database.customers where i.customerid == customerid select i).SingleOrDefault();
                c.customeractive =1;
                database.SaveChanges();
                MessageBox.Show("مشتری با موفقیت فعال شد", "ویرایش", MessageBoxButton.OK, MessageBoxImage.Information);
                showcustomerinfo(search);
            }
        }

        private void btn_deactive_click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("ایا از غیرفعال کردن مشتری اطمینان دارید؟", "غیرفعال کردن کاربر", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                object item = dataGrid_customer.SelectedItem;
                int customerid;
                customerid = Convert.ToInt32((dataGrid_customer.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);

                customer c = (from i in database.customers where i.customerid == customerid select i).SingleOrDefault();
                c.customeractive = 2;
                database.SaveChanges();
                MessageBox.Show("مشتری با موفقیت غیرفعال شد", "ویرایش", MessageBoxButton.OK, MessageBoxImage.Information);
                showcustomerinfo(search);
            }
        }
    }
}
