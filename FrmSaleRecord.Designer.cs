namespace ClothingShop
{
    partial class FrmSaleRecord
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
            this.dgvViewSales = new System.Windows.Forms.DataGridView();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewSales)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvViewSales
            // 
            this.dgvViewSales.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvViewSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvViewSales.Location = new System.Drawing.Point(12, 106);
            this.dgvViewSales.Name = "dgvViewSales";
            this.dgvViewSales.ReadOnly = true;
            this.dgvViewSales.RowHeadersWidth = 62;
            this.dgvViewSales.RowTemplate.Height = 28;
            this.dgvViewSales.Size = new System.Drawing.Size(547, 562);
            this.dgvViewSales.TabIndex = 0;
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRevenue.Location = new System.Drawing.Point(174, 47);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(190, 29);
            this.lblTotalRevenue.TabIndex = 1;
            this.lblTotalRevenue.Text = "lblTotalRevenue";
            // 
            // FrmSaleRecord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(576, 680);
            this.Controls.Add(this.lblTotalRevenue);
            this.Controls.Add(this.dgvViewSales);
            this.KeyPreview = true;
            this.Name = "FrmSaleRecord";
            this.Text = "Sales Record";
            this.Load += new System.EventHandler(this.FrmSaleRecord_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmSaleRecord_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewSales)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvViewSales;
        private System.Windows.Forms.Label lblTotalRevenue;
    }
}