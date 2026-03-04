namespace PROJECT__1
{
    partial class CLICKCART_FORM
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CLICKCART_FORM));
            ORDER_TAB_FORM = new TabControl();
            TAB_PAGE_1 = new TabPage();
            CLICKART_PICTURE_BOX = new PictureBox();
            EXIT_BUTTON = new Button();
            NEW_ORDER_BUTTON = new Button();
            ITEMS_ORDERED_LABEL = new Label();
            ADD_TO_ORDER_BUTTON = new Button();
            DOMAIN_UP_DOWN_PRODUCT = new DomainUpDown();
            ORDER_ADDRESS_LABEL = new Label();
            ORDER_ADDRESS_TEXT_BOX = new TextBox();
            TAB_PAGE_2 = new TabPage();
            CHECK_OUT_BUTTON = new Button();
            PRODUCT_RESET_BUTTON = new Button();
            CHECK_LIST_BOX = new CheckedListBox();
            TOTAL_COST_LABEL = new Label();
            TAB_PAGE_3 = new TabPage();
            MAILING_LABEL_TEXT_BOX = new TextBox();
            ORDER_TAB_FORM.SuspendLayout();
            TAB_PAGE_1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CLICKART_PICTURE_BOX).BeginInit();
            TAB_PAGE_2.SuspendLayout();
            TAB_PAGE_3.SuspendLayout();
            SuspendLayout();
            // 
            // ORDER_TAB_FORM
            // 
            ORDER_TAB_FORM.Controls.Add(TAB_PAGE_1);
            ORDER_TAB_FORM.Controls.Add(TAB_PAGE_2);
            ORDER_TAB_FORM.Controls.Add(TAB_PAGE_3);
            ORDER_TAB_FORM.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ORDER_TAB_FORM.Location = new Point(12, 19);
            ORDER_TAB_FORM.Name = "ORDER_TAB_FORM";
            ORDER_TAB_FORM.SelectedIndex = 0;
            ORDER_TAB_FORM.Size = new Size(764, 419);
            ORDER_TAB_FORM.TabIndex = 0;
            ORDER_TAB_FORM.SelectedIndexChanged += TAB_SHOPPING_CART_SELECTED_INDEX_CHANGED;
            // 
            // TAB_PAGE_1
            // 
            TAB_PAGE_1.Controls.Add(CLICKART_PICTURE_BOX);
            TAB_PAGE_1.Controls.Add(EXIT_BUTTON);
            TAB_PAGE_1.Controls.Add(NEW_ORDER_BUTTON);
            TAB_PAGE_1.Controls.Add(ITEMS_ORDERED_LABEL);
            TAB_PAGE_1.Controls.Add(ADD_TO_ORDER_BUTTON);
            TAB_PAGE_1.Controls.Add(DOMAIN_UP_DOWN_PRODUCT);
            TAB_PAGE_1.Controls.Add(ORDER_ADDRESS_LABEL);
            TAB_PAGE_1.Controls.Add(ORDER_ADDRESS_TEXT_BOX);
            TAB_PAGE_1.Location = new Point(4, 30);
            TAB_PAGE_1.Name = "TAB_PAGE_1";
            TAB_PAGE_1.Padding = new Padding(3);
            TAB_PAGE_1.Size = new Size(756, 385);
            TAB_PAGE_1.TabIndex = 0;
            TAB_PAGE_1.Text = "ORDER FORM";
            TAB_PAGE_1.UseVisualStyleBackColor = true;
            TAB_PAGE_1.Click += TAB_PAGE_1_Click;
            // 
            // CLICKART_PICTURE_BOX
            // 
            CLICKART_PICTURE_BOX.Image = (Image)resources.GetObject("CLICKART_PICTURE_BOX.Image");
            CLICKART_PICTURE_BOX.Location = new Point(608, 2);
            CLICKART_PICTURE_BOX.Name = "CLICKART_PICTURE_BOX";
            CLICKART_PICTURE_BOX.Size = new Size(123, 55);
            CLICKART_PICTURE_BOX.SizeMode = PictureBoxSizeMode.Zoom;
            CLICKART_PICTURE_BOX.TabIndex = 7;
            CLICKART_PICTURE_BOX.TabStop = false;
            // 
            // EXIT_BUTTON
            // 
            EXIT_BUTTON.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EXIT_BUTTON.Location = new Point(378, 303);
            EXIT_BUTTON.Name = "EXIT_BUTTON";
            EXIT_BUTTON.Size = new Size(80, 29);
            EXIT_BUTTON.TabIndex = 6;
            EXIT_BUTTON.Text = "Exit";
            EXIT_BUTTON.UseVisualStyleBackColor = true;
            EXIT_BUTTON.Click += EXIT_BUTTON_Click;
            // 
            // NEW_ORDER_BUTTON
            // 
            NEW_ORDER_BUTTON.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NEW_ORDER_BUTTON.Location = new Point(501, 303);
            NEW_ORDER_BUTTON.Name = "NEW_ORDER_BUTTON";
            NEW_ORDER_BUTTON.Size = new Size(101, 29);
            NEW_ORDER_BUTTON.TabIndex = 5;
            NEW_ORDER_BUTTON.Text = "New Cart";
            NEW_ORDER_BUTTON.UseVisualStyleBackColor = true;
            NEW_ORDER_BUTTON.Click += NEW_ORDER_BUTTON_Click;
            // 
            // ITEMS_ORDERED_LABEL
            // 
            ITEMS_ORDERED_LABEL.BackColor = Color.PowderBlue;
            ITEMS_ORDERED_LABEL.BorderStyle = BorderStyle.Fixed3D;
            ITEMS_ORDERED_LABEL.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ITEMS_ORDERED_LABEL.Location = new Point(342, 58);
            ITEMS_ORDERED_LABEL.Name = "ITEMS_ORDERED_LABEL";
            ITEMS_ORDERED_LABEL.Size = new Size(389, 232);
            ITEMS_ORDERED_LABEL.TabIndex = 4;
            ITEMS_ORDERED_LABEL.Text = "Items Ordered: 0";
            ITEMS_ORDERED_LABEL.Click += ITEMS_ORDERED_LABEL_Click;
            // 
            // ADD_TO_ORDER_BUTTON
            // 
            ADD_TO_ORDER_BUTTON.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ADD_TO_ORDER_BUTTON.Location = new Point(608, 303);
            ADD_TO_ORDER_BUTTON.Name = "ADD_TO_ORDER_BUTTON";
            ADD_TO_ORDER_BUTTON.Size = new Size(123, 29);
            ADD_TO_ORDER_BUTTON.TabIndex = 3;
            ADD_TO_ORDER_BUTTON.Text = "Add to Cart";
            ADD_TO_ORDER_BUTTON.UseVisualStyleBackColor = true;
            ADD_TO_ORDER_BUTTON.Click += ADD_TO_ORDER_BUTTON_Click;
            // 
            // DOMAIN_UP_DOWN_PRODUCT
            // 
            DOMAIN_UP_DOWN_PRODUCT.BackColor = SystemColors.Info;
            DOMAIN_UP_DOWN_PRODUCT.Location = new Point(24, 305);
            DOMAIN_UP_DOWN_PRODUCT.Name = "DOMAIN_UP_DOWN_PRODUCT";
            DOMAIN_UP_DOWN_PRODUCT.Size = new Size(312, 28);
            DOMAIN_UP_DOWN_PRODUCT.TabIndex = 2;
            // 
            // ORDER_ADDRESS_LABEL
            // 
            ORDER_ADDRESS_LABEL.AutoSize = true;
            ORDER_ADDRESS_LABEL.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ORDER_ADDRESS_LABEL.Location = new Point(24, 19);
            ORDER_ADDRESS_LABEL.Name = "ORDER_ADDRESS_LABEL";
            ORDER_ADDRESS_LABEL.Size = new Size(130, 21);
            ORDER_ADDRESS_LABEL.TabIndex = 1;
            ORDER_ADDRESS_LABEL.Text = "Order Address";
            ORDER_ADDRESS_LABEL.Click += ORDER_ADDRESS_LABEL_Click;
            // 
            // ORDER_ADDRESS_TEXT_BOX
            // 
            ORDER_ADDRESS_TEXT_BOX.BackColor = SystemColors.Info;
            ORDER_ADDRESS_TEXT_BOX.Location = new Point(24, 58);
            ORDER_ADDRESS_TEXT_BOX.Multiline = true;
            ORDER_ADDRESS_TEXT_BOX.Name = "ORDER_ADDRESS_TEXT_BOX";
            ORDER_ADDRESS_TEXT_BOX.Size = new Size(312, 232);
            ORDER_ADDRESS_TEXT_BOX.TabIndex = 0;
            ORDER_ADDRESS_TEXT_BOX.TextChanged += ORDER_ADDRESS_TEXT_BOX_TextChanged;
            // 
            // TAB_PAGE_2
            // 
            TAB_PAGE_2.Controls.Add(CHECK_OUT_BUTTON);
            TAB_PAGE_2.Controls.Add(PRODUCT_RESET_BUTTON);
            TAB_PAGE_2.Controls.Add(CHECK_LIST_BOX);
            TAB_PAGE_2.Controls.Add(TOTAL_COST_LABEL);
            TAB_PAGE_2.Location = new Point(4, 30);
            TAB_PAGE_2.Name = "TAB_PAGE_2";
            TAB_PAGE_2.Padding = new Padding(3);
            TAB_PAGE_2.Size = new Size(756, 385);
            TAB_PAGE_2.TabIndex = 1;
            TAB_PAGE_2.Text = "SHOPPING CART";
            TAB_PAGE_2.UseVisualStyleBackColor = true;
            // 
            // CHECK_OUT_BUTTON
            // 
            CHECK_OUT_BUTTON.Location = new Point(603, 254);
            CHECK_OUT_BUTTON.Name = "CHECK_OUT_BUTTON";
            CHECK_OUT_BUTTON.Size = new Size(111, 29);
            CHECK_OUT_BUTTON.TabIndex = 4;
            CHECK_OUT_BUTTON.Text = "Check Out";
            CHECK_OUT_BUTTON.UseVisualStyleBackColor = true;
            CHECK_OUT_BUTTON.Click += CHECK_OUT_BUTTON_Click;
            // 
            // PRODUCT_RESET_BUTTON
            // 
            PRODUCT_RESET_BUTTON.Location = new Point(489, 254);
            PRODUCT_RESET_BUTTON.Name = "PRODUCT_RESET_BUTTON";
            PRODUCT_RESET_BUTTON.Size = new Size(94, 29);
            PRODUCT_RESET_BUTTON.TabIndex = 3;
            PRODUCT_RESET_BUTTON.Text = "Reset";
            PRODUCT_RESET_BUTTON.UseVisualStyleBackColor = true;
            PRODUCT_RESET_BUTTON.Click += PRODUCT_RESET_BUTTON_Click;
            // 
            // CHECK_LIST_BOX
            // 
            CHECK_LIST_BOX.BackColor = SystemColors.Info;
            CHECK_LIST_BOX.BorderStyle = BorderStyle.None;
            CHECK_LIST_BOX.FormattingEnabled = true;
            CHECK_LIST_BOX.Location = new Point(35, 41);
            CHECK_LIST_BOX.Name = "CHECK_LIST_BOX";
            CHECK_LIST_BOX.Size = new Size(317, 299);
            CHECK_LIST_BOX.TabIndex = 2;
            CHECK_LIST_BOX.SelectedIndexChanged += CHECK_LIST_BOX_SelectedIndexChanged;
            // 
            // TOTAL_COST_LABEL
            // 
            TOTAL_COST_LABEL.BackColor = Color.Gold;
            TOTAL_COST_LABEL.BorderStyle = BorderStyle.Fixed3D;
            TOTAL_COST_LABEL.Location = new Point(489, 302);
            TOTAL_COST_LABEL.Name = "TOTAL_COST_LABEL";
            TOTAL_COST_LABEL.Size = new Size(225, 47);
            TOTAL_COST_LABEL.TabIndex = 1;
            TOTAL_COST_LABEL.Text = "Total Cost:";
            TOTAL_COST_LABEL.TextAlign = ContentAlignment.MiddleLeft;
            TOTAL_COST_LABEL.Click += TOTAL_COST_LABEL_Click;
            // 
            // TAB_PAGE_3
            // 
            TAB_PAGE_3.Controls.Add(MAILING_LABEL_TEXT_BOX);
            TAB_PAGE_3.Location = new Point(4, 30);
            TAB_PAGE_3.Name = "TAB_PAGE_3";
            TAB_PAGE_3.Size = new Size(756, 385);
            TAB_PAGE_3.TabIndex = 0;
            TAB_PAGE_3.Text = "MAILING LABEL";
            TAB_PAGE_3.UseVisualStyleBackColor = true;
            // 
            // MAILING_LABEL_TEXT_BOX
            // 
            MAILING_LABEL_TEXT_BOX.BackColor = SystemColors.Info;
            MAILING_LABEL_TEXT_BOX.Enabled = false;
            MAILING_LABEL_TEXT_BOX.Location = new Point(34, 25);
            MAILING_LABEL_TEXT_BOX.Multiline = true;
            MAILING_LABEL_TEXT_BOX.Name = "MAILING_LABEL_TEXT_BOX";
            MAILING_LABEL_TEXT_BOX.Size = new Size(680, 291);
            MAILING_LABEL_TEXT_BOX.TabIndex = 0;
            // 
            // CLICKCART_FORM
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(ORDER_TAB_FORM);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CLICKCART_FORM";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CLICKCART FORM";
            TransparencyKey = Color.White;
            Load += STORE_FORM_Load;
            ORDER_TAB_FORM.ResumeLayout(false);
            TAB_PAGE_1.ResumeLayout(false);
            TAB_PAGE_1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CLICKART_PICTURE_BOX).EndInit();
            TAB_PAGE_2.ResumeLayout(false);
            TAB_PAGE_3.ResumeLayout(false);
            TAB_PAGE_3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl ORDER_TAB_FORM;
        private TabPage TAB_PAGE_1;
        private TabPage TAB_PAGE_2;
        private TabPage TAB_PAGE_3;
        private Label ORDER_ADDRESS_LABEL;
        private TextBox ORDER_ADDRESS_TEXT_BOX;
        private Button ADD_TO_ORDER_BUTTON;
        private DomainUpDown DOMAIN_UP_DOWN_PRODUCT;
        private Button NEW_ORDER_BUTTON;
        private Label ITEMS_ORDERED_LABEL;
        private Button EXIT_BUTTON;
        private Label TOTAL_COST_LABEL;
        private TextBox MAILING_LABEL_TEXT_BOX;
        private CheckedListBox CHECK_LIST_BOX;
        private Button PRODUCT_RESET_BUTTON;
        private Button CHECK_OUT_BUTTON;
        private PictureBox CLICKART_PICTURE_BOX;
    }
}