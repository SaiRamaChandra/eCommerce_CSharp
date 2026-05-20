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
    //Cretaed by Sai Rama Chandra Rao Adavi and Kaveri
    public partial class DeleteForm : Form
    {
        public DeleteForm()
        {
            InitializeComponent();
        }//ctor

        private void DeleteForm_Load(object sender, EventArgs e)
        {
            StartingForm();
        }//DeleteForm_Load

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }//exitButton_Click

        private void productButton_Click(object sender, EventArgs e)
        {
            productGroupBox.Visible = true;
            vendorGroupBox.Visible = false;
            
            ItemsIntermediary itemsIntermediary = new ItemsIntermediary();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = itemsIntermediary.GetItems();

           // productComboBox.Items.Clear();
            productComboBox.DataSource = bindingSource;
            productComboBox.DisplayMember = "ProductName";
            productComboBox.ValueMember = "ProductName";
            productComboBox.DataBindings.Add("text", bindingSource, "ProductName",
                false, DataSourceUpdateMode.Never);


        }//productButton_Click

        private void vendorButton_Click(object sender, EventArgs e)
        {
            productGroupBox.Visible = false;
            vendorGroupBox.Visible = true ;
            
            VendorIntermediary vendorIntermediary = new VendorIntermediary();

            BindingSource bSource = new BindingSource();
            bSource.DataSource = vendorIntermediary.GetVendor();

           // vendorComboBox.Items.Clear();
            vendorComboBox.DataSource = bSource;
            vendorComboBox.DisplayMember = "VendorName";
           vendorComboBox.ValueMember = "VendorId";
            vendorComboBox.DataBindings.Add("text", bSource, "VendorName",
                false, DataSourceUpdateMode.Never);



        }//vendorButton_Click

        public void StartingForm()
        {
            productGroupBox.Visible=false;
            vendorGroupBox.Visible=false;
            productComboBox.DataBindings.Clear();
            vendorComboBox.DataBindings.Clear();
        }//StartingForm()

        private void pDeleteButton_Click(object sender, EventArgs e)
        {
            ItemsIntermediary itemsIntermediary = new ItemsIntermediary();
            String deletingProduct = productComboBox.Text;

            int result = itemsIntermediary.DeleteRow(deletingProduct);
            if (result > 0)
            {
                resultLabel.Text = $"{result} row Deleted";
                StartingForm();
            }//if block
            else
            {
                resultLabel.Text = itemsIntermediary.DbError;
            }//else
        }//pDeleteButton_Click

        private void vDeleteButton_Click(object sender, EventArgs e)
        {
            String deletingVendor = vendorComboBox.Text;

            VendorIntermediary vendorIntermediary = new VendorIntermediary();
            int result = vendorIntermediary.DeleteRow(deletingVendor);
            if (result > 0)
            {
                resultLabel.Text = $"{result} row Deleted";
                StartingForm();
            }//if
            else
            {
                resultLabel.Text = vendorIntermediary.LastError;
            }//else

        }//vDeleteButton_Click
    }//DeleteForm
}//namespace
