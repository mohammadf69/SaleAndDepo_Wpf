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
namespace foroosh
{
    /// <summary>
    /// Interaction logic for win_users.xaml
    /// </summary>
    public partial class win_inventory : Window
    {
        public win_inventory()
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

            cmb_type.Items.Add("همه تراکنش ها");
            cmb_type.Items.Add("اضافه به انبار");
            cmb_type.Items.Add("کسر از انبار");
            cmb_type.SelectedIndex = 0;
            lblproductname.Content = productname;
            showpriceinfo();
         
        }

        private void Image_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }
      
        ///////////////تابع ساخت شرط برای نمایش در دیتا گرید 
        private void showpriceinfo()
        {
            var sql = new StringBuilder(
                "SELECT * FROM vw_inventory WHERE productid = @productId " +
                "AND inventorydate BETWEEN @startDate AND @endDate");
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@productId", ProductID),
                new SqlParameter("@startDate", Convert.ToDateTime(calendar_az.Text)),
                new SqlParameter("@endDate", Convert.ToDateTime(calendar_ta.Text))
            };

            if (!string.IsNullOrWhiteSpace(txt_username.Text))
            {
                sql.Append(" AND fullname LIKE @fullName");
                parameters.Add(new SqlParameter("@fullName", "%" + txt_username.Text.Trim() + "%"));
            }

            if (cmb_type.SelectedIndex == 1)
            {
                sql.Append(" AND inventorycount >= 1");
            }
            else if (cmb_type.SelectedIndex == 2)
            {
                sql.Append(" AND inventorycount < 0");
            }

            var rows = database.Database.SqlQuery<vw_inventory>(sql.ToString(), parameters.ToArray()).ToList();
            dataGrid_inventory.ItemsSource = rows;
        }
    

        private void Image_search_MouseDown(object sender, MouseButtonEventArgs e)
        {

            showpriceinfo(search1);

        }
        public string productname;
        public int ProductID;

        private void Btn_exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Btn_newtrans_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Btn_newtrans_Click_1(object sender, RoutedEventArgs e)
        {
            Win_AddNewTranceAction wa = new Win_AddNewTranceAction();
            wa.productid = this.ProductID;
            wa.productname = this.productname;
            wa.ShowDialog();
            showpriceinfo(search1);
        }
    }
}
