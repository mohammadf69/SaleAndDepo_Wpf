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
    /// Interaction logic for Win_ShowUserLog.xaml
    /// </summary>
    public partial class Win_ShowUserLog : Window
    {
        public Win_ShowUserLog()
        {
            InitializeComponent();
        }
        anbarzamzamEntities db = new anbarzamzamEntities();
        private void Image_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        private void Btn_exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            combobaind();
            showuserloginfo(createsearch);
        }
        public void combobaind()
        {
            //var query = from i in db.vw_users select i;
            //var uquery = query.ToList();
            //for (int i = 0; i < uquery.Count; i++)
            //{
            //    cmb_UserLog.Items.Add(uquery[i].fullname);
            //}
            cmb_UserLog.ItemsSource = db.vw_users.ToList();
            cmb_UserLog.DisplayMemberPath = "fullname";
            cmb_UserLog.SelectedValuePath = "userid";

        }
        public void showuserloginfo(Func<string>searchstringparameter)
        {
            var query = db.Database.SqlQuery<vw_UserLog>("select * from vw_UserLog where" +searchstringparameter());
            var uquery = query.ToList();
            dataGrid_userlog.ItemsSource = uquery;
            
        }
        private string createsearch()
        {
            string time_az = txt_hour_az.Text.Trim() + ":" + txt_min_az.Text.Trim() + ":" + txt_se_az.Text.Trim();
            string time_ta = txt_hour_ta.Text.Trim() + ":" + txt_min_ta.Text.Trim() + ":" + txt_se_ta.Text.Trim();

            string search= " InterDateTime between'" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender_az.Text))+"-"+ time_az.Trim()+"' and '"+ string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender_ta.Text))+"-"+time_ta.Trim()+"'";
            if (cmb_UserLog.Text!="")
            {
                search += " and UserID  =" + cmb_UserLog.SelectedValue;
            }
            if (txt_IP.Text!="")
            {
                search += " and IPAddress LIKE '%" + txt_IP.Text.Trim() + "%'";
            }
            if (txt_computername.Text!="")
            {
                search += " and ComputerName like '%" + txt_computername.Text.Trim() + "%'";
            }
            return search;
        }

        private void Image_search_MouseDown(object sender, MouseButtonEventArgs e)
        {
            showuserloginfo(createsearch);
        }
    }
}
