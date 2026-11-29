using DataAccessLayer;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
              namespace foroosh
{
    /// <summary>
    /// Interaction logic for win_users.xaml
    /// </summary>
    public partial class win_users : Window
    {
        public win_users()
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
          
            showuserinfo(searchstatement);
        }

        private void Image_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }
      
        ///////////////تابع ساخت شرط برای نمایش در دیتا گرید 
        
        private void showuserinfo(Func<string>searchstringforusers)
        {

            var query = database.Database.SqlQuery<vw_users>("select * from vw_users where 1=1"+searchstringforusers());
             var u = query.ToList();
            dataGrid_user.ItemsSource = u;
        }
        private string searchstatement()
        {
            string searchstring = " and userstartdate between ' " + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calendar_az.Text)) + "' and '" + String.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calendar_ta.Text)) + "'";

            if (txt_name.Text !="") 
            {
                searchstring += "and username like '%" + txt_name.Text.Trim() + "%'";
            }
            if (txt_family.Text!="")
            {
                searchstring += " and userfamily like '%" + txt_family.Text.Trim() + "%'";
            }
            if (!string.IsNullOrEmpty(txt_tell.Text.Trim()))
            {
                searchstring += "and usertell like '%" + txt_tell.Text.Trim() + "%'";
            }
            if (rdb_deactive.IsChecked==true)
            {
                searchstring += " and  useractive = 2";
            }
            else
            {
                searchstring += "and  useractive = 1";
            }
            return searchstring;
        }

        private void Image_search_MouseDown(object sender, MouseButtonEventArgs e)
        {
            
            
            showuserinfo(searchstatement);
        }

        private void Btn_newuser_Click(object sender, RoutedEventArgs e)
        {
            win_add_user win_a_u = new win_add_user();
            win_a_u.win_type = 1;
            win_a_u.ShowDialog();
            showuserinfo(searchstatement);
        }

        private void Btn_edituser_Click(object sender, RoutedEventArgs e)
        { object item = dataGrid_user.SelectedItem;
            win_add_user win_a_u = new win_add_user();
            if (item == null)
            {
                MessageBox.Show("لطفا ابتدا یک ردیف را انتخاب نمایید", "هشدار", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }


            win_a_u.win_type = 2;

                win_a_u.userid = Convert.ToInt32((dataGrid_user.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
                win_a_u.username = (dataGrid_user.SelectedCells[1].Column.GetCellContent(item) as TextBlock).Text;
                win_a_u.userfamily = (dataGrid_user.SelectedCells[2].Column.GetCellContent(item) as TextBlock).Text;
                win_a_u.usertel = (dataGrid_user.SelectedCells[3].Column.GetCellContent(item) as TextBlock).Text;
                win_a_u.age = Convert.ToByte((dataGrid_user.SelectedCells[4].Column.GetCellContent(item) as TextBlock).Text);
                win_a_u.usergender = (dataGrid_user.SelectedCells[6].Column.GetCellContent(item) as TextBlock).Text;
                win_a_u.Uusername = (dataGrid_user.SelectedCells[9].Column.GetCellContent(item) as TextBlock).Text;
                 win_a_u.ShowDialog();
                
           
            showuserinfo(searchstatement);
        }

        private void Btn_delluser_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                if (MessageBox.Show("ایا از غیرفعال کردن کاربر اطمینان دارید؟", "غیرفعال کردن کاربر", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    object item = dataGrid_user.SelectedItem;
                    int Userid;
                    Userid = Convert.ToInt32((dataGrid_user.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);

                    user u = (from i in database.users where i.userid == Userid select i).SingleOrDefault();
                    u.useractive = 2;
                    database.SaveChanges();
                    MessageBox.Show("کاربر با موفقیت غیرفعال شد", "ویرایش", MessageBoxButton.OK, MessageBoxImage.Information);


                    showuserinfo(searchstatement);
                }
            }
            catch
            {
                MessageBox.Show("در ثبت اطلاعات مشکلی به وجود امد", "هشدار", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
        }

        private void btn_deavtive_click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("ایا از غیرفعال کردن کاربر اطمینان دارید؟", "غیرفعال کردن کاربر", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                object item = dataGrid_user.SelectedItem;
                int Userid;
                Userid = Convert.ToInt32((dataGrid_user.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);

                user u = (from i in database.users where i.userid == Userid select i).SingleOrDefault();
                u.useractive = 2;
                database.SaveChanges();
                MessageBox.Show("کاربر با موفقیت غیرفعال شد", "ویرایش", MessageBoxButton.OK, MessageBoxImage.Information);
                showuserinfo(searchstatement);
            }
        }

        private void btn_active_click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("ایا از غیرفعال کردن کاربر اطمینان دارید؟", "غیرفعال کردن کاربر", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                object item = dataGrid_user.SelectedItem;
                int Userid;
                Userid = Convert.ToInt32((dataGrid_user.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);

                user u = (from i in database.users where i.userid == Userid select i).SingleOrDefault();
                u.useractive = 1;
                database.SaveChanges();
                MessageBox.Show("کاربر با موفقیت فعال  شد", "ویرایش", MessageBoxButton.OK, MessageBoxImage.Information);
                showuserinfo(searchstatement);
            }
        }

        private void Btn_user_access_Click(object sender, RoutedEventArgs e)
        {
            object item = dataGrid_user.SelectedItem;
            if (dataGrid_user.SelectedItem==null)
            {
                MessageBox.Show("لطفا یک کاربر را انتخاب نمایید", "توجه", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            win_user_access wa = new win_user_access();
            wa.lbl_username.Text = (dataGrid_user.SelectedCells[1].Column.GetCellContent(item) as TextBlock).Text + " " + (dataGrid_user.SelectedCells[2].Column.GetCellContent(item) as TextBlock).Text;
            wa.getuserid =Convert.ToInt32 ((dataGrid_user.SelectedCells[0].Column.GetCellContent(item) as TextBlock).Text);
            wa.ShowDialog();
        }
    }
    }
    

