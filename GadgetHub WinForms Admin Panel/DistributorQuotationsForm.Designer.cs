namespace GadgetHub_WinForms_Admin_Panel
{
    partial class DistributorQuotationsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvQuotations;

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
            this.dgvQuotations = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuotations)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvQuotations
            // 
            this.dgvQuotations.AllowUserToAddRows = false;
            this.dgvQuotations.AllowUserToDeleteRows = false;
            this.dgvQuotations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuotations.BackgroundColor = System.Drawing.Color.White;
            this.dgvQuotations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuotations.Location = new System.Drawing.Point(17, 73);
            this.dgvQuotations.Margin = new System.Windows.Forms.Padding(2);
            this.dgvQuotations.Name = "dgvQuotations";
            this.dgvQuotations.ReadOnly = true;
            this.dgvQuotations.RowHeadersVisible = false;
            this.dgvQuotations.RowTemplate.Height = 24;
            this.dgvQuotations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuotations.Size = new System.Drawing.Size(821, 389);
            this.dgvQuotations.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 40);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Distributor Quotations";
            // 
            // DistributorQuotationsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(849, 488);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvQuotations);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "DistributorQuotationsForm";
            this.Text = "Distributor Quotations";
            this.Load += new System.EventHandler(this.DistributorQuotationsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuotations)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
    }
}
