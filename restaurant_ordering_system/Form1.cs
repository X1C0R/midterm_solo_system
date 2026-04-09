using restaurant_ordering_system.effects;
using restaurant_ordering_system.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
namespace restaurant_ordering_system
{
    public partial class Form1 : Form
    {
        private int borderRadius = 30;
        private int charIndex = 0;
        private string[] Fulltext = { "Welcome To Shakey's!", "Delicious Meal awaits", "Order online NOW!!" };
        private int FulltextIndex = 0;
        private Timer typingTime = new Timer();
        private Timer remove_timer = new Timer();
        private Timer pause_time = new Timer();
        bool showBorder = true;
        private cart_hover carthover;
        private profile_hover profileHover;
        private pizza_hover pizzaHover;
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public User LoggedInUser { get; private set; }
        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Load += (s, e) => Rounded_borders.FormBorder(this, borderRadius);
            this.Resize += (s, e) => Rounded_borders.FormBorder(this, borderRadius);
            this.MouseDown += DragForm;
            left_nav.MouseDown += DragForm;
            left_body.MouseDown += DragForm;
            menu_container.MouseDown += DragForm;
            top_nav.MouseDown += DragForm;
            top_table_nav.MouseDown += DragForm;
            meal_table.MouseDown += DragForm;
            tableLayoutPanel2.MouseDown += DragForm;
            tag.MouseDown += DragForm;
            tags_table.MouseDown += DragForm;
            carb_name.MouseDown += DragForm;
            Carbs_info.MouseDown += DragForm;
            carbonara_order.MouseDown += DragForm;
            this.Activated += Form1_Activated;

            
        }
        //Main Body
        private void Form1_Load(object sender, EventArgs e)
        {
            // table borders
            Rounded_borders.TableBorder(menu_container, 20);
            Rounded_borders.ButtonBorder(order_btn, 20);
            Rounded_borders.ButtonBorder(carbonara_order_btn, 20);
            Rounded_borders.ButtonBorder(lasagna_order_btn, 20);
            Rounded_borders.TableBorder(carb_table, 20);
            Rounded_borders.TableBorder(lasagna_table, 20);
            Rounded_borders.TableBorder(seafood_table, 20);
            //Type writer effect
            welcome.Text = "";

            // Type Timer
            typingTime.Interval = 100;
            typingTime.Tick += typingTime_Tick;

            // Erase Timer
            remove_timer.Interval = 50;
            remove_timer.Tick += remove_timer_Tick;
            pause_time.Interval = 1000;
            pause_time.Tick += pause_time_Tick;

            typingTime.Start();

            //circle panls
            CirclePanel noti_panel = new CirclePanel();
            noti_panel.BorderColor = Color.Gainsboro;
            noti_panel.BorderSize = 5;
            noti_panel.BackColor = Color.White;
            this.Controls.Add(noti_panel);
            CirclePanel searchPanel = new CirclePanel();
            searchPanel.BorderColor = Color.Gainsboro;
            searchPanel.BorderSize = 5;
            searchPanel.BackColor = Color.White;
            this.Controls.Add(searchPanel);

            //button borders
            Rounded_borders.ButtonBorder(meals_btn, 30);

            //hover effect
            carthover = new cart_hover(cart_table, menu_container, menu_logo, ref showBorder);
            profileHover = new profile_hover(login_panel, menu_container, menu_logo, ref showBorder);
            pizzaHover = new pizza_hover(meals_btn, pizza_btn, ref showBorder);

            //login and pfp
            pfp_btn.Visible = false;

        }

