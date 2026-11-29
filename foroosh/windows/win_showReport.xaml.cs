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
using CrystalDecisions.ReportSource;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using SAPBusinessObjects.WPF.Viewer;

namespace foroosh
{
    /// <summary>
    /// Interaction logic for win_showReport.xaml
    /// </summary>
    public partial class win_showReport : Window
    {
        public win_showReport()
        {
            InitializeComponent();
        }

        public string Reportname { get; set; }
        public string getformula { get; set; }
        public string[] param = new string[10];

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CrystalDecisions.CrystalReports.Engine.ReportClass Rc = new CrystalDecisions.CrystalReports.Engine.ReportClass();


            string path = System.AppDomain.CurrentDomain.BaseDirectory + "Report/" + this.Reportname;
            Rc.Load(path);
            Rc.RecordSelectionFormula = this.getformula;
            

            switch (Reportname)
            {
                case "customerlist.rpt":
                    {
                        Rc.SetParameterValue("ReportDate", string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text)));
                        break;
                    }
                case "users.rpt":
                    {
                        Rc.SetParameterValue("ReportDate", string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text)));
                        break;
                    }
                case "forooah_koli.rpt":
                    {
                        Rc.SetParameterValue("r_date", string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text)));
                        Rc.SetParameterValue("az_date", param[0]);
                        Rc.SetParameterValue("ta_date", param[1]);
                        break;
                    }
                case "product.rpt":
                    {
                        Rc.SetParameterValue("product_date", string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text)));
                        break;
                    }
                case "forooah_koli_customer.rpt":
                    {
                        Rc.SetParameterValue("r_date", string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text)));
                        Rc.SetParameterValue("az_date", param[0]);
                        Rc.SetParameterValue("ta_date", param[1]);
                        break;

                    }
                case "invoice_report.rpt":
                    {
                        //////////////////////نام مشتری
                        Rc.SetParameterValue("cname", param[1]);
                        /////////////////////تلفن مشتری
                        Rc.SetParameterValue("ctell", param[2]);
                        ///////////////////ادرس
                        Rc.SetParameterValue("caddress", param[3]);
                        /////////////////تاریخ
                        Rc.SetParameterValue("inviocedate", param[4]);
                        ////////////////نوع فاکتور
                        Rc.SetParameterValue("invoicetype", param[5]);
                        //////////////////مبلغ فروش
                        Rc.SetParameterValue("cprice", param[6]);
                        /////////////////شماره فاکتور
                        Rc.SetParameterValue("cinvoice", param[0]);
                        ////////////////////////////تاریخ پرینت
                        Rc.SetParameterValue("pdate", string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(calender.Text)));
                        break;
                    }
            }




            crv.ViewerCore.ReportSource = Rc;
        }
    }
}