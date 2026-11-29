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
    /// Interaction logic for win_add_systempart.xaml
    /// </summary>
    public partial class win_add_systempart : Window
    {
        anbarzamzamEntities db = new anbarzamzamEntities();
        public int getsystempart { get; set; }
        public win_add_systempart()
        {
            InitializeComponent();
        }

        private void Image_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txt_name.Text==null)
                {
                    MessageBox.Show("نام وارد نمایید");
                    return;
                }

                system_part sp = new system_part();
                sp.systempart_name = txt_name.Text.Trim();
                sp.systempart_detail = txt_desc.Text.Trim();
                sp.systempart_level = getsystempart;
                db.system_part.Add(sp); 
                db.SaveChanges();
                MessageBox.Show("بخش جدید با موفقیت انجام شد");
            }
            catch 
            {

                MessageBox.Show("در ثبت اطلاعات مشکلی به وجود امده است");
            }
            finally
            {
                Close();
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txt_name.Focus();
        }
    }
}
