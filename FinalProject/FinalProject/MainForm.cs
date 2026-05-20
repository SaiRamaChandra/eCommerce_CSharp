using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject
{
    //Created by Sai Rama Chandra Rao Adavi and Kaveri
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }//MainForm

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.MdiParent = this;
            aboutForm.Show();
        }//aboutToolStripMenuItem_Click

        private void insertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InsertForm insertForm = new InsertForm();
            insertForm.MdiParent = this;
            insertForm.Show();
        }//insertToolStripMenuItem_Click

        private void itemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ItemsForm itemsForm = new ItemsForm();
            itemsForm.MdiParent = this;
            itemsForm.Show();
        }//itemsToolStripMenuItem_Click

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteForm deleteForm = new DeleteForm();
            deleteForm.MdiParent = this;
            deleteForm.Show();
        }//deleteToolStripMenuItem_Click

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateForm updateForm = new UpdateForm();
            updateForm.MdiParent = this;
            updateForm.Show();
        }//updateToolStripMenuItem_Click

        private void buyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BuyForm buyForm = new BuyForm();
            buyForm.MdiParent = this;
            buyForm.Show();
        }//buyToolStripMenuItem_Click
    }//MainForm class
}//namespace
