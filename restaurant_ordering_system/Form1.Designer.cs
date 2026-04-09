namespace restaurant_ordering_system
{
    partial class Form1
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
            this.body = new System.Windows.Forms.Panel();
            this.left_nav = new System.Windows.Forms.TableLayoutPanel();
            this.menu_container = new System.Windows.Forms.TableLayoutPanel();
            this.menu_logo = new System.Windows.Forms.PictureBox();
            this.menu_btn = new System.Windows.Forms.Button();
            this.left_title = new System.Windows.Forms.Label();
            this.cart_table = new System.Windows.Forms.TableLayoutPanel();
            this.cart_logo = new System.Windows.Forms.PictureBox();
            this.Cart_btn = new System.Windows.Forms.Button();
            this.login_panel = new System.Windows.Forms.TableLayoutPanel();
            this.login_logo = new System.Windows.Forms.PictureBox();
            this.login_btn = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.left_body = new System.Windows.Forms.FlowLayoutPanel();
            this.top_nav = new System.Windows.Forms.FlowLayoutPanel();
            this.right_title = new System.Windows.Forms.TableLayoutPanel();
            this.welcome = new System.Windows.Forms.Label();
            this.top_table_nav = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tags_table = new System.Windows.Forms.TableLayoutPanel();
            this.tag = new System.Windows.Forms.Label();
            this.view_btn = new System.Windows.Forms.Button();
            this.meal_table = new System.Windows.Forms.TableLayoutPanel();
            this.seafood_table = new System.Windows.Forms.TableLayoutPanel();
            this.seafood_img = new System.Windows.Forms.PictureBox();
            this.seafood_info = new System.Windows.Forms.TableLayoutPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.price_order_table = new System.Windows.Forms.TableLayoutPanel();
            this.seafood_price = new System.Windows.Forms.Label();
            this.lasagna_table = new System.Windows.Forms.TableLayoutPanel();
            this.lasagna_picture = new System.Windows.Forms.PictureBox();
            this.lagna_info_table = new System.Windows.Forms.TableLayoutPanel();
            this.Lasagna_order = new System.Windows.Forms.TableLayoutPanel();
            this.lasagna_price = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.carb_table = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.carb_info_table = new System.Windows.Forms.TableLayoutPanel();
            this.carbonara_order = new System.Windows.Forms.TableLayoutPanel();
            this.carbonara_price = new System.Windows.Forms.Label();
            this.carb_name = new System.Windows.Forms.Label();
            this.Carbs_info = new System.Windows.Forms.Label();
            this.pfp_btn = new restaurant_ordering_system.CustomButton();
            this.noti_panel = new restaurant_ordering_system.CirclePanel();
            this.bell_icon = new System.Windows.Forms.PictureBox();
            this.searchPanel = new restaurant_ordering_system.CirclePanel();
            this.searchIcon = new System.Windows.Forms.PictureBox();
            this.pizza_btn = new restaurant_ordering_system.CustomButton();
            this.meals_btn = new restaurant_ordering_system.CustomButton();
            this.order_btn = new restaurant_ordering_system.CustomButton();
            this.lasagna_order_btn = new restaurant_ordering_system.CustomButton();
            this.carbonara_order_btn = new restaurant_ordering_system.CustomButton();
            this.body.SuspendLayout();
            this.left_nav.SuspendLayout();
            this.menu_container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.menu_logo)).BeginInit();
            this.cart_table.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cart_logo)).BeginInit();
            this.login_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.login_logo)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.left_body.SuspendLayout();
            this.top_nav.SuspendLayout();
            this.right_title.SuspendLayout();
            this.top_table_nav.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tags_table.SuspendLayout();
            this.meal_table.SuspendLayout();
            this.seafood_table.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.seafood_img)).BeginInit();
            this.seafood_info.SuspendLayout();
            this.price_order_table.SuspendLayout();
            this.lasagna_table.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lasagna_picture)).BeginInit();
            this.lagna_info_table.SuspendLayout();
            this.Lasagna_order.SuspendLayout();
            this.carb_table.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.carb_info_table.SuspendLayout();
            this.carbonara_order.SuspendLayout();
            this.noti_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bell_icon)).BeginInit();
            this.searchPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.searchIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // body
            // 
            this.body.BackColor = System.Drawing.Color.WhiteSmoke;
            this.body.Controls.Add(this.left_nav);
            this.body.Controls.Add(this.left_body);
            this.body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.body.Location = new System.Drawing.Point(0, 0);
            this.body.Name = "body";
            this.body.Size = new System.Drawing.Size(980, 652);
            this.body.TabIndex = 0;
            this.body.Paint += new System.Windows.Forms.PaintEventHandler(this.body_Paint);
            // 
            // left_nav
            // 
            this.left_nav.BackColor = System.Drawing.Color.WhiteSmoke;
            this.left_nav.ColumnCount = 1;
            this.left_nav.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.left_nav.Controls.Add(this.menu_container, 0, 1);
            this.left_nav.Controls.Add(this.left_title, 0, 0);
            this.left_nav.Controls.Add(this.cart_table, 0, 2);
            this.left_nav.Controls.Add(this.login_panel, 0, 3);
            this.left_nav.Controls.Add(this.tableLayoutPanel1, 0, 5);
            this.left_nav.Dock = System.Windows.Forms.DockStyle.Left;
            this.left_nav.Location = new System.Drawing.Point(0, 0);
            this.left_nav.Margin = new System.Windows.Forms.Padding(0);
            this.left_nav.Name = "left_nav";
            this.left_nav.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.left_nav.RowCount = 6;
            this.left_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.left_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.left_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.left_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.left_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.left_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.left_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.left_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.left_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.left_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.left_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.left_nav.Size = new System.Drawing.Size(200, 652);
            this.left_nav.TabIndex = 1;
            this.left_nav.Paint += new System.Windows.Forms.PaintEventHandler(this.left_nav_Paint_1);
            // 
            // menu_container
            // 
            this.menu_container.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.menu_container.ColumnCount = 2;
            this.menu_container.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.02062F));
            this.menu_container.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.97938F));
            this.menu_container.Controls.Add(this.menu_logo, 0, 0);
            this.menu_container.Controls.Add(this.menu_btn, 1, 0);
            this.menu_container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menu_container.Location = new System.Drawing.Point(10, 80);
            this.menu_container.Margin = new System.Windows.Forms.Padding(0);
            this.menu_container.Name = "menu_container";
            this.menu_container.RowCount = 1;
            this.menu_container.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.menu_container.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.menu_container.Size = new System.Drawing.Size(180, 40);
            this.menu_container.TabIndex = 2;
            this.menu_container.Paint += new System.Windows.Forms.PaintEventHandler(this.menu_container_Paint);
            // 
            // menu_logo
            // 
            this.menu_logo.Dock = System.Windows.Forms.DockStyle.Left;
            this.menu_logo.Image = global::restaurant_ordering_system.Properties.Resources.white_utensils;
            this.menu_logo.Location = new System.Drawing.Point(35, 0);
            this.menu_logo.Margin = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.menu_logo.Name = "menu_logo";
            this.menu_logo.Padding = new System.Windows.Forms.Padding(100);
            this.menu_logo.Size = new System.Drawing.Size(26, 40);
            this.menu_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.menu_logo.TabIndex = 0;
            this.menu_logo.TabStop = false;
            this.menu_logo.Click += new System.EventHandler(this.menu_logo_Click);
            // 
            // menu_btn
            // 
            this.menu_btn.BackColor = System.Drawing.Color.Transparent;
            this.menu_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.menu_btn.Dock = System.Windows.Forms.DockStyle.Left;
            this.menu_btn.FlatAppearance.BorderSize = 0;
            this.menu_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.menu_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.menu_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menu_btn.Font = new System.Drawing.Font("Lucida Sans", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menu_btn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.menu_btn.Location = new System.Drawing.Point(63, 0);
            this.menu_btn.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.menu_btn.Name = "menu_btn";
            this.menu_btn.Size = new System.Drawing.Size(117, 40);
            this.menu_btn.TabIndex = 1;
            this.menu_btn.Text = "Menu\'s";
            this.menu_btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menu_btn.UseVisualStyleBackColor = false;
            this.menu_btn.Click += new System.EventHandler(this.menu_btn_Click);
            // 
            // left_title
            // 
            this.left_title.AutoSize = true;
            this.left_title.BackColor = System.Drawing.Color.Transparent;
            this.left_title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.left_title.Font = new System.Drawing.Font("Modern No. 20", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.left_title.ForeColor = System.Drawing.Color.Firebrick;
            this.left_title.Location = new System.Drawing.Point(13, 0);
            this.left_title.Name = "left_title";
            this.left_title.Padding = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.left_title.Size = new System.Drawing.Size(174, 80);
            this.left_title.TabIndex = 0;
            this.left_title.Text = "Shakey\'s";
            this.left_title.Click += new System.EventHandler(this.left_title_Click);
            // 
            // cart_table
            // 
            this.cart_table.BackColor = System.Drawing.Color.Transparent;
            this.cart_table.ColumnCount = 2;
            this.cart_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.53608F));
            this.cart_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.46392F));
            this.cart_table.Controls.Add(this.cart_logo, 0, 0);
            this.cart_table.Controls.Add(this.Cart_btn, 1, 0);
            this.cart_table.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cart_table.Location = new System.Drawing.Point(10, 125);
            this.cart_table.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.cart_table.Name = "cart_table";
            this.cart_table.RowCount = 1;
            this.cart_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.cart_table.Size = new System.Drawing.Size(180, 35);
            this.cart_table.TabIndex = 3;
            this.cart_table.Paint += new System.Windows.Forms.PaintEventHandler(this.cart_table_Paint);
            this.cart_table.MouseEnter += new System.EventHandler(this.cart_table_MouseEnter);
            this.cart_table.MouseLeave += new System.EventHandler(this.cart_table_MouseLeave);
            // 
            // cart_logo
            // 
            this.cart_logo.Dock = System.Windows.Forms.DockStyle.Left;
            this.cart_logo.Image = global::restaurant_ordering_system.Properties.Resources.gray_cart;
            this.cart_logo.Location = new System.Drawing.Point(33, 0);
            this.cart_logo.Margin = new System.Windows.Forms.Padding(33, 0, 0, 0);
            this.cart_logo.Name = "cart_logo";
            this.cart_logo.Padding = new System.Windows.Forms.Padding(100);
            this.cart_logo.Size = new System.Drawing.Size(25, 35);
            this.cart_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.cart_logo.TabIndex = 0;
            this.cart_logo.TabStop = false;
            this.cart_logo.MouseEnter += new System.EventHandler(this.cart_logo_MouseEnter);
            this.cart_logo.MouseLeave += new System.EventHandler(this.cart_logo_MouseLeave);
            // 
            // Cart_btn
            // 
            this.Cart_btn.BackColor = System.Drawing.Color.Transparent;
            this.Cart_btn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Cart_btn.FlatAppearance.BorderSize = 0;
            this.Cart_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.Cart_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.Cart_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Cart_btn.Font = new System.Drawing.Font("Lucida Sans", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cart_btn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.Cart_btn.Location = new System.Drawing.Point(62, 0);
            this.Cart_btn.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.Cart_btn.Name = "Cart_btn";
            this.Cart_btn.Size = new System.Drawing.Size(108, 35);
            this.Cart_btn.TabIndex = 1;
            this.Cart_btn.Text = "Cart";
            this.Cart_btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Cart_btn.UseVisualStyleBackColor = false;
            this.Cart_btn.Click += new System.EventHandler(this.Cart_btn_Click);
            this.Cart_btn.MouseEnter += new System.EventHandler(this.Cart_btn_MouseEnter);
            this.Cart_btn.MouseLeave += new System.EventHandler(this.Cart_btn_MouseLeave);
            // 
            // login_panel
            // 
            this.login_panel.BackColor = System.Drawing.Color.Transparent;
            this.login_panel.ColumnCount = 2;
            this.login_panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.75862F));
            this.login_panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67.24138F));
            this.login_panel.Controls.Add(this.login_logo, 0, 0);
            this.login_panel.Controls.Add(this.login_btn, 1, 0);
            this.login_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.login_panel.Location = new System.Drawing.Point(10, 165);
            this.login_panel.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.login_panel.Name = "login_panel";
            this.login_panel.RowCount = 1;
            this.login_panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.login_panel.Size = new System.Drawing.Size(180, 35);
            this.login_panel.TabIndex = 4;
            this.login_panel.Paint += new System.Windows.Forms.PaintEventHandler(this.login_panel_Paint);
            this.login_panel.MouseEnter += new System.EventHandler(this.login_panel_MouseEnter);
            this.login_panel.MouseLeave += new System.EventHandler(this.login_panel_MouseLeave);
            // 
            // login_logo
            // 
            this.login_logo.BackColor = System.Drawing.Color.Transparent;
            this.login_logo.Dock = System.Windows.Forms.DockStyle.Left;
            this.login_logo.Image = global::restaurant_ordering_system.Properties.Resources.gray_person;
            this.login_logo.Location = new System.Drawing.Point(32, 0);
            this.login_logo.Margin = new System.Windows.Forms.Padding(32, 0, 0, 0);
            this.login_logo.Name = "login_logo";
            this.login_logo.Size = new System.Drawing.Size(26, 35);
            this.login_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.login_logo.TabIndex = 0;
            this.login_logo.TabStop = false;
            this.login_logo.MouseEnter += new System.EventHandler(this.login_logo_MouseEnter);
            this.login_logo.MouseLeave += new System.EventHandler(this.login_logo_MouseLeave);
            // 
            // login_btn
            // 
            this.login_btn.Dock = System.Windows.Forms.DockStyle.Left;
            this.login_btn.FlatAppearance.BorderSize = 0;
            this.login_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.login_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.login_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.login_btn.Font = new System.Drawing.Font("Lucida Sans", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login_btn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.login_btn.Location = new System.Drawing.Point(61, 0);
            this.login_btn.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.login_btn.Name = "login_btn";
            this.login_btn.Size = new System.Drawing.Size(114, 35);
            this.login_btn.TabIndex = 1;
            this.login_btn.Text = "Login";
            this.login_btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.login_btn.UseVisualStyleBackColor = true;
            this.login_btn.Click += new System.EventHandler(this.login_btn_Click);
            this.login_btn.MouseEnter += new System.EventHandler(this.login_btn_MouseEnter);
            this.login_btn.MouseLeave += new System.EventHandler(this.login_btn_MouseLeave);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.pfp_btn, 0, 2);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(13, 243);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(174, 304);
            this.tableLayoutPanel1.TabIndex = 6;
            // 
            // left_body
            // 
            this.left_body.BackColor = System.Drawing.Color.WhiteSmoke;
            this.left_body.Controls.Add(this.top_nav);
            this.left_body.Controls.Add(this.tableLayoutPanel2);
            this.left_body.Controls.Add(this.tags_table);
            this.left_body.Controls.Add(this.meal_table);
            this.left_body.Dock = System.Windows.Forms.DockStyle.Right;
            this.left_body.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.left_body.ForeColor = System.Drawing.Color.White;
            this.left_body.Location = new System.Drawing.Point(200, 0);
            this.left_body.Margin = new System.Windows.Forms.Padding(0);
            this.left_body.Name = "left_body";
            this.left_body.Size = new System.Drawing.Size(780, 652);
            this.left_body.TabIndex = 0;
            this.left_body.Paint += new System.Windows.Forms.PaintEventHandler(this.left_body_Paint);
            // 
            // top_nav
            // 
            this.top_nav.BackColor = System.Drawing.Color.White;
            this.top_nav.Controls.Add(this.right_title);
            this.top_nav.Controls.Add(this.top_table_nav);
            this.top_nav.Dock = System.Windows.Forms.DockStyle.Top;
            this.top_nav.Location = new System.Drawing.Point(0, 0);
            this.top_nav.Margin = new System.Windows.Forms.Padding(0);
            this.top_nav.Name = "top_nav";
            this.top_nav.Size = new System.Drawing.Size(779, 83);
            this.top_nav.TabIndex = 0;
            this.top_nav.Paint += new System.Windows.Forms.PaintEventHandler(this.top_nav_Paint);
            // 
            // right_title
            // 
            this.right_title.BackColor = System.Drawing.Color.Transparent;
            this.right_title.ColumnCount = 1;
            this.right_title.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.right_title.Controls.Add(this.welcome, 0, 0);
            this.right_title.Location = new System.Drawing.Point(0, 0);
            this.right_title.Margin = new System.Windows.Forms.Padding(0);
            this.right_title.Name = "right_title";
            this.right_title.RowCount = 2;
            this.right_title.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.right_title.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.right_title.Size = new System.Drawing.Size(283, 80);
            this.right_title.TabIndex = 1;
            // 
            // welcome
            // 
            this.welcome.AutoSize = true;
            this.welcome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.welcome.Font = new System.Drawing.Font("Modern No. 20", 17.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcome.ForeColor = System.Drawing.Color.Black;
            this.welcome.Location = new System.Drawing.Point(0, 0);
            this.welcome.Margin = new System.Windows.Forms.Padding(0);
            this.welcome.Name = "welcome";
            this.welcome.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.welcome.Size = new System.Drawing.Size(283, 40);
            this.welcome.TabIndex = 0;
            this.welcome.Text = "\r\n";
            this.welcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.welcome.Click += new System.EventHandler(this.welcome_Click);
            // 
            // top_table_nav
            // 
            this.top_table_nav.ColumnCount = 2;
            this.top_table_nav.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.top_table_nav.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 63F));
            this.top_table_nav.Controls.Add(this.noti_panel, 1, 0);
            this.top_table_nav.Controls.Add(this.searchPanel, 0, 0);
            this.top_table_nav.Location = new System.Drawing.Point(283, 0);
            this.top_table_nav.Margin = new System.Windows.Forms.Padding(0);
            this.top_table_nav.Name = "top_table_nav";
            this.top_table_nav.RowCount = 1;
            this.top_table_nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.top_table_nav.Size = new System.Drawing.Size(496, 80);
            this.top_table_nav.TabIndex = 2;
            this.top_table_nav.Paint += new System.Windows.Forms.PaintEventHandler(this.top_table_nav_Paint);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 384F));
            this.tableLayoutPanel2.Controls.Add(this.pizza_btn, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.meals_btn, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 88);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(777, 61);
            this.tableLayoutPanel2.TabIndex = 1;
            this.tableLayoutPanel2.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel2_Paint);
            // 
            // tags_table
            // 
            this.tags_table.BackColor = System.Drawing.Color.Transparent;
            this.tags_table.ColumnCount = 2;
            this.tags_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tags_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tags_table.Controls.Add(this.tag, 0, 0);
            this.tags_table.Controls.Add(this.view_btn, 1, 0);
            this.tags_table.Dock = System.Windows.Forms.DockStyle.Top;
            this.tags_table.Location = new System.Drawing.Point(3, 152);
            this.tags_table.Name = "tags_table";
            this.tags_table.RowCount = 1;
            this.tags_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tags_table.Size = new System.Drawing.Size(774, 37);
            this.tags_table.TabIndex = 2;
            this.tags_table.Paint += new System.Windows.Forms.PaintEventHandler(this.tags_table_Paint);
            // 
            // tag
            // 
            this.tag.AutoSize = true;
            this.tag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tag.Font = new System.Drawing.Font("Modern No. 20", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.tag.Location = new System.Drawing.Point(3, 0);
            this.tag.Name = "tag";
            this.tag.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.tag.Size = new System.Drawing.Size(381, 37);
            this.tag.TabIndex = 0;
            this.tag.Text = "Popular Delights";
            this.tag.Click += new System.EventHandler(this.tag_Click);
            // 
            // view_btn
            // 
            this.view_btn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.view_btn.FlatAppearance.BorderSize = 0;
            this.view_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.view_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.view_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.view_btn.Font = new System.Drawing.Font("Modern No. 20", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.view_btn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.view_btn.Location = new System.Drawing.Point(680, 0);
            this.view_btn.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.view_btn.Name = "view_btn";
            this.view_btn.Size = new System.Drawing.Size(91, 31);
            this.view_btn.TabIndex = 1;
            this.view_btn.Text = "View All";
            this.view_btn.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.view_btn.UseVisualStyleBackColor = true;
            this.view_btn.Click += new System.EventHandler(this.view_btn_Click);
            // 
            // meal_table
            // 
            this.meal_table.ColumnCount = 1;
            this.meal_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.meal_table.Controls.Add(this.seafood_table, 0, 2);
            this.meal_table.Controls.Add(this.lasagna_table, 0, 1);
            this.meal_table.Controls.Add(this.carb_table, 0, 0);
            this.meal_table.Dock = System.Windows.Forms.DockStyle.Top;
            this.meal_table.Location = new System.Drawing.Point(3, 195);
            this.meal_table.Name = "meal_table";
            this.meal_table.RowCount = 3;
            this.meal_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.39682F));
            this.meal_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 49.60318F));
            this.meal_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 137F));
            this.meal_table.Size = new System.Drawing.Size(774, 431);
            this.meal_table.TabIndex = 3;
            this.meal_table.Paint += new System.Windows.Forms.PaintEventHandler(this.meal_table_Paint);
            // 
            // seafood_table
            // 
            this.seafood_table.BackColor = System.Drawing.Color.White;
            this.seafood_table.ColumnCount = 2;
            this.seafood_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.89583F));
            this.seafood_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.10416F));
            this.seafood_table.Controls.Add(this.seafood_img, 0, 0);
            this.seafood_table.Controls.Add(this.seafood_info, 1, 0);
            this.seafood_table.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seafood_table.ForeColor = System.Drawing.Color.Black;
            this.seafood_table.Location = new System.Drawing.Point(3, 296);
            this.seafood_table.Name = "seafood_table";
            this.seafood_table.RowCount = 1;
            this.seafood_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.seafood_table.Size = new System.Drawing.Size(768, 132);
            this.seafood_table.TabIndex = 2;
            this.seafood_table.Paint += new System.Windows.Forms.PaintEventHandler(this.seafood_table_Paint);
            // 
            // seafood_img
            // 
            this.seafood_img.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seafood_img.Image = global::restaurant_ordering_system.Properties.Resources.Seafood_Marinara;
            this.seafood_img.Location = new System.Drawing.Point(3, 3);
            this.seafood_img.Name = "seafood_img";
            this.seafood_img.Size = new System.Drawing.Size(262, 126);
            this.seafood_img.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.seafood_img.TabIndex = 0;
            this.seafood_img.TabStop = false;
            // 
            // seafood_info
            // 
            this.seafood_info.ColumnCount = 1;
            this.seafood_info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.seafood_info.Controls.Add(this.label4, 0, 0);
            this.seafood_info.Controls.Add(this.label5, 0, 1);
            this.seafood_info.Controls.Add(this.price_order_table, 0, 2);
            this.seafood_info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seafood_info.Location = new System.Drawing.Point(268, 0);
            this.seafood_info.Margin = new System.Windows.Forms.Padding(0);
            this.seafood_info.Name = "seafood_info";
            this.seafood_info.RowCount = 3;
            this.seafood_info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.9792F));
            this.seafood_info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 49.0208F));
            this.seafood_info.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.seafood_info.Size = new System.Drawing.Size(500, 132);
            this.seafood_info.TabIndex = 1;
            this.seafood_info.Paint += new System.Windows.Forms.PaintEventHandler(this.seafood_info_Paint);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(3, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.label4.Size = new System.Drawing.Size(494, 51);
            this.label4.TabIndex = 0;
            this.label4.Text = "Seafood Marinara";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(3, 51);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(493, 38);
            this.label5.TabIndex = 1;
            this.label5.Text = "Premium pasta in chunky marinara sauce with shrimp and scallops. Finish with a du" +
    "sting of parmesan cheese. Served with garlic bread.\r\n";
            // 
            // price_order_table
            // 
            this.price_order_table.ColumnCount = 2;
            this.price_order_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.20648F));
            this.price_order_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 82.79353F));
            this.price_order_table.Controls.Add(this.seafood_price, 0, 0);
            this.price_order_table.Controls.Add(this.order_btn, 1, 0);
            this.price_order_table.Dock = System.Windows.Forms.DockStyle.Fill;
            this.price_order_table.Location = new System.Drawing.Point(3, 104);
            this.price_order_table.Name = "price_order_table";
            this.price_order_table.RowCount = 1;
            this.price_order_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.price_order_table.Size = new System.Drawing.Size(494, 25);
            this.price_order_table.TabIndex = 2;
            this.price_order_table.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel3_Paint);
            // 
            // seafood_price
            // 
            this.seafood_price.AutoSize = true;
            this.seafood_price.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.seafood_price.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.seafood_price.Location = new System.Drawing.Point(3, 0);
            this.seafood_price.Margin = new System.Windows.Forms.Padding(3, 0, 3, 10);
            this.seafood_price.Name = "seafood_price";
            this.seafood_price.Size = new System.Drawing.Size(60, 15);
            this.seafood_price.TabIndex = 3;
            this.seafood_price.Text = "₱359.00";
            // 
            // lasagna_table
            // 
            this.lasagna_table.BackColor = System.Drawing.Color.White;
            this.lasagna_table.ColumnCount = 2;
            this.lasagna_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.89583F));
            this.lasagna_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.10416F));
            this.lasagna_table.Controls.Add(this.lasagna_picture, 0, 0);
            this.lasagna_table.Controls.Add(this.lagna_info_table, 1, 0);
            this.lasagna_table.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lasagna_table.ForeColor = System.Drawing.Color.Black;
            this.lasagna_table.Location = new System.Drawing.Point(3, 151);
            this.lasagna_table.Name = "lasagna_table";
            this.lasagna_table.RowCount = 1;
            this.lasagna_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.lasagna_table.Size = new System.Drawing.Size(768, 139);
            this.lasagna_table.TabIndex = 1;
            this.lasagna_table.Paint += new System.Windows.Forms.PaintEventHandler(this.lasagna_table_Paint);
            // 
            // lasagna_picture
            // 
            this.lasagna_picture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lasagna_picture.Image = global::restaurant_ordering_system.Properties.Resources.lasagna;
            this.lasagna_picture.Location = new System.Drawing.Point(3, 3);
            this.lasagna_picture.Name = "lasagna_picture";
            this.lasagna_picture.Size = new System.Drawing.Size(262, 133);
            this.lasagna_picture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.lasagna_picture.TabIndex = 0;
            this.lasagna_picture.TabStop = false;
            // 
            // lagna_info_table
            // 
            this.lagna_info_table.ColumnCount = 1;
            this.lagna_info_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.lagna_info_table.Controls.Add(this.Lasagna_order, 0, 2);
            this.lagna_info_table.Controls.Add(this.label2, 0, 0);
            this.lagna_info_table.Controls.Add(this.label3, 0, 1);
            this.lagna_info_table.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lagna_info_table.Location = new System.Drawing.Point(268, 0);
            this.lagna_info_table.Margin = new System.Windows.Forms.Padding(0);
            this.lagna_info_table.Name = "lagna_info_table";
            this.lagna_info_table.RowCount = 3;
            this.lagna_info_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.98F));
            this.lagna_info_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 49.02F));
            this.lagna_info_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.lagna_info_table.Size = new System.Drawing.Size(500, 139);
            this.lagna_info_table.TabIndex = 1;
            this.lagna_info_table.Paint += new System.Windows.Forms.PaintEventHandler(this.lagna_info_table_Paint);
            // 
            // Lasagna_order
            // 
            this.Lasagna_order.ColumnCount = 2;
            this.Lasagna_order.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.20648F));
            this.Lasagna_order.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 82.79353F));
            this.Lasagna_order.Controls.Add(this.lasagna_price, 0, 0);
            this.Lasagna_order.Controls.Add(this.lasagna_order_btn, 1, 0);
            this.Lasagna_order.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Lasagna_order.Location = new System.Drawing.Point(3, 111);
            this.Lasagna_order.Name = "Lasagna_order";
            this.Lasagna_order.RowCount = 1;
            this.Lasagna_order.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.Lasagna_order.Size = new System.Drawing.Size(494, 25);
            this.Lasagna_order.TabIndex = 3;
            // 
            // lasagna_price
            // 
            this.lasagna_price.AutoSize = true;
            this.lasagna_price.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lasagna_price.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.lasagna_price.Location = new System.Drawing.Point(3, 0);
            this.lasagna_price.Margin = new System.Windows.Forms.Padding(3, 0, 3, 10);
            this.lasagna_price.Name = "lasagna_price";
            this.lasagna_price.Size = new System.Drawing.Size(60, 15);
            this.lasagna_price.TabIndex = 3;
            this.lasagna_price.Text = "₱359.00";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.label2.Size = new System.Drawing.Size(494, 55);
            this.label2.TabIndex = 0;
            this.label2.Text = "Prima Lasagna";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(3, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(494, 38);
            this.label3.TabIndex = 1;
            this.label3.Text = "Premium lasagna with meat sauce, select spices and three cheeses: mozzarella, che" +
    "ddar and parmesan. Served with garlic bread.";
            // 
            // carb_table
            // 
            this.carb_table.BackColor = System.Drawing.Color.White;
            this.carb_table.ColumnCount = 2;
            this.carb_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.89583F));
            this.carb_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.10416F));
            this.carb_table.Controls.Add(this.pictureBox1, 0, 0);
            this.carb_table.Controls.Add(this.carb_info_table, 1, 0);
            this.carb_table.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carb_table.ForeColor = System.Drawing.Color.Black;
            this.carb_table.Location = new System.Drawing.Point(3, 3);
            this.carb_table.Name = "carb_table";
            this.carb_table.RowCount = 1;
            this.carb_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.carb_table.Size = new System.Drawing.Size(768, 142);
            this.carb_table.TabIndex = 0;
            this.carb_table.Paint += new System.Windows.Forms.PaintEventHandler(this.carb_table_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::restaurant_ordering_system.Properties.Resources.Carbonara;
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(262, 136);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // carb_info_table
            // 
            this.carb_info_table.ColumnCount = 1;
            this.carb_info_table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.carb_info_table.Controls.Add(this.carbonara_order, 0, 2);
            this.carb_info_table.Controls.Add(this.carb_name, 0, 0);
            this.carb_info_table.Controls.Add(this.Carbs_info, 0, 1);
            this.carb_info_table.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carb_info_table.Location = new System.Drawing.Point(268, 0);
            this.carb_info_table.Margin = new System.Windows.Forms.Padding(0);
            this.carb_info_table.Name = "carb_info_table";
            this.carb_info_table.RowCount = 3;
            this.carb_info_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 36.19048F));
            this.carb_info_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 63.80952F));
            this.carb_info_table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.carb_info_table.Size = new System.Drawing.Size(500, 142);
            this.carb_info_table.TabIndex = 1;
            this.carb_info_table.Paint += new System.Windows.Forms.PaintEventHandler(this.carb_info_table_Paint);
            // 
            // carbonara_order
            // 
            this.carbonara_order.ColumnCount = 2;
            this.carbonara_order.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.20648F));
            this.carbonara_order.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 82.79353F));
            this.carbonara_order.Controls.Add(this.carbonara_price, 0, 0);
            this.carbonara_order.Controls.Add(this.carbonara_order_btn, 1, 0);
            this.carbonara_order.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carbonara_order.Location = new System.Drawing.Point(3, 114);
            this.carbonara_order.Name = "carbonara_order";
            this.carbonara_order.RowCount = 1;
            this.carbonara_order.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.carbonara_order.Size = new System.Drawing.Size(494, 25);
            this.carbonara_order.TabIndex = 3;
            this.carbonara_order.Paint += new System.Windows.Forms.PaintEventHandler(this.carbonara_order_Paint);
            // 
            // carbonara_price
            // 
            this.carbonara_price.AutoSize = true;
            this.carbonara_price.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.carbonara_price.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.carbonara_price.Location = new System.Drawing.Point(3, 0);
            this.carbonara_price.Margin = new System.Windows.Forms.Padding(3, 0, 3, 10);
            this.carbonara_price.Name = "carbonara_price";
            this.carbonara_price.Size = new System.Drawing.Size(60, 15);
            this.carbonara_price.TabIndex = 3;
            this.carbonara_price.Text = "₱359.00";
            // 
            // carb_name
            // 
            this.carb_name.AutoSize = true;
            this.carb_name.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carb_name.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.carb_name.ForeColor = System.Drawing.Color.Black;
            this.carb_name.Location = new System.Drawing.Point(3, 0);
            this.carb_name.Name = "carb_name";
            this.carb_name.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.carb_name.Size = new System.Drawing.Size(494, 40);
            this.carb_name.TabIndex = 0;
            this.carb_name.Text = "Carbonara Supreme";
            this.carb_name.Click += new System.EventHandler(this.carb_name_Click);
            // 
            // Carbs_info
            // 
            this.Carbs_info.AutoSize = true;
            this.Carbs_info.BackColor = System.Drawing.Color.Transparent;
            this.Carbs_info.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Carbs_info.ForeColor = System.Drawing.Color.Black;
            this.Carbs_info.Location = new System.Drawing.Point(3, 40);
            this.Carbs_info.Name = "Carbs_info";
            this.Carbs_info.Size = new System.Drawing.Size(472, 57);
            this.Carbs_info.TabIndex = 1;
            this.Carbs_info.Text = "Rich combination of creamy white sauce with flavorful bacon, shiitake and button " +
    "mushrooms topped with grated premium parmesan cheese. Served with garlic bread.";
            this.Carbs_info.Click += new System.EventHandler(this.Carbs_info_Click);
            // 
            // pfp_btn
            // 
            this.pfp_btn.CustomImage = global::restaurant_ordering_system.Properties.Resources.gray_person;
            this.pfp_btn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pfp_btn.FlatAppearance.BorderSize = 0;
            this.pfp_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.pfp_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.pfp_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pfp_btn.Font = new System.Drawing.Font("Modern No. 20", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pfp_btn.ImageHeight = 25;
            this.pfp_btn.ImageWidth = 25;
            this.pfp_btn.ImageX = 40;
            this.pfp_btn.ImageY = 5;
            this.pfp_btn.Location = new System.Drawing.Point(3, 267);
            this.pfp_btn.Name = "pfp_btn";
            this.pfp_btn.Padding = new System.Windows.Forms.Padding(0, 0, 40, 0);
            this.pfp_btn.Size = new System.Drawing.Size(168, 34);
            this.pfp_btn.TabIndex = 0;
            this.pfp_btn.Text = "Profile";
            this.pfp_btn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.pfp_btn.UseVisualStyleBackColor = true;
            this.pfp_btn.Click += new System.EventHandler(this.pfp_btn_Click_1);
            // 
            // noti_panel
            // 
            this.noti_panel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.noti_panel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.noti_panel.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.noti_panel.BorderSize = 5;
            this.noti_panel.Controls.Add(this.bell_icon);
            this.noti_panel.Location = new System.Drawing.Point(446, 25);
            this.noti_panel.Margin = new System.Windows.Forms.Padding(0, 25, 20, 0);
            this.noti_panel.Name = "noti_panel";
            this.noti_panel.Size = new System.Drawing.Size(30, 30);
            this.noti_panel.TabIndex = 0;
            this.noti_panel.Paint += new System.Windows.Forms.PaintEventHandler(this.noti_panel_Paint);
            // 
            // bell_icon
            // 
            this.bell_icon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bell_icon.BackColor = System.Drawing.Color.Transparent;
            this.bell_icon.Image = global::restaurant_ordering_system.Properties.Resources.black_bell;
            this.bell_icon.Location = new System.Drawing.Point(2, 7);
            this.bell_icon.Margin = new System.Windows.Forms.Padding(5, 50, 5, 5);
            this.bell_icon.Name = "bell_icon";
            this.bell_icon.Size = new System.Drawing.Size(25, 20);
            this.bell_icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bell_icon.TabIndex = 0;
            this.bell_icon.TabStop = false;
            // 
            // searchPanel
            // 
            this.searchPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.searchPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.searchPanel.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.searchPanel.BorderSize = 5;
            this.searchPanel.Controls.Add(this.searchIcon);
            this.searchPanel.Location = new System.Drawing.Point(383, 25);
            this.searchPanel.Margin = new System.Windows.Forms.Padding(0, 25, 20, 0);
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Size = new System.Drawing.Size(30, 30);
            this.searchPanel.TabIndex = 1;
            this.searchPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.searchPanel_Paint);
            // 
            // searchIcon
            // 
            this.searchIcon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.searchIcon.BackColor = System.Drawing.Color.Transparent;
            this.searchIcon.Image = global::restaurant_ordering_system.Properties.Resources.black_magnifyingGlass;
            this.searchIcon.Location = new System.Drawing.Point(2, 7);
            this.searchIcon.Margin = new System.Windows.Forms.Padding(5, 50, 5, 5);
            this.searchIcon.Name = "searchIcon";
            this.searchIcon.Size = new System.Drawing.Size(25, 20);
            this.searchIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.searchIcon.TabIndex = 0;
            this.searchIcon.TabStop = false;
            // 
            // pizza_btn
            // 
            this.pizza_btn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pizza_btn.CustomImage = global::restaurant_ordering_system.Properties.Resources.fill_pizza_black;
            this.pizza_btn.FlatAppearance.BorderSize = 0;
            this.pizza_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.pizza_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pizza_btn.Font = new System.Drawing.Font("Modern No. 20", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pizza_btn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.pizza_btn.ImageHeight = 20;
            this.pizza_btn.ImageWidth = 20;
            this.pizza_btn.ImageX = 25;
            this.pizza_btn.ImageY = 12;
            this.pizza_btn.Location = new System.Drawing.Point(136, 3);
            this.pizza_btn.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.pizza_btn.Name = "pizza_btn";
            this.pizza_btn.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.pizza_btn.Size = new System.Drawing.Size(123, 45);
            this.pizza_btn.TabIndex = 1;
            this.pizza_btn.Text = "Pizza\'s";
            this.pizza_btn.UseVisualStyleBackColor = true;
            this.pizza_btn.Click += new System.EventHandler(this.pizza_btn_Click);
            this.pizza_btn.MouseEnter += new System.EventHandler(this.pizza_btn_MouseEnter);
            this.pizza_btn.MouseLeave += new System.EventHandler(this.pizza_btn_MouseLeave);
            // 
            // meals_btn
            // 
            this.meals_btn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.meals_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(80)))), ((int)(((byte)(71)))));
            this.meals_btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.meals_btn.CustomImage = global::restaurant_ordering_system.Properties.Resources.white_meals;
            this.meals_btn.FlatAppearance.BorderSize = 0;
            this.meals_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(80)))), ((int)(((byte)(71)))));
            this.meals_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(80)))), ((int)(((byte)(71)))));
            this.meals_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.meals_btn.Font = new System.Drawing.Font("Modern No. 20", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.meals_btn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.meals_btn.ImageHeight = 20;
            this.meals_btn.ImageWidth = 20;
            this.meals_btn.ImageX = 25;
            this.meals_btn.ImageY = 12;
            this.meals_btn.Location = new System.Drawing.Point(5, 0);
            this.meals_btn.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.meals_btn.Name = "meals_btn";
            this.meals_btn.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.meals_btn.Size = new System.Drawing.Size(121, 45);
            this.meals_btn.TabIndex = 0;
            this.meals_btn.Text = "Meal\'s";
            this.meals_btn.UseVisualStyleBackColor = false;
            this.meals_btn.Click += new System.EventHandler(this.meals_btn_Click);
            // 
            // order_btn
            // 
            this.order_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.order_btn.CustomImage = global::restaurant_ordering_system.Properties.Resources.fill_add_to_card;
            this.order_btn.Dock = System.Windows.Forms.DockStyle.Left;
            this.order_btn.FlatAppearance.BorderSize = 0;
            this.order_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.order_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.order_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.order_btn.Font = new System.Drawing.Font("Lucida Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.order_btn.ForeColor = System.Drawing.Color.White;
            this.order_btn.ImageHeight = 20;
            this.order_btn.ImageWidth = 20;
            this.order_btn.ImageX = 5;
            this.order_btn.ImageY = 2;
            this.order_btn.Location = new System.Drawing.Point(85, 0);
            this.order_btn.Margin = new System.Windows.Forms.Padding(0);
            this.order_btn.Name = "order_btn";
            this.order_btn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.order_btn.Size = new System.Drawing.Size(97, 25);
            this.order_btn.TabIndex = 4;
            this.order_btn.Text = "Order ->";
            this.order_btn.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.order_btn.UseVisualStyleBackColor = false;
            this.order_btn.Click += new System.EventHandler(this.order_btn_Click);
            // 
            // lasagna_order_btn
            // 
            this.lasagna_order_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.lasagna_order_btn.CustomImage = global::restaurant_ordering_system.Properties.Resources.fill_add_to_card;
            this.lasagna_order_btn.Dock = System.Windows.Forms.DockStyle.Left;
            this.lasagna_order_btn.FlatAppearance.BorderSize = 0;
            this.lasagna_order_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.lasagna_order_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.lasagna_order_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lasagna_order_btn.Font = new System.Drawing.Font("Lucida Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lasagna_order_btn.ForeColor = System.Drawing.Color.White;
            this.lasagna_order_btn.ImageHeight = 20;
            this.lasagna_order_btn.ImageWidth = 20;
            this.lasagna_order_btn.ImageX = 5;
            this.lasagna_order_btn.ImageY = 2;
            this.lasagna_order_btn.Location = new System.Drawing.Point(85, 0);
            this.lasagna_order_btn.Margin = new System.Windows.Forms.Padding(0);
            this.lasagna_order_btn.Name = "lasagna_order_btn";
            this.lasagna_order_btn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lasagna_order_btn.Size = new System.Drawing.Size(97, 25);
            this.lasagna_order_btn.TabIndex = 4;
            this.lasagna_order_btn.Text = "Order ->";
            this.lasagna_order_btn.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lasagna_order_btn.UseVisualStyleBackColor = false;
            this.lasagna_order_btn.Click += new System.EventHandler(this.lasagna_order_btn_Click);
            // 
            // carbonara_order_btn
            // 
            this.carbonara_order_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.carbonara_order_btn.CustomImage = global::restaurant_ordering_system.Properties.Resources.fill_add_to_card;
            this.carbonara_order_btn.Dock = System.Windows.Forms.DockStyle.Left;
            this.carbonara_order_btn.FlatAppearance.BorderSize = 0;
            this.carbonara_order_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.carbonara_order_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.carbonara_order_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.carbonara_order_btn.Font = new System.Drawing.Font("Lucida Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.carbonara_order_btn.ForeColor = System.Drawing.Color.White;
            this.carbonara_order_btn.ImageHeight = 20;
            this.carbonara_order_btn.ImageWidth = 20;
            this.carbonara_order_btn.ImageX = 5;
            this.carbonara_order_btn.ImageY = 2;
            this.carbonara_order_btn.Location = new System.Drawing.Point(85, 0);
            this.carbonara_order_btn.Margin = new System.Windows.Forms.Padding(0);
            this.carbonara_order_btn.Name = "carbonara_order_btn";
            this.carbonara_order_btn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.carbonara_order_btn.Size = new System.Drawing.Size(97, 25);
            this.carbonara_order_btn.TabIndex = 4;
            this.carbonara_order_btn.Text = "Order ->";
            this.carbonara_order_btn.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.carbonara_order_btn.UseVisualStyleBackColor = false;
            this.carbonara_order_btn.Click += new System.EventHandler(this.carbonara_order_btn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(980, 652);
            this.Controls.Add(this.body);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.body.ResumeLayout(false);
            this.left_nav.ResumeLayout(false);
            this.left_nav.PerformLayout();
            this.menu_container.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.menu_logo)).EndInit();
            this.cart_table.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cart_logo)).EndInit();
            this.login_panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.login_logo)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.left_body.ResumeLayout(false);
            this.top_nav.ResumeLayout(false);
            this.right_title.ResumeLayout(false);
            this.right_title.PerformLayout();
            this.top_table_nav.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tags_table.ResumeLayout(false);
            this.tags_table.PerformLayout();
            this.meal_table.ResumeLayout(false);
            this.seafood_table.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.seafood_img)).EndInit();
            this.seafood_info.ResumeLayout(false);
            this.seafood_info.PerformLayout();
            this.price_order_table.ResumeLayout(false);
            this.price_order_table.PerformLayout();
            this.lasagna_table.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lasagna_picture)).EndInit();
            this.lagna_info_table.ResumeLayout(false);
            this.lagna_info_table.PerformLayout();
            this.Lasagna_order.ResumeLayout(false);
            this.Lasagna_order.PerformLayout();
            this.carb_table.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.carb_info_table.ResumeLayout(false);
            this.carb_info_table.PerformLayout();
            this.carbonara_order.ResumeLayout(false);
            this.carbonara_order.PerformLayout();
            this.noti_panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bell_icon)).EndInit();
            this.searchPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.searchIcon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel body;
        private System.Windows.Forms.FlowLayoutPanel left_body;
        private System.Windows.Forms.TableLayoutPanel left_nav;
        private System.Windows.Forms.Label left_title;
        private System.Windows.Forms.TableLayoutPanel menu_container;
        private System.Windows.Forms.TableLayoutPanel cart_table;
        private System.Windows.Forms.PictureBox menu_logo;
        private System.Windows.Forms.Button menu_btn;
        private System.Windows.Forms.PictureBox cart_logo;
        private System.Windows.Forms.Button Cart_btn;
        private System.Windows.Forms.TableLayoutPanel login_panel;
        private System.Windows.Forms.PictureBox login_logo;
        private System.Windows.Forms.Button login_btn;
        private System.Windows.Forms.FlowLayoutPanel top_nav;
        private System.Windows.Forms.TableLayoutPanel right_title;
        private System.Windows.Forms.Label welcome;
        private System.Windows.Forms.TableLayoutPanel top_table_nav;
        private CirclePanel noti_panel;
        private System.Windows.Forms.PictureBox bell_icon;
        private CirclePanel searchPanel;
        private System.Windows.Forms.PictureBox searchIcon;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private CustomButton meals_btn;
        private CustomButton pizza_btn;
        private System.Windows.Forms.TableLayoutPanel tags_table;
        private System.Windows.Forms.Label tag;
        private System.Windows.Forms.Button view_btn;
        private System.Windows.Forms.TableLayoutPanel meal_table;
        private System.Windows.Forms.TableLayoutPanel carb_table;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TableLayoutPanel carb_info_table;
        private System.Windows.Forms.Label carb_name;
        private System.Windows.Forms.Label Carbs_info;
        private System.Windows.Forms.TableLayoutPanel lasagna_table;
        private System.Windows.Forms.PictureBox lasagna_picture;
        private System.Windows.Forms.TableLayoutPanel lagna_info_table;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TableLayoutPanel seafood_table;
        private System.Windows.Forms.PictureBox seafood_img;
        private System.Windows.Forms.TableLayoutPanel seafood_info;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TableLayoutPanel price_order_table;
        private System.Windows.Forms.Label seafood_price;
        private CustomButton order_btn;
        private System.Windows.Forms.TableLayoutPanel Lasagna_order;
        private System.Windows.Forms.Label lasagna_price;
        private CustomButton lasagna_order_btn;
        private System.Windows.Forms.TableLayoutPanel carbonara_order;
        private System.Windows.Forms.Label carbonara_price;
        private CustomButton carbonara_order_btn;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private CustomButton pfp_btn;
    }
}

