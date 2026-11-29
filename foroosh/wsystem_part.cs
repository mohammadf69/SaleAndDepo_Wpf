using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccessLayer;

namespace foroosh                                             
{
    public partial class wsystem_part : Form
    {
        public wsystem_part()
        {
            InitializeComponent();
        }
        anbarzamzamEntities database = new anbarzamzamEntities();
        private void system_part_Load(object sender, EventArgs e)
        {
            pictureBox2.Parent = pictureBox1;
            label1.Parent = pictureBox1;
            tree_ajza.Parent = pictureBox1;
            btn_exit.Parent = pictureBox1;
            btn_new_r.Parent = pictureBox1;
        }

        private void system_part_Activated(object sender, EventArgs e)
        {
            tree_ajza.Nodes.Clear();
            TreeNode n = new TreeNode("سیسیتم حقوق دسترسی ");
            n.ForeColor = Color.Red;
            n.Tag = ("1");
            tree_ajza.Nodes.Add(n);
            ////////////////
            LoadTreeView(n);
            /////////////
        }


        private void LoadTreeView(TreeNode TN)
        {

            int TagInt;
            TagInt = Convert.ToInt32(TN.Tag);
            /////////////////////////////////////////////////////////////////////////
            var query = from SPF in database.vw_sysytem
                        where SPF.systempart_level == TagInt
                        select SPF;
            var users = query.ToList();

            if (users.Count > 0)
            {
                for (int I = 0; I < users.Count; I++)
                {
                    TreeNode M = new TreeNode();
                    M.Tag = users[I].systempart_id;
                    M.Text = M.Tag + " - " + users[I].systempart_name;
                    M.ToolTipText = "" + M.Tag;

                    if (TN.Level < this.imageList.Images.Count - 1)
                    {
                        M.ImageIndex = TN.Level + 1;
                        M.SelectedImageIndex = TN.Level + 1;
                    }
                    else
                    {
                        M.ImageIndex = this.imageList.Images.Count - 1;
                        M.SelectedImageIndex = this.imageList.Images.Count - 1;
                    }
                    TN.Nodes.Add(M);
                    int CH = Convert.ToInt32(users[I].countchild);
                    if (CH > 0)
                    {
                        LoadTreeView(M);
                    }
                    M = null;
                }
            }

        }


        private void btn_exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_new_r_Click(object sender, EventArgs e)
        {
            if (tree_ajza.SelectedNode==null)
            {
                MessageBox.Show("لطفا ابتدا یکی از اجزا رار انتخاب کنید");
                return;
            }
            win_add_systempart was = new win_add_systempart();
            int gettag = Convert.ToInt32(tree_ajza.SelectedNode.Tag);
            was.getsystempart=gettag;
            was.ShowDialog();
        }
    }
}
