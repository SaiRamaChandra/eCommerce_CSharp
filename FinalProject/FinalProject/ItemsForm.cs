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
    public partial class ItemsForm : Form
    {
        //Created by Sai Rama Chandra Rao Adavi and Kaveri
        private static ItemsForm itemsForm;
        public ItemsForm()
        {
            InitializeComponent();
        }//ctor

        private void ItemsForm_Load(object sender, EventArgs e)
        {
            ItemsIntermediary itemsIntermediary = new ItemsIntermediary();
            DataTable itemsDt= new DataTable();
            if(itemsDt != null)
            {
                itemsDt = itemsIntermediary.GetItems();
                detailsDataGridView.DataSource= itemsDt;
                detailsDataGridView.AllowUserToAddRows = false;
                detailsDataGridView.AllowUserToDeleteRows = false;
                detailsDataGridView.AllowUserToOrderColumns = false;
                detailsDataGridView.AutoResizeColumns();
            }//if block
            else
            {
                resultLabel.Text=itemsIntermediary.DbError;
            }//else
        }//ItemsForm_Load

        private void ItemsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            itemsForm = null;
        }//ItemsForm_FormClosing

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }//exitButton_Click
    }//ItemsForm Class
}//namespace
