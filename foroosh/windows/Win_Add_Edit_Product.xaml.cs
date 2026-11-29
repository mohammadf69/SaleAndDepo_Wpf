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
using foroosh.Madule;
using Microsoft.Win32;
using System.IO;
using DataAccessLayer;
using System.Drawing;

namespace foroosh
{
    /// <summary>
    /// Interaction logic for Win_Add_Edit_Product.xaml
    /// </summary>
    public partial class Win_Add_Edit_Product : Window
    {
      
        public Win_Add_Edit_Product()
        {
            InitializeComponent();
        }
        string strname,imagename;
        anbarzamzamEntities db = new anbarzamzamEntities();

      
        public byte win_type { get; set; }
        public int productid { get; set; }
        public string Productname{ get; set; }
        public string productdesc { get; set; }
    

        private void Image_close_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            rdb_num.IsChecked = true;
            txt_productname.Focus();
            lbl_username.Content = publicvariable.gusername+ " "+publicvariable.guserfamily;
            lbl_userdate.Content = string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text));
            switch (win_type)
            {
                case 1:
                    {
                        break;
                    }
                case 2:
                    {
                        txt_productname.Text = Productname;
                        txt_desc.Text = productdesc;
                        ///////////////////////
                        showimage();
                        //////////////////////
                        break;
                    }   
            }
        }

        private void showimage()
        {/////////////////////////////////این بلوک از دستورات برای ایجاد  یک تصویر از دیتابیس می باشد
            var query = (from i in db.products where i.ProductID == productid select i);
            var result = query.ToList();
            if (result[0].PrductImage !=null)
            {
                byte[] imagearr = (byte[])result[0].PrductImage;
                MemoryStream stream = new MemoryStream();
                stream.Write(imagearr, 0, imagearr.Length);
                System.Drawing.Image img = System.Drawing.Image.FromStream(stream);
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                MemoryStream ms = new MemoryStream();
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
           
                ms.Seek(0, SeekOrigin.Begin);
                bi.StreamSource = ms;
                bi.EndInit();
                imageshow.Source = bi;
            }
        }

        private void Btn_sabt_Click(object sender, RoutedEventArgs e)
        {
            if (!cheacknullable())
            {
                return;
            }
            
            try {

                switch (win_type)
                {

                    case 1: {
                            byte productactive = 1;
                            if (imagename != null)
                    {
                        ////دستورات تبدیل رشته به دیتا بیس
                        FileStream fs = new FileStream(imagename, FileMode.Open, FileAccess.Read);
                        byte[] imgbytearr = new byte[fs.Length];
                        fs.Read(imgbytearr, 0, Convert.ToInt32(fs.Length));
                        fs.Close();
                                /////ذخیره اطلاعات از طریق استورید پروسیجر
                                byte unit = 0;
                                if (rdb_num.IsChecked==true)
                                {
                                    unit = 1;
                                }
                                else if (rdb_meter.IsChecked==true)
                                {
                                    unit = 2;
                                }
                                else if (rdb_box.IsChecked==true)
                                {
                                    unit = 3;
                                }
                                else if (rdb_device.IsChecked==true)
                                {
                                    unit = 4;
                                }


                                db.sp_ins_product(txt_productname.Text.Trim(), txt_desc.Text.Trim(), imgbytearr, lbl_userdate.Content.ToString(), publicvariable.guserid,productactive,unit);

                                
                                db.SaveChanges();
                        MessageBox.Show("ثبت اطلاعات  با موفقیت انجام شد", "ثبت اطلاعات", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                            else
                            {
                                MessageBox.Show("لطفا یک تصویر جدید  برای محصول انتخاب کنید", "ثبت اطلاعات", MessageBoxButton.OK, MessageBoxImage.Information);
                                return;
                            }


                            break;
                }
                    case 2:
                        {
                             byte productactive = 1;
                            if(imagename!=null)
                            {/////////////////////دستورات تبدیل رشته به دیتابیس
                                FileStream fi = new FileStream(imagename, FileMode.Open, FileAccess.Read);
                                byte[] imgbytearray = new byte[fi.Length];
                                fi.Read(imgbytearray, 0, Convert.ToInt32(fi.Length));
                                fi.Close();
                                /////////////////////ذخیره اطلاعات در دیتابیس
                               

                                db.SaveChanges();
                                MessageBox.Show(" ویرایش اطلاعات با موفقیت انجام شد", "ویرایش", MessageBoxButton.OK, MessageBoxImage.Information);


                                byte unit = 0;
                                if (rdb_num.IsChecked == true)
                                {
                                    unit = 1;
                                }
                                else if (rdb_meter.IsChecked == true)
                                {
                                    unit = 2;
                                }
                                else if (rdb_box.IsChecked == true)
                                {
                                    unit = 3;
                                }
                                else if (rdb_device.IsChecked == true)
                                {
                                    unit = 4;
                                }
                                db.sp_update_product(productid, txt_productname.Text.Trim(), txt_desc.Text.Trim(),  productactive, imgbytearray, unit);

                            }
                            else if (imagename==null)
                            {
                                byte unit = 0;
                                if (rdb_num.IsChecked == true)
                                {
                                    unit = 1;
                                }
                                else if (rdb_meter.IsChecked == true)
                                {
                                    unit = 2;
                                }
                                else if (rdb_box.IsChecked == true)
                                {
                                    unit = 3;
                                }
                                else if (rdb_device.IsChecked == true)
                                {
                                    unit = 4;
                                }
                                db.sp_Product_Update2(productid, txt_productname.Text.Trim(), txt_desc.Text.Trim(), productactive,unit);
                                MessageBox.Show(" ویرایش اطلاعات با موفقیت انجام  شد", "ویرایش", MessageBoxButton.OK, MessageBoxImage.Information);
                            }

                            break;
                        }

            }
            }
            catch(Exception ex)
            {
                MessageBox.Show("در ثبت اطلاعات مشکلی به وجود امده است . شرح مشکل" + ex.ToString());

            }
            finally
            {
                this.Close();
            }
            






        }

     
       
        

        private bool cheacknullable()
        {
            if (txt_productname.Text=="")
            {
                MessageBox.Show("نام محصول خالی است", "اخطار", MessageBoxButton.OK, MessageBoxImage.Warning);
                txt_productname.Focus();
                return false;
            }
        
            return true;


        }

        private void Btn_exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Image2_MouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                FileDialog flshow = new OpenFileDialog();
                flshow.Filter = "Image File (*.jpg;*.png;*.bmp;*.gif)|*.jpg;*.png;*.bmp;*.gif";
                flshow.ShowDialog();
                {
                    strname = flshow.SafeFileName;
                    imagename = flshow.FileName;
                    if(imagename!="")
                    { 
                    ImageSourceConverter isc = new ImageSourceConverter();
                    imageshow.SetValue(System.Windows.Controls.Image.SourceProperty, isc.ConvertFromString(imagename));
                    }
                }
                flshow = null;
            }
            catch
            {
                MessageBox.Show("در بارگذاری تصویر مشکل به وجود امد .لطفا دوباره سعی کنید","خطا",MessageBoxButton.OK,MessageBoxImage.Error);
            }
         
        }
    }
}
