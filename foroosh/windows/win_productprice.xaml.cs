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
    /// Interaction logic for win_users.xaml
    /// </summary>
    public partial class win_productprice : Window
    {
        public win_productprice()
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
            lblproductname.Content = productname;
           
            showpriceinfo(search1);
         
        }

        private void Image_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }
      
        ///////////////تابع ساخت شرط برا  ی نمایش در دیتا گرید 
        private void showpriceinfo(Func<string>searchstringforprice)
        {

            var query = database.Database.SqlQuery<vw_productprice>("select *from vw_productprice where 1=1  and productid = "+ProductID+" "+ searchstringforprice());
            var i = query.ToList();
            dataGrid_productprice.ItemsSource = i;
            //MessageBox.Show(query.ToString() + "");
        }
        private string search1()
        {
            string searchstring = " and productpricedate between ' " + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calendar_az.Text)) + "' and '" + String.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calendar_ta.Text)) + "'";
            if (txt_username.Text != "")
            {
                searchstring += " and fullname like '%" + txt_username.Text.Trim() + "%'";
            }
            

            return searchstring;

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

        private void Btn_newproduct_Click(object sender, RoutedEventArgs e)
        {
            Win_AddNewPrice wnp = new Win_AddNewPrice();
            wnp.productid = this.ProductID;
            wnp.productname = this.productname;
            
            wnp.ShowDialog();
            showpriceinfo(search1);
        }
    }
}
