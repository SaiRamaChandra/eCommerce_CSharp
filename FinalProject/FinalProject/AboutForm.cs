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
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
        }//ctor

        private void detailsbutton_Click(object sender, EventArgs e)
        {
            detailsLabel.Text = $"This is the final C# Project created by Sai Rama Chandra Rao and Kaveri";
        }//detailsbutton_Click

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }//exitButton_Click
    }//AboutForm Class ends
}//namespace
