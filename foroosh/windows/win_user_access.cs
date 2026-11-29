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
    public partial class win_user_access : Form
    {
        public win_user_access()
        {
            InitializeComponent();
        }
        public int getuserid { get; set; }
        anbarzamzamEntities database = new anbarzamzamEntities();
        private void system_part_Load(object sender, EventArgs e)
        {
            pictureBox2.Parent = pictureBox1;
            label1.Parent = pictureBox1;
            tree_ajza.Parent = pictureBox1;
            btn_exit.Parent = pictureBox1;
            btn_access.Parent = pictureBox1;
            lbl_username.Parent = pictureBox1;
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

     
        /// <summary>
        ///   این متد برای چک گذلشتن فرزندان یک نود بکار میرود  
        /// </summary>
        /// <param name="node"></param>
        /// <param name="ischecked"></param>
        private void Cheacktreeveiwchild(TreeNode node, Boolean ischecked)
        {
            foreach (TreeNode item in node.Nodes)
            {
                item.Checked = ischecked;
                if (item.Nodes.Count>0)
                {
                    this.Cheacktreeveiwchild(item, ischecked);
                }
            }
        }
        private void LoadTreeView(TreeNode TN)
        {
            int TagInt;
            TagInt = Convert.ToInt32(TN.Tag);

            var query = from SPF in database.vw_sysytem
                        where SPF.systempart_level == TagInt
                        select SPF;
            var users = query.ToList();

            if (users.Count > 0)
            {
                int get_sysPartFormId;

                for (int I = 0; I < users.Count; I++)
                {
                    TreeNode M = new TreeNode();
                    M.Tag = users[I].systempart_id;
                    M.Text = M.Tag + " - " + users[I].systempart_name;
                    M.ToolTipText = "" + M.Tag;
                    get_sysPartFormId = Convert.ToInt32(M.Tag);
                    var query1 = from UA in database.user_access
                                 where UA.userid == this.getuserid
                                 where UA.systempartid == get_sysPartFormId
                                 select UA;
                    var users1 = query1.ToList();
                    if (users1.Count > 0)
                        M.Checked = true;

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







        private void tree_ajza_AfterCheck(object sender, TreeViewEventArgs e)
        {
            Cheacktreeveiwchild(e.Node,e.Node.Checked);
        }

        private void btn_user_access(object sender, EventArgs e)
        {
            GetArrayofCheckedNodes();
            MessageBox.Show("ثبت دسترسی با موفقیت انجام شد");
        }
        private string GetArrayofCheckedNodes()
        {
            return string.Join(" , ", GetCheckedNodes(tree_ajza.Nodes));
        }
     ////////////////چک کردن نودهای تیک خورده یا نخورده 
     
        public List<string> GetCheckedNodes(TreeNodeCollection nodes)
        {
            List<string> nodeList = new List<string>();
            if (nodes == null)
            {
                return nodeList;
            }

            foreach (TreeNode childNode in nodes)
            {
                if (childNode.Checked)
                {

                    user_access UserAccess = new user_access();
                    UserAccess.userid = this.getuserid;
                    UserAccess.systempartid = Convert.ToInt32(childNode.Tag);


                    var query = from SPF in database.user_access
                                where SPF.userid == UserAccess.userid
                                where SPF.systempartid == UserAccess.systempartid
                                select SPF;
                    var users = query.ToList();

                    if (users.Count == 0)
                    {
                        database.user_access.Add(UserAccess);
                        database.SaveChanges();
                      
                    }
                }
#pragma warning disable CS0252 // Possible unintended reference comparison; left hand side needs cast
                else if (childNode.Checked == false && childNode.Tag != "1")
#pragma warning restore CS0252 // Possible unintended reference comparison; left hand side needs cast
                {
                    try
                    {
                        database.sp_Del_UserAccess(this.getuserid, Convert.ToInt32(childNode.Tag));
                        database.SaveChanges();
                    }
                    catch
                    {
                        MessageBox.Show("در ثبت دسترسی ها مشکلی بوجود آمده است");
                    }
                }
                nodeList.AddRange(GetCheckedNodes(childNode.Nodes));
            }
            return nodeList;
        }
    }
}
