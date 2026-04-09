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


namespace restaurant_ordering_system
{
    public partial class cart : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        private int borderRadius = 30;
        public cart()
        {
            InitializeComponent();
            this.Activated += cart_Activated;
            this.FormBorderStyle = FormBorderStyle.None;
            Rounded_borders.FormBorder(this, borderRadius);
            this.Resize += (s, e) => Rounded_borders.FormBorder(this, borderRadius);


        }


        private void top_navigation_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void cart_Load(object sender, EventArgs e)
        {
            if (UserSession.id != 0)
            {
                await LoadMyOrders();
            }
            this.MouseDown += DragForm;
            top_navigation.MouseDown += DragForm;
            orderTable.AutoScroll = true;
            orderTable.HorizontalScroll.Enabled = false;
            orderTable.HorizontalScroll.Visible = false;
         }

        public void DragForm(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                ReleaseCapture();
            //Cursor = Cursors.Cross;
            SendMessage(this.Handle, 0xA1, 0x2, 0);
        }

        private async Task LoadMyOrders()
        {
            if (UserSession.id == 0)
            {
                MessageBox.Show("User not logged in");
                return;
            }

            var url = supabaseService.Url + $"/rest/v1/orders?user_id=eq.{UserSession.id}";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("apikey", supabaseService.Apikey);
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + supabaseService.Apikey);

                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Failed to load");
                    return;
                }

                var json = await response.Content.ReadAsStringAsync();
                var orders = JsonConvert.DeserializeObject<List<Order>>(json);

                if (orders == null)
                {
                    MessageBox.Show("No orders found");
                    return;
                }

                orderTable.Controls.Clear();
                orderTable.RowStyles.Clear();
                orderTable.RowCount = 0;

                int row = 0;

                foreach (var order in orders)
                {
                    orderTable.RowCount++;
                    orderTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                    // 🔥 CREATE ROW PANEL
                    Panel rowPanel = new Panel();
                    rowPanel.Height = 50;
                    rowPanel.Dock = DockStyle.Fill;
                    rowPanel.BackColor = Color.WhiteSmoke;
                    rowPanel.Margin = new Padding(5);

                    // Labels
                    Label nameLabel = new Label() { Text = order.product_name, AutoSize = true, Left = 10, Top = 15 };
                    Label countLabel = new Label() { Text = order.product_count.ToString(), AutoSize = true, Left = 150, Top = 15 };
                    Label portionLabel = new Label() { Text = order.portion, AutoSize = true, Left = 250, Top = 15 };
                    Label priceLabel = new Label() { Text = order.product_price.ToString(), AutoSize = true, Left = 350, Top = 15 };
                    Label instructionLabel = new Label() { Text = order.product_instruction, AutoSize = true, Left = 450, Top = 15 };

                    // Optional styling
                    foreach (var lbl in new[] { nameLabel, countLabel, portionLabel, priceLabel, instructionLabel })
                    {
                        lbl.Font = new Font("Segoe UI", 9);
                    }

                    // Add labels to panel
                    rowPanel.Controls.Add(nameLabel);
                    rowPanel.Controls.Add(countLabel);
                    rowPanel.Controls.Add(portionLabel);
                    rowPanel.Controls.Add(priceLabel);
                    rowPanel.Controls.Add(instructionLabel);

                    // Add panel to table
                    orderTable.Controls.Add(rowPanel, 0, row);

                    // Make it span ALL columns (IMPORTANT)
                    orderTable.SetColumnSpan(rowPanel, orderTable.ColumnCount);

                    row++;
                }
            }
        }

        private async void cart_Activated(object sender, EventArgs e)
        {
            if (UserSession.id != 0)
            {
                await LoadMyOrders();
            }
        }


        private void backBtn_Click(object sender, EventArgs e)
        {
            Form1 dashboard = new Form1();
            dashboard.Show();
            this.Hide();
        }

        private void orderTable_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
