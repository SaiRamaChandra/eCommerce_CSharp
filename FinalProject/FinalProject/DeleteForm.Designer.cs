namespace FinalProject
{
    partial class DeleteForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.productButton = new System.Windows.Forms.Button();
            this.vendorButton = new System.Windows.Forms.Button();
            this.productGroupBox = new System.Windows.Forms.GroupBox();
            this.vendorGroupBox = new System.Windows.Forms.GroupBox();
            this.resultLabel = new System.Windows.Forms.Label();
            this.productLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.productComboBox = new System.Windows.Forms.ComboBox();
            this.vendorComboBox = new System.Windows.Forms.ComboBox();
            this.exitButton = new System.Windows.Forms.Button();
            this.pDeleteButton = new System.Windows.Forms.Button();
            this.vDeleteButton = new System.Windows.Forms.Button();
            this.productGroupBox.SuspendLayout();
            this.vendorGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // productButton
            // 
            this.productButton.Location = new System.Drawing.Point(103, 48);
            this.productButton.Name = "productButton";
            this.productButton.Size = new System.Drawing.Size(125, 41);
            this.productButton.TabIndex = 0;
            this.productButton.Text = "Product";
            this.productButton.UseVisualStyleBackColor = true;
            this.productButton.Click += new System.EventHandler(this.productButton_Click);
            // 
            // vendorButton
            // 
            this.vendorButton.Location = new System.Drawing.Point(574, 48);
            this.vendorButton.Name = "vendorButton";
            this.vendorButton.Size = new System.Drawing.Size(113, 43);
            this.vendorButton.TabIndex = 1;
            this.vendorButton.Text = "Vendor";
            this.vendorButton.UseVisualStyleBackColor = true;
            this.vendorButton.Click += new System.EventHandler(this.vendorButton_Click);
            // 
            // productGroupBox
            // 
            this.productGroupBox.Controls.Add(this.pDeleteButton);
            this.productGroupBox.Controls.Add(this.productComboBox);
            this.productGroupBox.Controls.Add(this.productLabel);
            this.productGroupBox.Location = new System.Drawing.Point(79, 110);
            this.productGroupBox.Name = "productGroupBox";
            this.productGroupBox.Size = new System.Drawing.Size(266, 216);
            this.productGroupBox.TabIndex = 2;
            this.productGroupBox.TabStop = false;
            this.productGroupBox.Text = "Product Form";
            this.productGroupBox.Visible = false;
            // 
            // vendorGroupBox
            // 
            this.vendorGroupBox.Controls.Add(this.vDeleteButton);
            this.vendorGroupBox.Controls.Add(this.vendorComboBox);
            this.vendorGroupBox.Controls.Add(this.label2);
            this.vendorGroupBox.Location = new System.Drawing.Point(482, 110);
            this.vendorGroupBox.Name = "vendorGroupBox";
            this.vendorGroupBox.Size = new System.Drawing.Size(255, 216);
            this.vendorGroupBox.TabIndex = 3;
            this.vendorGroupBox.TabStop = false;
            this.vendorGroupBox.Text = "Vendor Form";
            this.vendorGroupBox.Visible = false;
            // 
            // resultLabel
            // 
            this.resultLabel.Location = new System.Drawing.Point(355, 350);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(100, 23);
            this.resultLabel.TabIndex = 4;
            // 
            // productLabel
            // 
            this.productLabel.AutoSize = true;
            this.productLabel.Location = new System.Drawing.Point(6, 61);
            this.productLabel.Name = "productLabel";
            this.productLabel.Size = new System.Drawing.Size(93, 16);
            this.productLabel.TabIndex = 0;
            this.productLabel.Text = "Product Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Vendor ";
            // 
            // productComboBox
            // 
            this.productComboBox.FormattingEnabled = true;
            this.productComboBox.Location = new System.Drawing.Point(120, 53);
            this.productComboBox.Name = "productComboBox";
            this.productComboBox.Size = new System.Drawing.Size(121, 24);
            this.productComboBox.TabIndex = 1;
            // 
            // vendorComboBox
            // 
            this.vendorComboBox.FormattingEnabled = true;
            this.vendorComboBox.Location = new System.Drawing.Point(92, 37);
            this.vendorComboBox.Name = "vendorComboBox";
            this.vendorComboBox.Size = new System.Drawing.Size(121, 24);
            this.vendorComboBox.TabIndex = 1;
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(370, 418);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(85, 32);
            this.exitButton.TabIndex = 7;
            this.exitButton.Text = "Exit";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // pDeleteButton
            // 
            this.pDeleteButton.Location = new System.Drawing.Point(74, 127);
            this.pDeleteButton.Name = "pDeleteButton";
            this.pDeleteButton.Size = new System.Drawing.Size(75, 23);
            this.pDeleteButton.TabIndex = 2;
            this.pDeleteButton.Text = "Delete";
            this.pDeleteButton.UseVisualStyleBackColor = true;
            this.pDeleteButton.Click += new System.EventHandler(this.pDeleteButton_Click);
            // 
            // vDeleteButton
            // 
            this.vDeleteButton.Location = new System.Drawing.Point(76, 111);
            this.vDeleteButton.Name = "vDeleteButton";
            this.vDeleteButton.Size = new System.Drawing.Size(75, 23);
            this.vDeleteButton.TabIndex = 2;
            this.vDeleteButton.Text = "Delete";
            this.vDeleteButton.UseVisualStyleBackColor = true;
            this.vDeleteButton.Click += new System.EventHandler(this.vDeleteButton_Click);
            // 
            // DeleteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 495);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.resultLabel);
            this.Controls.Add(this.vendorGroupBox);
            this.Controls.Add(this.productGroupBox);
            this.Controls.Add(this.vendorButton);
            this.Controls.Add(this.productButton);
            this.Name = "DeleteForm";
            this.Text = "DeleteForm";
            this.Load += new System.EventHandler(this.DeleteForm_Load);
            this.productGroupBox.ResumeLayout(false);
            this.productGroupBox.PerformLayout();
            this.vendorGroupBox.ResumeLayout(false);
            this.vendorGroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button productButton;
        private System.Windows.Forms.Button vendorButton;
        private System.Windows.Forms.GroupBox productGroupBox;
        private System.Windows.Forms.GroupBox vendorGroupBox;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.ComboBox productComboBox;
        private System.Windows.Forms.Label productLabel;
        private System.Windows.Forms.ComboBox vendorComboBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button exitButton;
        private System.Windows.Forms.Button pDeleteButton;
        private System.Windows.Forms.Button vDeleteButton;
    }
}