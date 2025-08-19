namespace GadgetHub_WinForms_Admin_Panel
{
    partial class AddEditProductForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblDetails;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtDetails;

        private System.Windows.Forms.Button btnUploadImage;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblColor = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblDetails = new System.Windows.Forms.Label();

            this.txtName = new System.Windows.Forms.TextBox();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtDetails = new System.Windows.Forms.TextBox();

            this.btnUploadImage = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();

            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Size = new System.Drawing.Size(400, 40);
            this.lblTitle.Text = "Add / Edit Product";
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(20, 80);
            this.lblName.Size = new System.Drawing.Size(120, 25);
            this.lblName.Text = "Product Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(150, 80);
            this.txtName.Size = new System.Drawing.Size(300, 30);
            // 
            // lblBrand
            // 
            this.lblBrand.Location = new System.Drawing.Point(20, 120);
            this.lblBrand.Size = new System.Drawing.Size(120, 25);
            this.lblBrand.Text = "Brand:";
            // 
            // txtBrand
            // 
            this.txtBrand.Location = new System.Drawing.Point(150, 120);
            this.txtBrand.Size = new System.Drawing.Size(300, 30);
            // 
            // lblColor
            // 
            this.lblColor.Location = new System.Drawing.Point(20, 160);
            this.lblColor.Size = new System.Drawing.Size(120, 25);
            this.lblColor.Text = "Color:";
            // 
            // txtColor
            // 
            this.txtColor.Location = new System.Drawing.Point(150, 160);
            this.txtColor.Size = new System.Drawing.Size(300, 30);
            // 
            // lblSize
            // 
            this.lblSize.Location = new System.Drawing.Point(20, 200);
            this.lblSize.Size = new System.Drawing.Size(120, 25);
            this.lblSize.Text = "Size:";
            // 
            // txtSize
            // 
            this.txtSize.Location = new System.Drawing.Point(150, 200);
            this.txtSize.Size = new System.Drawing.Size(300, 30);
            // 
            // lblPrice
            // 
            this.lblPrice.Location = new System.Drawing.Point(20, 240);
            this.lblPrice.Size = new System.Drawing.Size(120, 25);
            this.lblPrice.Text = "Price:";
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(150, 240);
            this.txtPrice.Size = new System.Drawing.Size(300, 30);
            // 
            // lblDetails
            // 
            this.lblDetails.Location = new System.Drawing.Point(20, 280);
            this.lblDetails.Size = new System.Drawing.Size(120, 25);
            this.lblDetails.Text = "Details:";
            // 
            // txtDetails
            // 
            this.txtDetails.Location = new System.Drawing.Point(150, 280);
            this.txtDetails.Size = new System.Drawing.Size(300, 30);
            // 
            // btnUploadImage
            // 
            this.btnUploadImage.Location = new System.Drawing.Point(20, 330);
            this.btnUploadImage.Size = new System.Drawing.Size(150, 40);
            this.btnUploadImage.Text = "Upload Image";
            this.btnUploadImage.Click += new System.EventHandler(this.BtnUploadImage_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(200, 330);
            this.btnSave.Size = new System.Drawing.Size(150, 40);
            this.btnSave.Text = "Save Product";
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // AddEditProductForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 420);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblBrand);
            this.Controls.Add(this.txtBrand);
            this.Controls.Add(this.lblColor);
            this.Controls.Add(this.txtColor);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.txtSize);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblDetails);
            this.Controls.Add(this.txtDetails);
            this.Controls.Add(this.btnUploadImage);
            this.Controls.Add(this.btnSave);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add/Edit Product";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
