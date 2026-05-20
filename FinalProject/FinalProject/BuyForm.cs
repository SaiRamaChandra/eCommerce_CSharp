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
    public partial class BuyForm : Form
    {
        public BuyForm()
        {
            InitializeComponent();
            ItemsIntermediary itemsIntermediary = new ItemsIntermediary();
            VendorIntermediary vendorIntermediary = new VendorIntermediary();
            DataTable vendorDt = new DataTable();
            DataTable itemsDt = new DataTable();
            vendorDt = vendorIntermediary.GetVendor();
            itemsDt = itemsIntermediary.GetItems();
            if (itemsDt.Rows.Count > 0)
            {
                BindingSource itemsBs = new BindingSource();
                BindingSource vendorBs = new BindingSource();
                vendorBs.DataSource = vendorDt;
                itemsBs.DataSource = itemsDt;
                productComboBox.DataSource = itemsBs;
                productComboBox.ValueMember = "ProductId";
                productComboBox.DisplayMember = "ProductName";

                brandComboBox.DataSource = vendorBs;
                brandComboBox.DisplayMember = "VendorName";
                brandComboBox.ValueMember = "VendorId";

                productComboBox.DataBindings.Add("Text", itemsBs, "ProductName", false, DataSourceUpdateMode.Never);
                brandComboBox.DataBindings.Add("Text", vendorBs, "VendorName", false, DataSourceUpdateMode.Never);

            }//if block
        }//BuyForm ctor

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }//exitButton_Click

        private void buyButton_Click(object sender, EventArgs e)
        {


            /*ItemsIntermediary itemsIntermediary = new ItemsIntermediary();
            string product = productComboBox.Text;

            DataTable dt = itemsIntermediary.BuyQuery(product);

            if (dt != null && dt.Rows.Count > 0)
            {
                decimal price = Convert.ToDecimal(dt.Rows[0]["Price"]);
                int qty = (int)quantityNumericUpDown.Value;
                decimal total = price * qty;

                messageLabel.Text =
                    $"Product Brought: {product}\n" +
                    $"Brand : {brandComboBox.Text}\n" +
                    $"Price : {total}";
            }//if block
            else
            {
                messageLabel.Text = "Error: " + itemsIntermediary.DbError;
            }//else block*/



            if (productComboBox.SelectedItem == null || brandComboBox.SelectedItem == null)
                return;

            DataRowView productRow = (DataRowView)productComboBox.SelectedItem;

            int productVendorId = Convert.ToInt32(productRow["VendorId"]);
            int selectedVendorId = Convert.ToInt32(brandComboBox.SelectedValue);

            string productName = productRow["ProductName"].ToString();
            decimal price = Convert.ToDecimal(productRow["Price"]);
            int qty = (int)quantityNumericUpDown.Value;

            // ❌ BRAND DOES NOT MATCH
            if (productVendorId != selectedVendorId)
            {
                MessageBox.Show("Selected brand does NOT manufacture this product.");
                messageLabel.Text = "";
                return;
            }

            // ✔️ BRAND MATCHES — CALCULATE TOTAL
            decimal total = price * qty;

            messageLabel.Text =
                $"Product Bought: {productName}\n" +
                $"Brand: {brandComboBox.Text}\n" +
                $"Quantity: {qty}\n" +
                $"Total Price: ${total}";
        }//buyButton_Click
    }//BuyForm Class ends
}//namespace
