using Newtonsoft.Json;
using restaurant_ordering_system.apis;
using restaurant_ordering_system.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace restaurant_ordering_system.foods
{
    public partial class carb : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        private int borderRadius = 30;
        bool isActive = false;
        bool platter = false;
        private int solo_price = 359;
        private int platter_price = 720;
        private int current_price = 0;
        public carb()
        {
            InitializeComponent();

            //form border
            this.FormBorderStyle = FormBorderStyle.None;
            Rounded_borders.FormBorder(this, borderRadius);
            this.Resize += (s, e) => Rounded_borders.FormBorder(this, borderRadius);

        }

        private void carb_Load(object sender, EventArgs e)
        {
            this.MouseDown += DragForm;
            top_navigation.MouseDown += DragForm;
            //backBtn.MouseDown += DragForm;

            plus.Enabled = false;
            minua.Enabled = false;

            product_count.Text = "1";
            product_price.Text = solo_price.ToString();
            product_price.Text = platter_price.ToString();


            //Rouded borders
            Rounded_borders.TableBorder(solo_proportion, 10);
            Rounded_borders.TableBorder(platter_btn, 10);
            Rounded_borders.TableBorder(intraction_input, 10);
            Rounded_borders.TableBorder(addtoCart, 10);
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
            Form1 dashboard = new Form1();
            dashboard.Show();
            this.Hide();
        }

        private void important_label_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void customButton1_Click(object sender, EventArgs e)
        {
            current_price = solo_price;

            int count = int.Parse(product_count.Text);
            product_price.Text = "₱" + (count * current_price).ToString();

            // UI
            solo_proportion.BackColor = Color.Gray;
            platter_btn.BackColor = Color.White;

            plus.Enabled = true;

        }

        private void background_panel_bottom_Paint(object sender, PaintEventArgs e)
        {

        }

        private void platter_btn_Click(object sender, EventArgs e)
        {
            current_price = platter_price;

            int count = int.Parse(product_count.Text);
            product_price.Text = "₱" + (count * current_price).ToString();

            // UI
            platter_btn.BackColor = Color.Gray;
            solo_proportion.BackColor = Color.White;

            plus.Enabled = true;
        }

        private void product_description_Click(object sender, EventArgs e)
        {

        }

        private void product_ins_label_Click(object sender, EventArgs e)
        {

        }

        private void footer1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void plus_Click(object sender, EventArgs e)
        {
            if (current_price == 0) return; // no selection yet

            int count = int.Parse(product_count.Text);
            count++;

            product_count.Text = count.ToString();
            product_price.Text = "₱" + (count * current_price).ToString();

            minua.Enabled = true;

        }

        // Mi

        private void product_count_Click(object sender, EventArgs e)
        {

        }

        private void minua_Click(object sender, EventArgs e)
        {
            if (current_price == 0) return;

            int count = int.Parse(product_count.Text);

            if (count > 1)
            {
                count--;
                product_count.Text = count.ToString();
                product_price.Text = "₱" + (count * current_price).ToString();
            }

            minua.Enabled = count > 1;
        }
        private async void button1_Click(object sender, EventArgs e)
        {
            if(UserSession.id == 0)
            {
                MessageBox.Show("You need to login first");
                return;
            }
            if (string.IsNullOrEmpty(UserSession.address))
            {
                MessageBox.Show("Please add a address first in the profile");
                return;
            }

            addtoCart.Enabled = false;
            var originalText = addtoCart.Text;
            addtoCart.Text = "Processing..";

            try
            {
                string name = product_name.Text;
                int count = int.Parse(product_count.Text);

                int price = int.Parse(product_price.Text.Replace("₱", ""));

                string portion = (current_price == solo_price) ? "Solo" : "Platter";

                product_img.Tag = "Carbonara.png";
                string imageUrl = product_img.Tag.ToString();
                string instraction = intraction_input.Text;
                var data = new
                {
                    user_id = UserSession.id,
                    product_name = name,
                    product_price = price,
                    product_count = count,
                    portion = portion,
                    image = imageUrl,
                    product_instruction = instraction
                };

                await SendOrder(data);
            }
            finally
            {
                addtoCart.Enabled = true;
                addtoCart.Text = originalText;
            }

            
        }

        private void product_price_Click(object sender, EventArgs e)
        {

        }

        private void product_img_Click(object sender, EventArgs e)
        {

        }

        private async Task SendOrder(object data)
        {

            var url = supabaseService.Url + "/rest/v1/orders";

            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("apikey", supabaseService.Apikey);
            client.DefaultRequestHeaders.Add("Authorization", "Bearer" + supabaseService.Apikey);

            string json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Order Sent");
            }
            else
            {
                MessageBox.Show("Error Sending order");
            }
        }
    }
}

