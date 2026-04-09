using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace restaurant_ordering_system.effects
{
   public class cart_hover
    {
        private TableLayoutPanel cartTable;
        private TableLayoutPanel menuTable;
        private PictureBox menuLogo;
        private bool showborder;

        public cart_hover(TableLayoutPanel cartTable, TableLayoutPanel menuTable, PictureBox menuLogo, ref bool showborder)
        {
            this.cartTable = cartTable;
            this.menuTable = menuTable;
            this.menuLogo = menuLogo;
            this.showborder = showborder;
        }

        public void menuHover(bool hover)
        {
            if (hover)
            {
                cartTable.BackColor = Color.FromArgb(211, 47, 47);
                cartTable.ForeColor = Color.White;
                menuTable.ForeColor = Color.Black;
                menuTable.BackColor = Color.Transparent;
                Rounded_borders.TableBorder(cartTable, 20);
                showborder = false;
                menuTable.Invalidate();
                menuLogo.Image = Properties.Resources.gray_utensils;
            }
            else
            {
                cartTable.Region = null;
                cartTable.BackColor = Color.Transparent;
                cartTable.ForeColor = Color.Black;
                menuTable.ForeColor = Color.Black;
                menuTable.BackColor = Color.Firebrick;
                showborder = true;
                menuTable.Invalidate();
                menuLogo.Image = Properties.Resources.white_utensils;
            }

        }
    }

    public class profile_hover
    {
        private TableLayoutPanel loginTable;
        private TableLayoutPanel menuTable;
        private PictureBox menuLogo;
        private bool showborder;

        public profile_hover(TableLayoutPanel loginTable, TableLayoutPanel menuTable, PictureBox menuLogo, ref bool showborder)
        {
            this.loginTable = loginTable;
            this.menuTable = menuTable;
            this.menuLogo = menuLogo;
            this.showborder = showborder;
        }

        public void ProfileHover(bool hover)
        {
            if (hover)
            {
                loginTable.BackColor = Color.FromArgb(211, 47, 47);
                loginTable.ForeColor = Color.White;
                menuTable.ForeColor = Color.Black;
                menuTable.BackColor = Color.Transparent;
                Rounded_borders.TableBorder(loginTable, 20);
                showborder = false; 
                menuTable.Invalidate();
                menuLogo.Image = Properties.Resources.gray_utensils;
            }
            else
            {
                loginTable.Region = null;
                loginTable.BackColor = Color.Transparent;
                loginTable.ForeColor = Color.Black;
                menuTable.ForeColor = Color.Black;
                menuTable.BackColor = Color.Firebrick;
                showborder = true; 
                menuTable.Invalidate();
                menuLogo.Image = Properties.Resources.white_utensils;
            }
        }
    }

    public class pizza_hover
    {
        private CustomButton mealsBtn;
        private Button pizzaBtn;
        private bool showBorder;

        public pizza_hover(CustomButton mealsBtn, Button pizzaBtn, ref bool showBorder) 
        {
            this.mealsBtn = mealsBtn;
            this.pizzaBtn = pizzaBtn;
            this.showBorder = showBorder;
        }

        public void pizzaHover(bool hover)
        {
            if (hover)
            {
                mealsBtn.BackColor = Color.Transparent;
                mealsBtn.ForeColor = Color.FromArgb(51, 51, 51);
                Rounded_borders.TableBorder(pizzaBtn, 20);
                pizzaBtn.BackColor = Color.FromArgb(111, 80, 71);
                pizzaBtn.ForeColor = Color.White;
                showBorder = false;
                mealsBtn.CustomImage = Properties.Resources.black_meals;
                mealsBtn.Invalidate();
            }
            else
            {
                pizzaBtn.Region = null;
                pizzaBtn.BackColor = Color.Transparent;
                pizzaBtn.ForeColor = Color.FromArgb(51, 51, 51);
                mealsBtn.ForeColor = Color.White;
                mealsBtn.BackColor = Color.FromArgb(111, 80, 71);
                showBorder = true;
                mealsBtn.CustomImage = Properties.Resources.white_meals;
                mealsBtn.Invalidate();
            }
        }


    }
}
