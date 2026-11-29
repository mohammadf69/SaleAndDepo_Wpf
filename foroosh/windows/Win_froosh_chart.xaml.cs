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
    /// Interaction logic for Win_froosh_chart.xaml
    /// </summary>
    public partial class Win_froosh_chart : Window
    {
        public Win_froosh_chart()
        {
            InitializeComponent();
        }
        anbarzamzamEntities db = new anbarzamzamEntities();
        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        private void Btn_exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Btn_show_chart_Click(object sender, RoutedEventArgs e)
        {
            List<KeyValuePair<string, long>> chartvalue = new List<KeyValuePair<string, long>>();
            /////////////////////////////////////////برای نمایش چارت فروش 
            if (rdb_froosh_day.IsChecked == true)
            {
                var query = db.sp_foroosh_chart();
                //////////////////////////////////////////
                var result = query.ToList();
                for (int i = 0; i < result.Count; i++)
                {
                    chartvalue.Add(new KeyValuePair<string, long>(result[i].invoicedate, Convert.ToInt64(result[i].total_price)));

                }
            }
            else if(rdb_frooosh_customer.IsChecked==true)
            {
                var query = db.sp_customername_foroosh();
                var result = query.ToList();
                for (int i = 0; i < result.Count; i++)
                {
                    chartvalue.Add(new KeyValuePair<string, long>(result[i].customername, Convert.ToInt64(result[i].total_price)));
                }

            }
            else if (rdb_frooosh_product_name.IsChecked==true)
            {
                var query = db.sp_producename_chart();
                var result = query.ToList();
                for (int i = 0; i < result.Count; i++)
                {
                    chartvalue.Add(new KeyValuePair<string, long>(result[i].ProductName, Convert.ToInt64(result[i].total_price)));
                }
            }
            chart_foroosh.DataContext = chartvalue;
        }
    }
}
