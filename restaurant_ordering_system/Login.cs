using restaurant_ordering_system.apis;
using restaurant_ordering_system.effects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Net.Http;
using Newtonsoft.Json;
using restaurant_ordering_system.Models;

namespace restaurant_ordering_system
{


    public partial class login_form : Form
    {
        //private const int EM_SETMARGIN = 0xD3;
        //private const int EC_LEFTMARGIN = 0x1;

        //form border force
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public Form1 Reference { get; set; }

        private int borderRadius = 30;
        public login_form()
        {
            InitializeComponent();
            //form border
            this.FormBorderStyle = FormBorderStyle.None;
            Rounded_borders.FormBorder(this, borderRadius);
            this.Resize += (s, e) => Rounded_borders.FormBorder(this, borderRadius);

            //center login form
            centertable();
            this.Resize += (s, e) => centertable();

            Rounded_borders.TableBorder(login_table, 20);
            Rounded_borders.TableBorder(input_design_panel, 10);
            Rounded_borders.TableBorder(pass_input_panel, 10);
            Rounded_borders.ButtonBorder(loginBtn, 20);
            //email_input.ForeColor = Color.Black;
            email_input.ForeColor = Color.Gray;
            pass_input.ForeColor = Color.Black;
            email_input.Text = "example@gmail.com";

            input_design_panel.Click += (s, e) =>
            {
                email_input.Focus();

                if (email_input.Text == "example@gmail.com")
                {
                    email_input.Text = "";
                    email_input.ForeColor = Color.Black;
                }
            };

            email_input.Click += (s, e) =>
            {
                if (email_input.Text == "example@gmail.com")
                {
                    email_input.Text = "";
                    email_input.ForeColor = Color.Black;
                }
            };

            email_input.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(email_input.Text))
                    email_input.Text = "example@gmail.com";
            };

            pass_input_panel.Click += (s, e) =>
            {
                pass_input.Focus();
            };

            pass_input.UseSystemPasswordChar = true;

            checkPass.CheckedChanged += (s, e) =>
            {
                pass_input.UseSystemPasswordChar = !checkPass.Checked;
            };

        }

        private void Login_Load(object sender, EventArgs e)
        {
            this.MouseDown += DragForm;
            top_navigation.MouseDown += DragForm;
            
        }

        public void DragForm(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                ReleaseCapture();
                //Cursor = Cursors.Cross;
                SendMessage(this.Handle, 0xA1, 0x2, 0);
        }


        private void backBtn_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }


        private void backBtn_MouseClick(object sender, MouseEventArgs e)
        {
            backBtn.BackColor = Color.LightGray;
        }

        private void top_navigation_Paint(object sender, PaintEventArgs e){ }

        private void centertable()
        {
            this.login_table.Left = (this.ClientSize.Width - login_table.Width) / 2;
            this.login_table.Top = (this.ClientSize.Height - login_table.Height) / 2;
        }

        private void login_table_Paint(object sender, PaintEventArgs e)
        {
            //login_table.BackColor = Color.FromArgb(180, Color.White);
            login_table.BackColor = Color.WhiteSmoke;
        }

        private void email_input_TextChanged(object sender, EventArgs e){ }

        private void input_design_panel_Paint(object sender, PaintEventArgs e){ }

        private void pass_input_TextChanged(object sender, EventArgs e){ }

        private void pass_input_panel_Paint(object sender, PaintEventArgs e){ }

        private async void loginBtn_Click(object sender, EventArgs e)
        {   
            String email = email_input.Text;
            String pass = pass_input.Text;

            if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please fill in all the fields");
                return;
            }

            loginBtn.Enabled = false;
            var originalText = loginBtn.Text;
            loginBtn.Text = "Logging in...";
            try
            {
                var url = supabaseService.Url + $"/rest/v1/users?email=eq.{email}";

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("apikey", supabaseService.Apikey);
                    client.DefaultRequestHeaders.Add("authorization", "Bearer " + supabaseService.Apikey);

                    var response = await client.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Error connecting to the server. Please try again later.");
                        return;
                    }


                    var json = await response.Content.ReadAsStringAsync();

                    var users = JsonConvert.DeserializeObject<List<User>>(json);

                    if (users.Count == 0)
                    {
                        MessageBox.Show("No Email Found");
                        return;
                    }

                    var user = users[0];

                    bool Valid = BCrypt.Net.BCrypt.Verify(pass, user.password);

                    if (Valid)
                    {
                        UserSession.id = user.id;
                        UserSession.firstname = user.firstname;
                        UserSession.lastname = user.lastname;
                        UserSession.email = user.email;
                        UserSession.contact = user.contact;
                        UserSession.address = user.address;
                        MessageBox.Show($"Welcome, {user.firstname}!");
                        Reference.UserLoggerIn(user);
                        Reference.Show();
                        this.Close();

                    }
                    else
                    {
                        MessageBox.Show("Incorrect Password");
                    }
                }
            }
            finally
            {
                loginBtn.Enabled = true;
                loginBtn.Text = originalText;
            }
           
            }
        

        private void register_btn_Click(object sender, EventArgs e)
        {
            register_form Register = new register_form();
            Register.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
