using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJECT__1
{
    public partial class CLICKCART_FORM : Form
    {
        public CLICKCART_FORM()
        {
            InitializeComponent();
        }

        int Items_Ordered;
        const int Number_Of_Products = 10;
        PRODUCT[] products = new PRODUCT[Number_Of_Products];

        private void STORE_FORM_Load(object sender, EventArgs e)
        {
            products[0] = new PRODUCT(" NITRO 5 LAPTOP", 51990);
            products[1] = new PRODUCT(" TECNO POVA 2 PHONE", 7999);
            products[2] = new PRODUCT(" XIAOMI E88 PRO DRONE", 1225);
            products[3] = new PRODUCT(" 32 INCHES LG TV", 16350);
            products[4] = new PRODUCT(" EVEREST REFRIGIRATOR", 14600);
            products[5] = new PRODUCT(" ARDUINO UNO R3 FULL KIT", 1480);
            products[6] = new PRODUCT(" RECHARGEABLE AA BATTERY", 85);
            products[7] = new PRODUCT(" RAZOR MOUSE", 3450);
            products[8] = new PRODUCT(" RGB KEYBOARD", 6450);
            products[9] = new PRODUCT(" SAMSUNG SSD", 6500);

            for (int i = 0; i < Number_Of_Products; i++)
            {
                DOMAIN_UP_DOWN_PRODUCT.Items.Add(products[i].Description);
            }
            DOMAIN_UP_DOWN_PRODUCT.SelectedIndex = 0;
        }

        private void EXIT_BUTTON_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void NEW_ORDER_BUTTON_Click(object sender, EventArgs e)
        {
            ORDER_ADDRESS_TEXT_BOX.Text = "";
            Items_Ordered = 0;
            ITEMS_ORDERED_LABEL.Text = "ITEMS ORDERED: 0";

            for (int i = 0; i < Number_Of_Products; i++)
            {
                products[i].Number_Ordered = 0;
            }

            DOMAIN_UP_DOWN_PRODUCT.SelectedIndex = 0;
            CHECK_LIST_BOX.Items.Clear(); 
            TOTAL_COST_LABEL.Text = "TOTAL COST";
            MAILING_LABEL_TEXT_BOX.Text = "";
        }

        private void ADD_TO_ORDER_BUTTON_Click(object sender, EventArgs e)
        {
            products[DOMAIN_UP_DOWN_PRODUCT.SelectedIndex].Number_Ordered++;
            Items_Ordered++;
            ITEMS_ORDERED_LABEL.Text = "ITEMS ORDERED: " + Items_Ordered.ToString();
        }

        private void TAB_SHOPPING_CART_SELECTED_INDEX_CHANGED(object sender, EventArgs e)
        {
            switch (ORDER_TAB_FORM.SelectedIndex)
            {
                case 1:
                    if (Items_Ordered == 0)
                    {
                        MessageBox.Show("No items were ordered", "Invalid Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ORDER_TAB_FORM.SelectedIndex = 0;
                    }
                    else
                    {
                        double Total_Cost = 0;
                        CHECK_LIST_BOX.Items.Clear();
                        for (int i = 0; i < Number_Of_Products; i++)
                        {
                            if (products[i].Number_Ordered != 0)
                            {
                                CHECK_LIST_BOX.Items.Add(products[i].Number_Ordered.ToString() + " " + products[i].Description);
                                Total_Cost += products[i].Cost * products[i].Number_Ordered;
                            }
                        }

                        TOTAL_COST_LABEL.Text = "TOTAL COST: " + ((int)Total_Cost).ToString() + "PHP";
                    }
                    break;
                case 2:
                    if (ORDER_ADDRESS_TEXT_BOX.Text == "")
                    {
                        MessageBox.Show("No address was entered", "Invalid Address", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ORDER_TAB_FORM.SelectedIndex = 0;
                        ORDER_ADDRESS_TEXT_BOX.Focus();
                    }
                    else
                    {
                        string address = ORDER_ADDRESS_TEXT_BOX.Text;
                        MAILING_LABEL_TEXT_BOX.Text = address;
                    }
                    break;
            }
        }

        private void ORDER_ADDRESS_LABEL_Click(object sender, EventArgs e)
        {

        }

        private void ORDER_ADDRESS_TEXT_BOX_TextChanged(object sender, EventArgs e)
        {

        }

        private void TAB_PAGE_1_Click(object sender, EventArgs e)
        {

        }

        private void PRODUCT_LIST_BOX_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TOTAL_COST_LABEL_Click(object sender, EventArgs e)
        {

        }

        private void CHECK_LIST_BOX_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = CHECK_LIST_BOX.SelectedIndex;
            if (index >= 0 && index < Number_Of_Products)
            {
                if (products[index].Number_Ordered > 0)
                {
                    products[index].Number_Ordered--;
                    Items_Ordered--;
                    ITEMS_ORDERED_LABEL.Text = "ITEMS ORDERED: " + Items_Ordered.ToString();
                }

                
                double Total_Cost = 0;
                CHECK_LIST_BOX.Items.Clear();
                for (int i = 0; i < Number_Of_Products; i++)
                {
                    if (products[i].Number_Ordered != 0)
                    {
                        CHECK_LIST_BOX.Items.Add(products[i].Number_Ordered.ToString() + " " + products[i].Description);
                        Total_Cost += products[i].Cost * products[i].Number_Ordered;
                    }
                }

                
                TOTAL_COST_LABEL.Text = "TOTAL COST: " + Math.Max((int)Total_Cost, 0).ToString() + "PHP";
            }
        }

        private void PRODUCT_RESET_BUTTON_Click(object sender, EventArgs e)
        {
            
            for (int i = 0; i < Number_Of_Products; i++)
            {
                products[i].Number_Ordered = 0;
            }

            
            CHECK_LIST_BOX.Items.Clear();
            ITEMS_ORDERED_LABEL.Text = "ITEMS ORDERED: 0";
            TOTAL_COST_LABEL.Text = "TOTAL COST: 0PHP";
            Items_Ordered = 0;

        }

        private void ITEMS_ORDERED_LABEL_Click(object sender, EventArgs e)
        {

        }

        private void CHECK_OUT_BUTTON_Click(object sender, EventArgs e)
        {
            // Check if there are items ordered
            if (Items_Ordered == 0)
            {
                MessageBox.Show("No items were ordered. Please add items to your order before checking out.",
                    "No Items Ordered", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Exit the event handler without proceeding further
            }

            // Check if ORDER_ADDRESS_TEXT_BOX is empty
            if (string.IsNullOrWhiteSpace(ORDER_ADDRESS_TEXT_BOX.Text))
            {
                MessageBox.Show("Please enter your address before checking out.", "Address Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Exit the event handler without proceeding further
            }

            // Display a success message and clear the items in the CHECK_LIST_BOX
            MessageBox.Show("You have successfully checked out the products!", "Checkout Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear the items in the CHECK_LIST_BOX
            CHECK_LIST_BOX.Items.Clear();

            // Reset the number of ordered items for each product to zero
            for (int i = 0; i < Number_Of_Products; i++)
            {
                products[i].Number_Ordered = 0;
            }

            // Reset total cost label and items ordered count
            ITEMS_ORDERED_LABEL.Text = "ITEMS ORDERED: 0";
            TOTAL_COST_LABEL.Text = "TOTAL COST: 0PHP";
            Items_Ordered = 0;

            // Clear the address and other information fields
            ORDER_ADDRESS_TEXT_BOX.Text = "";
        }
    }
}