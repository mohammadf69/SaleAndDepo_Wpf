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
    public partial class win_product : Window
    {
        public win_product()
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
            
            cmb_status.Items.Add("همه");
            cmb_status.Items.Add("موجود");
            cmb_status.Items.Add("ناموجود");
            cmb_status.SelectedIndex = 0;

            showcustomerinfo(search1);
           
        

        }

        private void Image_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }
      
        ///////////////تابع ساخت شرط برای نمایش در دیتا گرید 
        private void showcustomerinfo(Func<string>searchstringforcustomer)
        {

            var query = database.Database.SqlQuery<vw_procuct>("select *from vw_procuct where 1=1 " + searchstringforcustomer());
            var i = query.ToList();
            dataGrid_product.ItemsSource = i;
           
           
        }
        public string search1()
        {
            string searchstring = " and ProductStartDate between ' " + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calendar_az.Text)) + "' and '" + String.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calendar_ta.Text)) + "'";
            if (txt_name.Text != " ")
            {
                searchstring += " and  ProductName like '%" + txt_name.Text.Trim() + "%'";
            }
            if (cmb_status.SelectedIndex==1)
            {
                searchstring += " and ProductLastSuply >0";
            }
            else if (cmb_status.SelectedIndex==2)
            {
                searchstring += " and ProductLastSuply <=0";
            }
            if (rdb_active.IsChecked==true)
            {
                searchstring += " and productactive=1 ";
            }
            else if (rdb_deactive.IsChecked == true)
            {

                searchstring += " and productactive=2";
            }

            return searchstring;

        }
    

        private void Image_search_MouseDown(object sender, MouseButtonEventArgs e)
        {

            showcustomerinfo(search1);

        }

        private void btn_showprice_click(object sender, RoutedEventArgs e)
        {
            object item = dataGrid_product.SelectedItem;
            win_productprice w_pp = new win_productprice();
            w_pp.productname= (dataGrid_product.SelectedCells[1].Column.GetCellContent(item) as TextBlock).Text;
            w_pp.ProductID= Convert.ToInt32((dataGrid_product.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
            
            w_pp.ShowDialog();
            showcustomerinfo(search1);

        }
        private void btn_Inventory_click(object sender, RoutedEventArgs e)
        {
            object item = dataGrid_product.SelectedItem;
            win_inventory w_pp = new win_inventory();
            w_pp.productname = (dataGrid_product.SelectedCells[1].Column.GetCellContent(item) as TextBlock).Text;
            w_pp.ProductID = Convert.ToInt32((dataGrid_product.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);

            w_pp.ShowDialog();
            showcustomerinfo(search1);

        }

        private void Btn_newproduct_Click(object sender, RoutedEventArgs e)
        {
            Win_Add_Edit_Product w_a_e_p = new Win_Add_Edit_Product();
            w_a_e_p.win_type = 1;
            w_a_e_p.ShowDialog();
            showcustomerinfo(search1);
        }

        private void Btn_editproduct_Click(object sender, RoutedEventArgs e)
        {
            object item = dataGrid_product.SelectedItem;
            Win_Add_Edit_Product w_a_e_p = new Win_Add_Edit_Product();
            if (item == null)
            {
                MessageBox.Show("لطفا ابتدا یک ردیف را انتخاب نمایید", "هشدار", MessageBoxButton.OK, MessageBoxImage.Question);
                return;
            }

            w_a_e_p.win_type = 2;
            w_a_e_p.productid = Convert.ToInt32((dataGrid_product.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
            w_a_e_p.Productname = (dataGrid_product.SelectedCells[1].Column.GetCellContent(item) as TextBlock).Text;
            w_a_e_p.productdesc = (dataGrid_product.SelectedCells[2].Column.GetCellContent(item) as TextBlock).Text;
            
            w_a_e_p.ShowDialog();
            showcustomerinfo(search1);
                
            
        }

        private void Btn_delproduct_Click(object sender, RoutedEventArgs e)
        {
            object item1 = dataGrid_product.SelectedItem;
            if (item1 == null)
            {
                MessageBox.Show("لطفا یک ردیف را انتخاب کنید");
                return;
            }
            int productcount;
            productcount = Convert.ToInt32((dataGrid_product.SelectedCells[5].Column.GetCellContent(item1) as TextBlock).Text);
            if (productcount>0)
            {
                MessageBox.Show("به دلیل اینکه این محصول موجودی ان بیشتر  از  صفر دارد عملیات غیر قابل انجام است", "هشدار", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
           
            try
            {
                if (MessageBox.Show("ایا از غیرفعال کردن محصول اطمینان دارید؟", "غیرفعال کردن محصول", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    object item = dataGrid_product.SelectedItem;
                    int productid;
                    productid = Convert.ToInt32((dataGrid_product.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
                    product p = (from i in database.products where i.ProductID == productid select i).SingleOrDefault();
                    p.productactive = 2;
                    database.SaveChanges();
                    MessageBox.Show("محصول با موفقیت غیرفعال شد", "ویرایش", MessageBoxButton.OK, MessageBoxImage.Information);
                    showcustomerinfo(search1);
                }
            }
            catch
            {
                MessageBox.Show("در ثبت اطلاعات مشکلی به وجود امد", "هشدار", MessageBoxButton.OK, MessageBoxImage.Information);
                return;

            }
        }

        private void btn_active_click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MessageBox.Show("ایا از فعال کردن محصول اطمینان دارید؟", "فعال کردن محصول", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    object item = dataGrid_product.SelectedItem;
                    int productid;
                    productid = Convert.ToInt32((dataGrid_product.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
                    product p = (from i in database.products where i.ProductID == productid select i).SingleOrDefault();
                    p.productactive = 1;
                    database.SaveChanges();
                    MessageBox.Show("محصول با موفقیت فعال شد", "ویرایش", MessageBoxButton.OK, MessageBoxImage.Information);
                    showcustomerinfo(search1);
                }
            }
            catch
            {
                MessageBox.Show("در ثبت اطلاعات مشکلی به وجود امد", "هشدار", MessageBoxButton.OK, MessageBoxImage.Information);
                return;

            }
        }
    }
    }

