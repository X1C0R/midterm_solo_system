namespace restaurant_ordering_system
{
    partial class login_form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(login_form));
            this.top_navigation = new System.Windows.Forms.TableLayoutPanel();
            this.login_table = new System.Windows.Forms.TableLayoutPanel();
            this.checkPass = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.pass_input_panel = new System.Windows.Forms.Panel();
            this.pass_input = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.login_label = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.new_user_text = new System.Windows.Forms.Label();
            this.register_btn = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.input_design_panel = new System.Windows.Forms.Panel();
            this.email_input = new System.Windows.Forms.TextBox();
            this.email_label = new System.Windows.Forms.Label();
            this.loginBtn = new restaurant_ordering_system.CustomButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.backBtn = new restaurant_ordering_system.CustomButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.top_navigation.SuspendLayout();
            this.login_table.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.pass_input_panel.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.input_design_panel.SuspendLayout();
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
            this.top_navigation.TabIndex = 0;
            this.top_navigation.Paint += new System.Windows.Forms.PaintEventHandler(this.top_navigation_Paint);
            // 
            // login_table
            // 
            this.login_table.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.login_table.BackColor = System.Drawing.Color.Transparent;
            this.login_table.ColumnCount = 1;
            this.login_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.login_table.Controls.Add(this.checkPass, 0, 4);
            this.login_table.Controls.Add(this.tableLayoutPanel3, 0, 3);
            this.login_table.Controls.Add(this.login_label, 0, 0);
            this.login_table.Controls.Add(this.tableLayoutPanel1, 0, 1);
            this.login_table.Controls.Add(this.tableLayoutPanel2, 0, 2);
            this.login_table.Controls.Add(this.loginBtn, 0, 5);
            this.login_table.Location = new System.Drawing.Point(287, 98);
            this.login_table.Margin = new System.Windows.Forms.Padding(100, 3, 100, 3);
            this.login_table.Name = "login_table";
            this.login_table.RowCount = 6;
            this.login_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.login_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.login_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 57F));
            this.login_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.login_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.login_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.login_table.Size = new System.Drawing.Size(424, 356);
            this.login_table.TabIndex = 1;
            this.login_table.Paint += new System.Windows.Forms.PaintEventHandler(this.login_table_Paint);
            // 
            // checkPass
            // 
            this.checkPass.AutoSize = true;
            this.checkPass.Font = new System.Drawing.Font("Lucida Sans", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkPass.Location = new System.Drawing.Point(120, 208);
            this.checkPass.Margin = new System.Windows.Forms.Padding(120, 10, 3, 3);
            this.checkPass.Name = "checkPass";
            this.checkPass.Size = new System.Drawing.Size(106, 16);
            this.checkPass.TabIndex = 5;
            this.checkPass.Text = "See Password";
            this.checkPass.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.03349F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72.96651F));
            this.tableLayoutPanel3.Controls.Add(this.pass_input_panel, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 143);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(418, 52);
            this.tableLayoutPanel3.TabIndex = 3;
            // 
            // pass_input_panel
            // 
            this.pass_input_panel.BackColor = System.Drawing.Color.LightGray;
            this.pass_input_panel.Controls.Add(this.pass_input);
            this.pass_input_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pass_input_panel.Location = new System.Drawing.Point(115, 3);
            this.pass_input_panel.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.pass_input_panel.Name = "pass_input_panel";
            this.pass_input_panel.Padding = new System.Windows.Forms.Padding(5, 15, 0, 0);
            this.pass_input_panel.Size = new System.Drawing.Size(293, 46);
            this.pass_input_panel.TabIndex = 2;
            this.pass_input_panel.Paint += new System.Windows.Forms.PaintEventHandler(this.pass_input_panel_Paint);
            // 
            // pass_input
            // 
            this.pass_input.BackColor = System.Drawing.Color.LightGray;
            this.pass_input.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pass_input.Dock = System.Windows.Forms.DockStyle.Top;
            this.pass_input.Font = new System.Drawing.Font("Lucida Sans", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pass_input.ForeColor = System.Drawing.Color.DimGray;
            this.pass_input.Location = new System.Drawing.Point(5, 15);
            this.pass_input.Margin = new System.Windows.Forms.Padding(3, 20, 3, 10);
            this.pass_input.Name = "pass_input";
            this.pass_input.Size = new System.Drawing.Size(288, 18);
            this.pass_input.TabIndex = 1;
            this.pass_input.TextChanged += new System.EventHandler(this.pass_input_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Lucida Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label1.Size = new System.Drawing.Size(106, 52);
            this.label1.TabIndex = 0;
            this.label1.Text = "Password:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // login_label
            // 
            this.login_label.AutoSize = true;
            this.login_label.BackColor = System.Drawing.Color.Transparent;
            this.login_label.Dock = System.Windows.Forms.DockStyle.Fill;
            this.login_label.Font = new System.Drawing.Font("Modern No. 20", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login_label.Location = new System.Drawing.Point(3, 0);
            this.login_label.Name = "login_label";
            this.login_label.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.login_label.Size = new System.Drawing.Size(418, 56);
            this.login_label.TabIndex = 0;
            this.login_label.Text = "Login to Shakey\'s";
            this.login_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.93301F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54.06699F));
            this.tableLayoutPanel1.Controls.Add(this.new_user_text, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.register_btn, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 59);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(418, 21);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // new_user_text
            // 
            this.new_user_text.AutoSize = true;
            this.new_user_text.BackColor = System.Drawing.Color.Transparent;
            this.new_user_text.Dock = System.Windows.Forms.DockStyle.Fill;
            this.new_user_text.Font = new System.Drawing.Font("Lucida Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.new_user_text.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.new_user_text.Location = new System.Drawing.Point(3, 0);
            this.new_user_text.Name = "new_user_text";
            this.new_user_text.Size = new System.Drawing.Size(185, 21);
            this.new_user_text.TabIndex = 0;
            this.new_user_text.Text = "New user?";
            this.new_user_text.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // register_btn
            // 
            this.register_btn.AutoSize = true;
            this.register_btn.BackColor = System.Drawing.Color.Transparent;
            this.register_btn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.register_btn.Font = new System.Drawing.Font("Lucida Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.register_btn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.register_btn.Location = new System.Drawing.Point(194, 0);
            this.register_btn.Name = "register_btn";
            this.register_btn.Size = new System.Drawing.Size(221, 21);
            this.register_btn.TabIndex = 1;
            this.register_btn.Text = "Create an account";
            this.register_btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.register_btn.Click += new System.EventHandler(this.register_btn_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.03349F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72.96651F));
            this.tableLayoutPanel2.Controls.Add(this.input_design_panel, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.email_label, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 86);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 51F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(418, 51);
            this.tableLayoutPanel2.TabIndex = 2;
            // 
            // input_design_panel
            // 
            this.input_design_panel.BackColor = System.Drawing.Color.LightGray;
            this.input_design_panel.Controls.Add(this.email_input);
            this.input_design_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.input_design_panel.Location = new System.Drawing.Point(115, 3);
            this.input_design_panel.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.input_design_panel.Name = "input_design_panel";
            this.input_design_panel.Padding = new System.Windows.Forms.Padding(5, 15, 0, 0);
            this.input_design_panel.Size = new System.Drawing.Size(293, 45);
            this.input_design_panel.TabIndex = 2;
            this.input_design_panel.Paint += new System.Windows.Forms.PaintEventHandler(this.input_design_panel_Paint);
            // 
            // email_input
            // 
            this.email_input.BackColor = System.Drawing.Color.LightGray;
            this.email_input.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.email_input.Dock = System.Windows.Forms.DockStyle.Top;
            this.email_input.Font = new System.Drawing.Font("Lucida Sans", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_input.ForeColor = System.Drawing.Color.DimGray;
            this.email_input.Location = new System.Drawing.Point(5, 15);
            this.email_input.Margin = new System.Windows.Forms.Padding(3, 20, 3, 10);
            this.email_input.Name = "email_input";
            this.email_input.Size = new System.Drawing.Size(288, 18);
            this.email_input.TabIndex = 1;
            this.email_input.TextChanged += new System.EventHandler(this.email_input_TextChanged);
            // 
            // email_label
            // 
            this.email_label.AutoSize = true;
            this.email_label.BackColor = System.Drawing.Color.Transparent;
            this.email_label.Dock = System.Windows.Forms.DockStyle.Fill;
            this.email_label.Font = new System.Drawing.Font("Lucida Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_label.Location = new System.Drawing.Point(3, 0);
            this.email_label.Name = "email_label";
            this.email_label.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.email_label.Size = new System.Drawing.Size(106, 51);
            this.email_label.TabIndex = 0;
            this.email_label.Text = "Email:";
            this.email_label.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // loginBtn
            // 
            this.loginBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.loginBtn.CustomImage = null;
            this.loginBtn.FlatAppearance.BorderSize = 0;
            this.loginBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginBtn.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginBtn.ForeColor = System.Drawing.Color.White;
            this.loginBtn.ImageHeight = 100;
            this.loginBtn.ImageWidth = 100;
            this.loginBtn.ImageX = 5;
            this.loginBtn.ImageY = 5;
            this.loginBtn.Location = new System.Drawing.Point(145, 276);
            this.loginBtn.Margin = new System.Windows.Forms.Padding(145, 40, 3, 3);
            this.loginBtn.Name = "loginBtn";
            this.loginBtn.Size = new System.Drawing.Size(134, 36);
            this.loginBtn.TabIndex = 6;
            this.loginBtn.Text = "Login";
            this.loginBtn.UseVisualStyleBackColor = false;
            this.loginBtn.Click += new System.EventHandler(this.loginBtn_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(80)))), ((int)(((byte)(71)))));
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 584);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(980, 68);
            this.panel1.TabIndex = 2;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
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
            this.backBtn.MouseClick += new System.Windows.Forms.MouseEventHandler(this.backBtn_MouseClick);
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
            // login_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(980, 652);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.login_table);
            this.Controls.Add(this.top_navigation);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "login_form";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.top_navigation.ResumeLayout(false);
            this.login_table.ResumeLayout(false);
            this.login_table.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.pass_input_panel.ResumeLayout(false);
            this.pass_input_panel.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.input_design_panel.ResumeLayout(false);
            this.input_design_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel top_navigation;
        //private CustomButton button1;
        private CustomButton backBtn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TableLayoutPanel login_table;
        private System.Windows.Forms.Label login_label;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label new_user_text;
        private System.Windows.Forms.Label register_btn;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label email_label;
        private System.Windows.Forms.TextBox email_input;
        private System.Windows.Forms.Panel input_design_panel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Panel pass_input_panel;
        private System.Windows.Forms.TextBox pass_input;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkPass;
        private CustomButton loginBtn;
        private System.Windows.Forms.Panel panel1;
    }
}