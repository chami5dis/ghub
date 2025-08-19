namespace GadgetHub_WinForms_Admin_Panel
{
    partial class DistributorOrdersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvDistributorOrders;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvDistributorOrders = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDistributorOrders)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDistributorOrders
            // 
            this.dgvDistributorOrders.AllowUserToAddRows = false;
            this.dgvDistributorOrders.AllowUserToDeleteRows = false;
            this.dgvDistributorOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDistributorOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvDistributorOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDistributorOrders.Location = new System.Drawing.Point(20, 75);
            this.dgvDistributorOrders.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvDistributorOrders.Name = "dgvDistributorOrders";
            this.dgvDistributorOrders.ReadOnly = true;
            this.dgvDistributorOrders.RowHeadersVisible = false;
            this.dgvDistributorOrders.RowTemplate.Height = 24;
            this.dgvDistributorOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDistributorOrders.Size = new System.Drawing.Size(993, 381);
            this.dgvDistributorOrders.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(15, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 40);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Distributor Orders";
            // 
            // DistributorOrdersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1039, 481);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvDistributorOrders);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "DistributorOrdersForm";
            this.Text = "Distributor Orders";
            this.Load += new System.EventHandler(this.DistributorOrdersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDistributorOrders)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
    }
}
