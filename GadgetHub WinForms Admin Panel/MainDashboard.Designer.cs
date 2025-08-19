namespace GadgetHub_WinForms_Admin_Panel
{
    partial class MainDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelTopBar;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Button btnProductManagement;
        private System.Windows.Forms.Button btnCustomerOrders;
        private System.Windows.Forms.Button btnDistributorQuotations;
        private System.Windows.Forms.Button btnDistributorOrders;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnDistributors;
        private System.Windows.Forms.Button btnAdministrators;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnAdministrators = new System.Windows.Forms.Button();
            this.btnDistributors = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnDistributorOrders = new System.Windows.Forms.Button();
            this.btnDistributorQuotations = new System.Windows.Forms.Button();
            this.btnCustomerOrders = new System.Windows.Forms.Button();
            this.btnProductManagement = new System.Windows.Forms.Button();
            this.panelTopBar = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            this.panelTopBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.panelSidebar.Controls.Add(this.btnAdministrators);
            this.panelSidebar.Controls.Add(this.btnDistributors);
            this.panelSidebar.Controls.Add(this.btnCustomers);
            this.panelSidebar.Controls.Add(this.btnDistributorOrders);
            this.panelSidebar.Controls.Add(this.btnDistributorQuotations);
            this.panelSidebar.Controls.Add(this.btnCustomerOrders);
            this.panelSidebar.Controls.Add(this.btnProductManagement);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(200, 557);
            this.panelSidebar.TabIndex = 0;
            // 
            // btnAdministrators
            // 
            this.btnAdministrators.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAdministrators.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdministrators.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdministrators.ForeColor = System.Drawing.Color.White;
            this.btnAdministrators.Location = new System.Drawing.Point(0, 300);
            this.btnAdministrators.Name = "btnAdministrators";
            this.btnAdministrators.Size = new System.Drawing.Size(200, 50);
            this.btnAdministrators.TabIndex = 6;
            this.btnAdministrators.Text = "Administrators";
            this.btnAdministrators.UseVisualStyleBackColor = false;
            this.btnAdministrators.Click += new System.EventHandler(this.btnAdministrators_Click);
            // 
            // btnDistributors
            // 
            this.btnDistributors.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDistributors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDistributors.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDistributors.ForeColor = System.Drawing.Color.White;
            this.btnDistributors.Location = new System.Drawing.Point(0, 250);
            this.btnDistributors.Name = "btnDistributors";
            this.btnDistributors.Size = new System.Drawing.Size(200, 50);
            this.btnDistributors.TabIndex = 5;
            this.btnDistributors.Text = "Distributors";
            this.btnDistributors.UseVisualStyleBackColor = false;
            this.btnDistributors.Click += new System.EventHandler(this.btnDistributors_Click);
            // 
            // btnCustomers
            // 
            this.btnCustomers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCustomers.ForeColor = System.Drawing.Color.White;
            this.btnCustomers.Location = new System.Drawing.Point(0, 200);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(200, 50);
            this.btnCustomers.TabIndex = 4;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.UseVisualStyleBackColor = false;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            // btnDistributorOrders
            // 
            this.btnDistributorOrders.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDistributorOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDistributorOrders.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDistributorOrders.ForeColor = System.Drawing.Color.White;
            this.btnDistributorOrders.Location = new System.Drawing.Point(0, 150);
            this.btnDistributorOrders.Name = "btnDistributorOrders";
            this.btnDistributorOrders.Size = new System.Drawing.Size(200, 50);
            this.btnDistributorOrders.TabIndex = 3;
            this.btnDistributorOrders.Text = "Distributor Orders";
            this.btnDistributorOrders.UseVisualStyleBackColor = false;
            this.btnDistributorOrders.Click += new System.EventHandler(this.btnDistributorOrders_Click);
            // 
            // btnDistributorQuotations
            // 
            this.btnDistributorQuotations.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDistributorQuotations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDistributorQuotations.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDistributorQuotations.ForeColor = System.Drawing.Color.White;
            this.btnDistributorQuotations.Location = new System.Drawing.Point(0, 100);
            this.btnDistributorQuotations.Name = "btnDistributorQuotations";
            this.btnDistributorQuotations.Size = new System.Drawing.Size(200, 50);
            this.btnDistributorQuotations.TabIndex = 2;
            this.btnDistributorQuotations.Text = "Distributor Quotations";
            this.btnDistributorQuotations.UseVisualStyleBackColor = false;
            this.btnDistributorQuotations.Click += new System.EventHandler(this.btnDistributorQuotations_Click);
            // 
            // btnCustomerOrders
            // 
            this.btnCustomerOrders.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCustomerOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomerOrders.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCustomerOrders.ForeColor = System.Drawing.Color.White;
            this.btnCustomerOrders.Location = new System.Drawing.Point(0, 50);
            this.btnCustomerOrders.Name = "btnCustomerOrders";
            this.btnCustomerOrders.Size = new System.Drawing.Size(200, 50);
            this.btnCustomerOrders.TabIndex = 1;
            this.btnCustomerOrders.Text = "Customer Orders";
            this.btnCustomerOrders.UseVisualStyleBackColor = false;
            this.btnCustomerOrders.Click += new System.EventHandler(this.btnCustomerOrders_Click);
            // 
            // btnProductManagement
            // 
            this.btnProductManagement.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnProductManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductManagement.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnProductManagement.ForeColor = System.Drawing.Color.White;
            this.btnProductManagement.Location = new System.Drawing.Point(0, 0);
            this.btnProductManagement.Name = "btnProductManagement";
            this.btnProductManagement.Size = new System.Drawing.Size(200, 50);
            this.btnProductManagement.TabIndex = 0;
            this.btnProductManagement.Text = "Product Management";
            this.btnProductManagement.UseVisualStyleBackColor = false;
            this.btnProductManagement.Click += new System.EventHandler(this.btnProductManagement_Click);
            // 
            // panelTopBar
            // 
            this.panelTopBar.BackColor = System.Drawing.Color.White;
            this.panelTopBar.Controls.Add(this.lblAppName);
            this.panelTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopBar.Location = new System.Drawing.Point(200, 0);
            this.panelTopBar.Name = "panelTopBar";
            this.panelTopBar.Size = new System.Drawing.Size(864, 60);
            this.panelTopBar.TabIndex = 1;
            // 
            // lblAppName
            // 
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.Black;
            this.lblAppName.Location = new System.Drawing.Point(20, 15);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(400, 30);
            this.lblAppName.TabIndex = 0;
            this.lblAppName.Text = "Gadget Hub - Admin Dashboard";
            // 
            // panelContent
            // 
            this.panelContent.BackgroundImage = global::GadgetHub_WinForms_Admin_Panel.Properties.Resources.welcome;
            this.panelContent.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelContent.Location = new System.Drawing.Point(206, 66);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(846, 479);
            this.panelContent.TabIndex = 2;
            // 
            // MainDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1064, 557);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelTopBar);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "MainDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gadget Hub - Admin Dashboard";
            this.panelSidebar.ResumeLayout(false);
            this.panelTopBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelContent;
    }
}
