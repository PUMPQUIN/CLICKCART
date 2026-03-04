namespace PROJECT__1
{
    partial class EMAIL_FORM
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EMAIL_FORM));
            TITLE_LABEL = new Label();
            ADD_TO_CART_BUTTON = new Button();
            CALCULATOR_BUTTON = new Button();
            LOGOUT_BUTTON = new Button();
            pictureBox1 = new PictureBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            EXIT_BUTTON = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // TITLE_LABEL
            // 
            TITLE_LABEL.Anchor = AnchorStyles.None;
            TITLE_LABEL.BackColor = Color.Transparent;
            TITLE_LABEL.FlatStyle = FlatStyle.Popup;
            TITLE_LABEL.Font = new Font("Elephant", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TITLE_LABEL.ForeColor = Color.Transparent;
            TITLE_LABEL.Image = (Image)resources.GetObject("TITLE_LABEL.Image");
            TITLE_LABEL.Location = new Point(191, 82);
            TITLE_LABEL.Name = "TITLE_LABEL";
            TITLE_LABEL.Size = new Size(720, 480);
            TITLE_LABEL.TabIndex = 0;
            TITLE_LABEL.TextAlign = ContentAlignment.MiddleCenter;
            TITLE_LABEL.Click += TITLE_LABEL_Click;
            // 
            // ADD_TO_CART_BUTTON
            // 
            ADD_TO_CART_BUTTON.Anchor = AnchorStyles.None;
            ADD_TO_CART_BUTTON.AutoEllipsis = true;
            ADD_TO_CART_BUTTON.BackColor = Color.White;
            ADD_TO_CART_BUTTON.BackgroundImage = (Image)resources.GetObject("ADD_TO_CART_BUTTON.BackgroundImage");
            ADD_TO_CART_BUTTON.BackgroundImageLayout = ImageLayout.Zoom;
            ADD_TO_CART_BUTTON.Cursor = Cursors.Hand;
            ADD_TO_CART_BUTTON.Font = new Font("Arial Unicode MS", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ADD_TO_CART_BUTTON.ForeColor = Color.Black;
            ADD_TO_CART_BUTTON.Location = new Point(11, 11);
            ADD_TO_CART_BUTTON.Name = "ADD_TO_CART_BUTTON";
            ADD_TO_CART_BUTTON.Size = new Size(200, 100);
            ADD_TO_CART_BUTTON.TabIndex = 1;
            ADD_TO_CART_BUTTON.UseVisualStyleBackColor = false;
            ADD_TO_CART_BUTTON.Click += START_BUTTON_Click;
            // 
            // CALCULATOR_BUTTON
            // 
            CALCULATOR_BUTTON.Anchor = AnchorStyles.None;
            CALCULATOR_BUTTON.BackColor = Color.White;
            CALCULATOR_BUTTON.BackgroundImage = (Image)resources.GetObject("CALCULATOR_BUTTON.BackgroundImage");
            CALCULATOR_BUTTON.BackgroundImageLayout = ImageLayout.Zoom;
            CALCULATOR_BUTTON.Cursor = Cursors.Hand;
            CALCULATOR_BUTTON.Font = new Font("Cooper Black", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CALCULATOR_BUTTON.ForeColor = Color.Black;
            CALCULATOR_BUTTON.Location = new Point(11, 117);
            CALCULATOR_BUTTON.Name = "CALCULATOR_BUTTON";
            CALCULATOR_BUTTON.Size = new Size(200, 100);
            CALCULATOR_BUTTON.TabIndex = 2;
            CALCULATOR_BUTTON.UseVisualStyleBackColor = false;
            CALCULATOR_BUTTON.Click += CANCEL_BUTTON_Click;
            // 
            // LOGOUT_BUTTON
            // 
            LOGOUT_BUTTON.Anchor = AnchorStyles.None;
            LOGOUT_BUTTON.BackColor = Color.White;
            LOGOUT_BUTTON.BackgroundImage = (Image)resources.GetObject("LOGOUT_BUTTON.BackgroundImage");
            LOGOUT_BUTTON.BackgroundImageLayout = ImageLayout.Zoom;
            LOGOUT_BUTTON.Cursor = Cursors.Hand;
            LOGOUT_BUTTON.Font = new Font("Cooper Black", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LOGOUT_BUTTON.ForeColor = Color.Black;
            LOGOUT_BUTTON.ImageAlign = ContentAlignment.BottomRight;
            LOGOUT_BUTTON.Location = new Point(969, 620);
            LOGOUT_BUTTON.Name = "LOGOUT_BUTTON";
            LOGOUT_BUTTON.Size = new Size(80, 40);
            LOGOUT_BUTTON.TabIndex = 3;
            LOGOUT_BUTTON.UseVisualStyleBackColor = false;
            LOGOUT_BUTTON.Click += LOGOUT_BUTTON_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(901, 82);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // EXIT_BUTTON
            // 
            EXIT_BUTTON.Anchor = AnchorStyles.None;
            EXIT_BUTTON.Font = new Font("Bell MT", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EXIT_BUTTON.ForeColor = Color.Black;
            EXIT_BUTTON.Location = new Point(11, 627);
            EXIT_BUTTON.Name = "EXIT_BUTTON";
            EXIT_BUTTON.Size = new Size(94, 29);
            EXIT_BUTTON.TabIndex = 5;
            EXIT_BUTTON.Text = "EXIT";
            EXIT_BUTTON.UseVisualStyleBackColor = true;
            EXIT_BUTTON.Click += EXIT_BUTTON_Click;
            // 
            // EMAIL_FORM
            // 
            AutoScaleDimensions = new SizeF(10F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1058, 669);
            ControlBox = false;
            Controls.Add(EXIT_BUTTON);
            Controls.Add(pictureBox1);
            Controls.Add(LOGOUT_BUTTON);
            Controls.Add(CALCULATOR_BUTTON);
            Controls.Add(ADD_TO_CART_BUTTON);
            Controls.Add(TITLE_LABEL);
            DoubleBuffered = true;
            Font = new Font("MS UI Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.Aqua;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "EMAIL_FORM";
            StartPosition = FormStartPosition.Manual;
            Text = "EMAIL FORM";
            Load += EMAIL_FORM_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label TITLE_LABEL;
        private Button ADD_TO_CART_BUTTON;
        private Button CALCULATOR_BUTTON;
        private Button LOGOUT_BUTTON;
        private PictureBox pictureBox1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button EXIT_BUTTON;
    }
}
