namespace GadgetHub_WinForms_Admin_Panel
{
    partial class DistributorsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvDistributors;
        private System.Windows.Forms.Label lblTitle;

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
            this.dgvDistributors = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDistributors)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDistributors
            // 
            this.dgvDistributors.AllowUserToAddRows = false;
            this.dgvDistributors.AllowUserToDeleteRows = false;
            this.dgvDistributors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDistributors.BackgroundColor = System.Drawing.Color.White;
            this.dgvDistributors.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvDistributors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDistributors.Location = new System.Drawing.Point(20, 80);
            this.dgvDistributors.MultiSelect = false;
            this.dgvDistributors.Name = "dgvDistributors";
            this.dgvDistributors.ReadOnly = true;
            this.dgvDistributors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDistributors.Size = new System.Drawing.Size(740, 280);
            this.dgvDistributors.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Distributors";
            // 
            // DistributorsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(780, 450);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvDistributors);
            this.Name = "DistributorsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DistributorsForm";
            this.Load += new System.EventHandler(this.DistributorsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDistributors)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
