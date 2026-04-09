using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using Newtonsoft.Json;
using BCrypt.Net;
using restaurant_ordering_system.apis;

namespace restaurant_ordering_system
{
    public partial class register_form : Form
    {
        //form border force
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private int borderRadius = 30;
        public register_form()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            Rounded_borders.FormBorder(this, borderRadius);
            this.Resize += (s, e) => Rounded_borders.FormBorder(this, borderRadius);

            //center login form
            centertable();
            this.Resize += (s, e) => centertable();

            //Rounded Borders
            Rounded_borders.TableBorder(register_table, 20);
            Rounded_borders.TableBorder(firstName_input_panel, 15);
            Rounded_borders.TableBorder(lastName_input_panel, 15);
            Rounded_borders.TableBorder(contact_input_panel, 15);
            Rounded_borders.TableBorder(email_input_panel, 15);
            Rounded_borders.TableBorder(pass_input_panel, 15);
            Rounded_borders.TableBorder(contact_input_panel, 15);
            Rounded_borders.TableBorder(confi_pass_panel, 15);
            Rounded_borders.ButtonBorder(registerBtn, 15);

            //input and panel click

            //firstname
            firstName_input_panel.Click += (s, e) =>
            {
                firstName_input.Focus();
            };

            //lastname
            lastName_input_panel.Click += (s, e) =>
            {
                lastName_input.Focus();
            };

            //email
            email_input_panel.Click += (s, e) =>
            {
                email_input.Focus();
            };

            //contact
            contact_input_panel.Click += (s, e) =>
            {
                contact_input.Focus();
            };

            //password
            pass_input_panel.Click += (s, e) =>
            {
                pass_input.Focus();
            };

            //confirm password
            confi_pass_panel.Click += (s, e) =>
            {
                confirm_pass_input.Focus();
            };
        }

       
        private void register_Load(object sender, EventArgs e)
        {
            this.MouseDown += DragForm;
            top_navigation.MouseDown += DragForm;


            //contact number
            contact_input.Text = "+63";
            contact_input.SelectionStart = contact_input.Text.Length;
        }

        public void DragForm(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                ReleaseCapture();
            SendMessage(this.Handle, 0xA1, 0x2, 0);
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        private void centertable()
        {
            this.register_table.Left = (this.ClientSize.Width - register_table.Width) / 2;
            this.register_table.Top = (this.ClientSize.Height - register_table.Height) / 2;
        }

        private void firstName_input_TextChanged(object sender, EventArgs e)
        {

        }

        private void register_table_Paint(object sender, PaintEventArgs e)
        {

        }


        private void firstName_label_Click(object sender, EventArgs e)
        {
           
        }

        private void register_btn_Click(object sender, EventArgs e)
        {
            login_form login = new login_form();
            login.Show();
            this.Close();
        }



        private void firstName_input_panel_Paint(object sender, PaintEventArgs e){ }
        private void firstName_input_TextChanged_1(object sender, EventArgs e){ }
        private void lastName_input_panel_Paint(object sender, PaintEventArgs e){ }

        private void contact_input_TextChanged(object sender, EventArgs e)
        {
            if (!contact_input.Text.StartsWith("+63"))
            {
                contact_input.Text = "+63";
                contact_input.SelectionStart = contact_input.Text.Length;
            }
        }

        private void contact_input_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            if(contact_input.Text.Length >= 13)
            {
                e.Handled = true;
            }
        }

        private void contact_input_panel_Paint(object sender, PaintEventArgs e){ }

        private async void registerBtn_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("working");

            String firstname = firstName_input.Text;
            String lastName = lastName_input.Text;
            String email = email_input.Text;
            String contact = contact_input.Text;
            String pass = pass_input.Text;
            String confirm_pass = confirm_pass_input.Text;


            if (firstname == "" || lastName == "" || email == "" || contact == "" || pass == "" || confirm_pass == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!email.EndsWith("@gmail.com") && !email.EndsWith("@hotmail"))
            {
                MessageBox.Show("Please input a valid email address");
                return;
            }

            if(confirm_pass !=  pass)
            {
                MessageBox.Show("Please enter the right and same password");
                return;
            }

            String hasspassword = BCrypt.Net.BCrypt.HashPassword(pass);

            var data = new
            {
                firstname = firstName_input.Text,
                lastname = lastName_input.Text,
                email = email_input.Text,
                contact = contact_input.Text,
                password = hasspassword
            };

            string json = JsonConvert.SerializeObject(data);

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("apikey", supabaseService.Apikey);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + supabaseService.Apikey);

                var response = await client.PostAsync(supabaseService.Url + "/rest/v1/users",
                    new StringContent(json, Encoding.UTF8, "application/json"));

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("User registered successfully! ");
                    Form1 form = new Form1();
                    form.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Error " + response.StatusCode);
                }
            } 



        }

        private void email_input_TextChanged(object sender, EventArgs e)
        {

        }

        private void email_input_panel_Paint(object sender, PaintEventArgs e){ }
    }
}
