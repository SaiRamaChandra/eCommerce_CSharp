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
    public partial class UpdateForm : Form
    {
        public UpdateForm()
        {
            InitializeComponent();
        }//UpdateForm

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }//exitButton_Click

        private void UpdateForm_Load(object sender, EventArgs e)
        {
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
                idComboBox.DataSource = itemsBs;
                idComboBox.ValueMember = "ProductId";
                idComboBox.DisplayMember = "ProductId";

                vIdComboBox.DataSource = vendorBs;
                vIdComboBox.DisplayMember = "VendorId";
                vIdComboBox.ValueMember = "VendorId";

                idComboBox.DataBindings.Add("Text", itemsBs, "ProductId", false, DataSourceUpdateMode.Never);
                vIdComboBox.DataBindings.Add("Text", vendorBs, "VendorId", false, DataSourceUpdateMode.Never);

            }//if block
            else
            {
                messageLabel.Text = itemsIntermediary.DbError;
            }//else
        }//

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (idComboBox.SelectedValue == null)
            {
                messageLabel.Text = "Select a valid Id.";
                return;
            }
            else
            
            {
                if (productTextBox.Text == null   )
                {
                    messageLabel.Text = "Please enter the Product";
                    return;

                }
                else
                {
                    if(vIdComboBox.SelectedValue == null) {
                        messageLabel.Text = "Please enter the vendor";
                        return;
                    }
                    else
                    {
                        if (productTextBox.Text != null)
                        {
                            ItemsIntermediary items = new ItemsIntermediary();
                            int productId = Convert.ToInt32(idComboBox.SelectedValue);
                            String productName = productTextBox.Text;
                            int price = (int)priceNumericUpDown.Value;
                            int vendorId = Convert.ToInt32(vIdComboBox.SelectedValue);
                            DateTime mDate = manuDateTimePicker.Value;

                            if (price <= 0)
                            {
                                messageLabel.Text = "Price must be greater than 0";
                                return;
                            }

                            int rows = items.UpdateProduct(productId, productName, price, mDate, vendorId);

                            if (rows > 0)
                                messageLabel.Text = $"{rows} row(s) updated successfully";
                            else
                                messageLabel.Text = items.DbError;
                        }
                        else{
                            messageLabel.Text = "Please enter the Product";
                            return;

                        }
                    }

                    
                }
            }


                
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            // InitializeComponent();
            idComboBox.SelectedIndex=-1;
            productTextBox.Clear();
            priceNumericUpDown.Value = 0;

        }
    }

    }//updateButton_Click
/*}//UpdateForm Class
}//namespace
*/