        public void DragForm(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) 
            {
                ReleaseCapture();
                //Cursor = Cursors.Cross;
                SendMessage(this.Handle, 0xA1, 0x2, 0);
            }

        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            if(UserSession.id != 0)
            {
                login_panel.Visible = false;
                pfp_btn.Visible = true;
            }
            else
            {
                login_panel.Visible = true;
                pfp_btn.Visible = false;
            }
        }

        //Containers
        private void body_Paint(object sender, PaintEventArgs e) { }
        private void left_body_Paint(object sender, PaintEventArgs e) { }
        private void left_nav_Paint_1(object sender, PaintEventArgs e)
        {
            int border = 1;
            Color borderColor = Color.Gray;
            Control panel = (Control)sender;
            using (Pen pen = new Pen(borderColor, border))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }
        //End 

        //navigations containers
        private void menu_container_Paint(object sender, PaintEventArgs e)
        {
            if (!showBorder) return;
        }
        private void cart_table_Paint(object sender, PaintEventArgs e) { }
        private void login_panel_Paint(object sender, PaintEventArgs e) { }
        //End

        private void left_title_Click(object sender, EventArgs e) { }
        private void menu_logo_Click(object sender, EventArgs e) { }
        private void menu_btn_Click(object sender, EventArgs e) { }

        //hover effect
        private void cart_table_MouseEnter(object sender, EventArgs e) => carthover.menuHover(true);
        private void cart_table_MouseLeave(object sender, EventArgs e) => carthover.menuHover(false);
        private void Cart_btn_MouseEnter(object sender, EventArgs e) => carthover.menuHover(true);
        private void Cart_btn_MouseLeave(object sender, EventArgs e) => carthover.menuHover(false);
        private void cart_logo_MouseEnter(object sender, EventArgs e) => carthover.menuHover(true);
        private void cart_logo_MouseLeave(object sender, EventArgs e) => carthover.menuHover(false);
        private void login_panel_MouseEnter(object sender, EventArgs e) => profileHover.ProfileHover(true);
        private void login_panel_MouseLeave(object sender, EventArgs e) => profileHover.ProfileHover(false);
        private void login_btn_MouseEnter(object sender, EventArgs e) => profileHover.ProfileHover(true);
        private void login_btn_MouseLeave(object sender, EventArgs e) => profileHover.ProfileHover(false);
        private void login_logo_MouseEnter(object sender, EventArgs e) => profileHover.ProfileHover(true);
        private void login_logo_MouseLeave(object sender, EventArgs e) => profileHover.ProfileHover(false);


        //left nav buttons
        private void login_btn_Click(object sender, EventArgs e)
        {
            login_form login = new login_form();
            login.Reference = this;
            login.Show();
            this.Hide();
        }

        private void pfp_btn_Click_1(object sender, EventArgs e)
        {
            pfp_form profile = new pfp_form();
            profile.Show();
            this.Hide();
        }


        public void UserLoggerIn(User user)
        {
            LoggedInUser = user;
            login_panel.Visible = false;
            pfp_btn.Visible = true;
        }

        public void UserLoggedOut()
        {
            LoggedInUser = null;
            login_panel.Visible = true;
            //pfp_table.Visible = false;
        }



        // Right side
        private void welcome_Click(object sender, EventArgs e) { }
        private void top_nav_Paint(object sender, PaintEventArgs e) { }
        private void typingTime_Tick(object sender, EventArgs e)
        {
            string current_message = Fulltext[FulltextIndex];
            if (charIndex < current_message.Length)
            {
                welcome.Text += current_message[charIndex]; charIndex++;
            }
            else
            {
                typingTime.Stop(); pause_time.Start();
            }
        }   
        private void pause_time_Tick(object sender, EventArgs e)
        {
            pause_time.Stop(); remove_timer.Start();
        }
        private void remove_timer_Tick(object sender, EventArgs e)
        {
            if (welcome.Text.Length > 0)
            {
                welcome.Text = welcome.Text.Substring(0, welcome.Text.Length - 1);
            }
            else
            {
                remove_timer.Stop();
                FulltextIndex = (FulltextIndex + 1) % Fulltext.Length;
                charIndex = 0;
                typingTime.Start();
            }
        }
        private void noti_panel_Paint(object sender, PaintEventArgs e) { }
        private void searchPanel_Paint(object sender, PaintEventArgs e) { }
        private void meals_btn_Click(object sender, EventArgs e)
        {
            if (!showBorder) return;
        }
        private void pizza_btn_Click(object sender, EventArgs e) { }
        private void pizza_btn_MouseEnter(object sender, EventArgs e) => pizzaHover.pizzaHover(true);
        private void pizza_btn_MouseLeave(object sender, EventArgs e) => pizzaHover.pizzaHover(false);

        private void top_table_nav_Paint(object sender, PaintEventArgs e)
        {

        }

        private void view_btn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("under maintenance");
        }

        private void meal_table_Paint(object sender, PaintEventArgs e){ }
        private void carb_table_Paint(object sender, PaintEventArgs e){ }
        private void carb_info_table_Paint(object sender, PaintEventArgs e){ }
        private void lasagna_table_Paint(object sender, PaintEventArgs e){ }
        private void lagna_info_table_Paint(object sender, PaintEventArgs e){ }
        private void seafood_table_Paint(object sender, PaintEventArgs e){ }
        private void seafood_info_Paint(object sender, PaintEventArgs e){ }
        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e){ }
        private void order_btn_Click(object sender, EventArgs e)
        {
            foods.seafood seafood = new foods.seafood();
            seafood.Show();
            this.Hide();
        }
        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e){ }
        private void carbonara_order_btn_Click(object sender, EventArgs e)
        {
            foods.carb orderCarb = new foods.carb();
            orderCarb.Show();
            this.Hide();
        }
        private void lasagna_order_btn_Click(object sender, EventArgs e)
        {
            foods.lasagna orderLasagna = new foods.lasagna();
            orderLasagna.Show();
            this.Hide();
        }

        private void tag_Click(object sender, EventArgs e){ }

        private void tags_table_Paint(object sender, PaintEventArgs e){ }

        private void carb_name_Click(object sender, EventArgs e){ }

        private void Carbs_info_Click(object sender, EventArgs e) { }

        private void carbonara_order_Paint(object sender, PaintEventArgs e) { }

        private void Cart_btn_Click(object sender, EventArgs e)
        {
            cart Mycart = new cart();
            Mycart.Show();
            this.Hide();
        }
    }
}