namespace GadgetHub_WinForms_Admin_Panel
{
    partial class AdministratorsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvAdministrators;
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
            this.dgvAdministrators = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdministrators)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAdministrators
            // 
            this.dgvAdministrators.AllowUserToAddRows = false;
            this.dgvAdministrators.AllowUserToDeleteRows = false;
            this.dgvAdministrators.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdministrators.BackgroundColor = System.Drawing.Color.White;
            this.dgvAdministrators.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvAdministrators.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdministrators.Location = new System.Drawing.Point(20, 80);
            this.dgvAdministrators.MultiSelect = false;
            this.dgvAdministrators.Name = "dgvAdministrators";
            this.dgvAdministrators.ReadOnly = true;
            this.dgvAdministrators.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdministrators.Size = new System.Drawing.Size(740, 280);
            this.dgvAdministrators.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Administrators";
            // 
            // AdministratorsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(780, 450);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvAdministrators);
            this.Name = "AdministratorsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AdministratorsForm";
            this.Load += new System.EventHandler(this.AdministratorsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdministrators)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
