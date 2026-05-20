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
    public partial class InsertForm : Form
    {
        //Created by Sai Rama Chandra Rao Adavi and Kaveri
        private static InsertForm instance;
        public InsertForm()
        {
            InitializeComponent();
        }//ctor



        private void InsertForm_Load(object sender, EventArgs e)
        {
            BindingSource bindingSource = new BindingSource();
            VendorIntermediary vendorIntermediary = new VendorIntermediary();
            bindingSource.DataSource = vendorIntermediary.GetVendor();

            vendorComboBox.Items.Clear();
            vendorComboBox.DataSource = bindingSource;
            vendorComboBox.DisplayMember = "VendorId";
            vendorComboBox.ValueMember = "VendorId";
            vendorComboBox.DataBindings.Add("text",bindingSource,"VendorId",
                false,DataSourceUpdateMode.Never);

        }//InsertForm_Load

        private void InsertForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            instance = null;
        }//InsertForm_FormClosing

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }//exitButton_Click


        private void saveButton_Click(object sender, EventArgs e)
        {
            ItemsIntermediary itemsIntermediary = new ItemsIntermediary();
            int result = itemsIntermediary.InsertProduct(productTextBox.Text, (int)priceNumericUpDown.Value, manuDateTimePicker.Value, (int)vendorComboBox.SelectedValue);
            if (result != 0)
            {
                messageLabel.Text = $"{result} row inserted successfully";
                priceNumericUpDown.DataBindings.Clear();
                productTextBox.DataBindings.Clear();
                vendorComboBox.DataBindings.Clear();
                manuDateTimePicker.DataBindings.Clear();
            }//if block
            else
            {
                messageLabel.Text = $"Error: {itemsIntermediary.DbError}";
            }//else
        }//saveButton_Click
    }//InsertForm Class
}//namespcae

