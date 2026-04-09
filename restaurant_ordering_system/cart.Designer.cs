namespace restaurant_ordering_system
{
    partial class cart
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cart));
            this.top_navigation = new System.Windows.Forms.TableLayoutPanel();
            this.backBtn = new restaurant_ordering_system.CustomButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.orderTable = new System.Windows.Forms.TableLayoutPanel();
            this.top_navigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // top_navigation
            // 
            this.top_navigation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.top_navigation.ColumnCount = 2;
            this.top_navigation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.top_navigation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.top_navigation.Controls.Add(this.backBtn, 0, 0);
            this.top_navigation.Controls.Add(this.pictureBox1, 1, 0);
            this.top_navigation.Dock = System.Windows.Forms.DockStyle.Top;
            this.top_navigation.Location = new System.Drawing.Point(0, 0);
            this.top_navigation.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.top_navigation.Name = "top_navigation";
            this.top_navigation.RowCount = 1;
            this.top_navigation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.top_navigation.Size = new System.Drawing.Size(980, 47);
            this.top_navigation.TabIndex = 4;
            this.top_navigation.Paint += new System.Windows.Forms.PaintEventHandler(this.top_navigation_Paint);
            // 
            // backBtn
            // 
            this.backBtn.CustomImage = ((System.Drawing.Image)(resources.GetObject("backBtn.CustomImage")));
            this.backBtn.FlatAppearance.BorderSize = 0;
            this.backBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.backBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.backBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backBtn.Font = new System.Drawing.Font("Modern No. 20", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backBtn.ForeColor = System.Drawing.Color.White;
            this.backBtn.ImageHeight = 40;
            this.backBtn.ImageWidth = 50;
            this.backBtn.ImageX = 5;
            this.backBtn.ImageY = 0;
            this.backBtn.Location = new System.Drawing.Point(4, 3);
            this.backBtn.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(401, 41);
            this.backBtn.TabIndex = 0;
            this.backBtn.Text = "Back to Dashboard";
            this.backBtn.UseVisualStyleBackColor = true;
            this.backBtn.Click += new System.EventHandler(this.backBtn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.pictureBox1.Location = new System.Drawing.Point(873, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(104, 41);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(80)))), ((int)(((byte)(71)))));
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 584);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(980, 68);
            this.panel1.TabIndex = 5;
            // 
            // orderTable
            // 
            this.orderTable.ColumnCount = 2;
            this.orderTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.orderTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.orderTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.orderTable.Font = new System.Drawing.Font("Lucida Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderTable.Location = new System.Drawing.Point(0, 47);
            this.orderTable.Name = "orderTable";
            this.orderTable.Padding = new System.Windows.Forms.Padding(5);
            this.orderTable.RowCount = 2;
            this.orderTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.orderTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.orderTable.Size = new System.Drawing.Size(980, 537);
            this.orderTable.TabIndex = 6;
            this.orderTable.Paint += new System.Windows.Forms.PaintEventHandler(this.orderTable_Paint);
            // 
            // cart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 652);
            this.Controls.Add(this.orderTable);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.top_navigation);
            this.Name = "cart";
            this.Text = "cart";
            this.Load += new System.EventHandler(this.cart_Load);
            this.top_navigation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel top_navigation;
        private CustomButton backBtn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel orderTable;
    }
}