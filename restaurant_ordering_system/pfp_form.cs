
using Newtonsoft.Json;
using restaurant_ordering_system.apis;
using restaurant_ordering_system.Models;
using restaurant_ordering_system.effects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace restaurant_ordering_system
{
    public partial class pfp_form : Form
    {
        public pfp_form()
        {
            InitializeComponent();
        }

        private void pfp_form_Load(object sender, EventArgs e)
        {
            fname_label.Text = UserSession.firstname;
            lastname_label.Text = UserSession.lastname;
            email_label.Text = UserSession.email;
            contact_label.Text = UserSession.contact;

            Rounded_borders.TableBorder(add_address_btn, 20);
            Rounded_borders.TableBorder(logout, 20);
        }

        private void firstname_Click(object sender, EventArgs e)
        {

        }

        private void pfp_label_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void fname_label_Click(object sender, EventArgs e)
        {

        }

        private void fname_table_Paint(object sender, PaintEventArgs e)
        {

        }

        private void fname_label_Click_1(object sender, EventArgs e)
        {

        }

        private void lastname_label_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void user_pfp_Paint(object sender, PaintEventArgs e)
        {

        }

        private void address_input_TextChanged(object sender, EventArgs e)
        {

        }

        private async void add_address_btn_Click(object sender, EventArgs e)
        {
            string address = address_input.Text;

            if (string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Please enter address");
                return;
            }

            var data = new
            {
                address = address
            };

            string json = JsonConvert.SerializeObject(data);

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("apikey", supabaseService.Apikey);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + supabaseService.Apikey);

                var request = new HttpRequestMessage(
                    new HttpMethod("PATCH"),
                    supabaseService.Url + $"/rest/v1/users?id=eq.{UserSession.id}"
                );

                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Address updated");

                    // update session too
                    UserSession.address = address;
                }
                else
                {
                    MessageBox.Show("Error " + response.StatusCode);
                }
            }
        }

        private void logout_Click(object sender, EventArgs e)
        {
            
            UserSession.id = 0;
           
            login_form login = new login_form();
            login.Show();
    


         
          

       
            this.Close();
        }
    }
}
