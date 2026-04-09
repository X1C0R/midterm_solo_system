using System.Drawing;
using System.Windows.Forms;

namespace restaurant_ordering_system.effects
{
    public static class textEffect
    {
        public static Panel CreatePaddedTextBox(TextBox txt, int padding)
        {
            Panel panel = new Panel();
            panel.Padding = new Padding(padding);
            panel.BackColor = Color.DarkGray;

            txt.BorderStyle = BorderStyle.None;
            txt.Dock = DockStyle.Fill;

            panel.Controls.Add(txt);

            return panel;
        }
    }
}