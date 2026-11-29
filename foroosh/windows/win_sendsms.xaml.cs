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
namespace foroosh
{
    /// <summary>
    /// Interaction logic for win_users.xaml
    /// </summary>
    public partial class win_sendsms : Window
    {
        public win_sendsms()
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
            Showinvoiceinfo(searchstatement);
        }

        private void Showinvoiceinfo(Func<string>searchstringforusers)
        {
            const string V = "select * from vw_invoice where 1=1 and invoicetype=1";
            var query = database.Database.SqlQuery<vw_invoice>(V + searchstringforusers());
            var result = query.ToList();
            dataGrid_showinvoice.ItemsSource = result;
        }
        private  string searchstatement()
        {
            const string V = " and invoicedate  between '";
            string search = V + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(c_az.Text.Trim()) + "' and '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(c_ta.Text.Trim()))) + "'";
            if (txt_name.Text!="")
            {
                search += " and customername like '%" + txt_name.Text.Trim()+"%'";
            }
            else if (txt_tell.Text!="")
            {
                search += " and customertel like '%" + txt_tell.Text.Trim() + "%'"; 
            }

            return search;
        }

        private void Image_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        ///////////////تابع ساخت شرط برای نمایش در دیتا گرید 
     
     
      



        private void Image_search_MouseDown(object sender, MouseButtonEventArgs e)
        {

            Showinvoiceinfo(searchstatement);

        }

        private void Btn_recive_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txt_name_name.Text == "" || txt_pass.Text == "")
                {
                    MessageBox.Show("لطفا نام کابری و رمز عبور  خود ر وارد کنید ", "خطا", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    smswebservice.SendReceive sms = new smswebservice.SendReceive();
                    string message = "";
                    smswebservice.SMSLineNumber[] smsline = sms.GetSMSLines(txt_name_name.Text, txt_pass.Text, ref message);
                    dataGrid_line_id.ItemsSource = smsline;
                }
               
                
            }
            catch
            {
                MessageBox.Show("در ارتباط با وب سرویس مشکلی به وجود امد ","خطا",MessageBoxButton.OK,MessageBoxImage.Warning);
            }
        }

        private void Btn_sendsms_Click(object sender, RoutedEventArgs e)
        {
            
            //try
            //{
                int smsLineID = 0;
                List<smswebservice.WebServiceSmsSend> sendDetails = new List<smswebservice.WebServiceSmsSend>();

                {
                    string messageBody = string.Empty;
                    long mobileNo = 0;
                    bool isFlash = false;

                    ////////ا?جاد حلقه براي ارسال گروهي پيامک
                    int datagridrowcount = dataGrid_showinvoice.Items.Count;
                    for (int i = 0; i < datagridrowcount - 1; i++)
                    {
                        CheckBox mycheckbox = new CheckBox();
                        mycheckbox = dataGrid_showinvoice.Columns[5].GetCellContent(dataGrid_showinvoice.Items[i]) as CheckBox;

                        if (mycheckbox.IsChecked == true)
                        {
                            messageBody = "مشتری گرامی " + (dataGrid_showinvoice.Columns[1].GetCellContent(dataGrid_showinvoice.Items[i]) as TextBlock).Text + "در تاریخ  "
                                + (dataGrid_showinvoice.Columns[3].GetCellContent(dataGrid_showinvoice.Items[i]) as TextBlock).Text + " به مبلغ" +
                                (dataGrid_showinvoice.Columns[4].GetCellContent(dataGrid_showinvoice.Items[i]) as TextBlock).Text + " صادر شد";
                            mobileNo = Convert.ToInt64((dataGrid_showinvoice.Columns[2].GetCellContent(dataGrid_showinvoice.Items[i]) as TextBlock).Text);

                            isFlash = false;
                            sendDetails.Add(new smswebservice.WebServiceSmsSend()
                            {
                                IsFlash = isFlash,
                                MessageBody = messageBody,
                                MobileNo = mobileNo
                            });
                        }
                       
                    }
            }
                   
                smswebservice.SendReceive ws = new smswebservice.SendReceive();


                ////////چک کردن آي دي خط
                if (!int.TryParse(txt_id.Text, out smsLineID)) throw new Exception("شماره آي دي خط اشتباه است");


                string message = string.Empty;


                ////////ارسال اطلاعات به وب سرويس
                long[] result = ws.SendMessage(txt_name_name.Text, txt_pass.Text, sendDetails.ToArray(), smsLineID, null, ref message);
                if (!string.IsNullOrWhiteSpace(message))
                    throw new Exception(message);

                StringBuilder sbResult = new StringBuilder();
                foreach (long current in result)
                    sbResult.Append(current + ",");


               
            //}
            //catch
            //{
            //    MessageBox.Show("در ارسال پيام مشکلي بوجود آمده است");
            //}
            //finally
            //{
            //    MessageBox.Show("پيامک ها شما با موفقيت ارسال شد");
            //}

        }
    }
}