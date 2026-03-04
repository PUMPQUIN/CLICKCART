namespace PROJECT__1
{
    partial class LOGIN_FORM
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LOGIN_FORM));
            RESET_BUTTON = new Button();
            EMAIL_TEXT_BOX = new TextBox();
            PASSWORD_TEXT_BOX = new TextBox();
            imageList1 = new ImageList(components);
            colorDialog1 = new ColorDialog();
            panel1 = new Panel();
            EXIT_BUTTON = new Button();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            LOGIN_BUTTON = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // RESET_BUTTON
            // 
            RESET_BUTTON.BackColor = Color.Teal;
            RESET_BUTTON.BackgroundImageLayout = ImageLayout.Zoom;
            RESET_BUTTON.Location = new Point(331, 168);
            RESET_BUTTON.Name = "RESET_BUTTON";
            RESET_BUTTON.Size = new Size(80, 40);
            RESET_BUTTON.TabIndex = 1;
            RESET_BUTTON.Text = "RESET";
            RESET_BUTTON.UseVisualStyleBackColor = false;
            RESET_BUTTON.Click += RESET_BUTTON_Click;
            // 
            // EMAIL_TEXT_BOX
            // 
            EMAIL_TEXT_BOX.Anchor = AnchorStyles.None;
            EMAIL_TEXT_BOX.BackColor = SystemColors.ButtonHighlight;
            EMAIL_TEXT_BOX.Cursor = Cursors.IBeam;
            EMAIL_TEXT_BOX.ForeColor = SystemColors.InactiveCaption;
            EMAIL_TEXT_BOX.Location = new Point(142, 71);
            EMAIL_TEXT_BOX.Name = "EMAIL_TEXT_BOX";
            EMAIL_TEXT_BOX.Size = new Size(369, 27);
            EMAIL_TEXT_BOX.TabIndex = 2;
            EMAIL_TEXT_BOX.Text = "email";
            EMAIL_TEXT_BOX.TextChanged += EMAIL_TEXT_BOX_TextChanged;
            EMAIL_TEXT_BOX.Enter += EMAIL_TEXT_BOX_Enter;
            EMAIL_TEXT_BOX.Leave += EMAIL_TEXT_BOX_Leave;
            // 
            // PASSWORD_TEXT_BOX
            // 
            PASSWORD_TEXT_BOX.Anchor = AnchorStyles.None;
            PASSWORD_TEXT_BOX.BackColor = SystemColors.ButtonHighlight;
            PASSWORD_TEXT_BOX.Cursor = Cursors.IBeam;
            PASSWORD_TEXT_BOX.ForeColor = SystemColors.InactiveCaption;
            PASSWORD_TEXT_BOX.Location = new Point(142, 132);
            PASSWORD_TEXT_BOX.Name = "PASSWORD_TEXT_BOX";
            PASSWORD_TEXT_BOX.Size = new Size(369, 27);
            PASSWORD_TEXT_BOX.TabIndex = 3;
            PASSWORD_TEXT_BOX.Text = "password";
            PASSWORD_TEXT_BOX.TextChanged += PASSWORD_TEXT_BOX_TextChanged;
            PASSWORD_TEXT_BOX.Enter += PASSWORD_TEXT_BOX_Enter;
            PASSWORD_TEXT_BOX.Leave += PASSWORD_TEXT_BOX_Leave;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = SystemColors.Info;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(EXIT_BUTTON);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(LOGIN_BUTTON);
            panel1.Controls.Add(RESET_BUTTON);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(550, 225);
            panel1.TabIndex = 10;
            // 
            // EXIT_BUTTON
            // 
            EXIT_BUTTON.BackColor = Color.Teal;
            EXIT_BUTTON.ForeColor = SystemColors.ControlText;
            EXIT_BUTTON.Location = new Point(417, 168);
            EXIT_BUTTON.Name = "EXIT_BUTTON";
            EXIT_BUTTON.Size = new Size(80, 40);
            EXIT_BUTTON.TabIndex = 2;
            EXIT_BUTTON.Text = "EXIT";
            EXIT_BUTTON.UseVisualStyleBackColor = false;
            EXIT_BUTTON.Click += EXIT_BUTTON_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(25, 113);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(83, 40);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(25, 51);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(83, 40);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // LOGIN_BUTTON
            // 
            LOGIN_BUTTON.BackColor = Color.Teal;
            LOGIN_BUTTON.BackgroundImageLayout = ImageLayout.Zoom;
            LOGIN_BUTTON.ForeColor = SystemColors.ActiveCaptionText;
            LOGIN_BUTTON.Location = new Point(245, 168);
            LOGIN_BUTTON.Name = "LOGIN_BUTTON";
            LOGIN_BUTTON.Size = new Size(80, 40);
            LOGIN_BUTTON.TabIndex = 0;
            LOGIN_BUTTON.Text = "LOGIN";
            LOGIN_BUTTON.UseVisualStyleBackColor = false;
            LOGIN_BUTTON.Click += LOGIN_BUTTON_Click;
            // 
            // LOGIN_FORM
            // 
            AutoScaleDimensions = new SizeF(11F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(578, 249);
            ControlBox = false;
            Controls.Add(PASSWORD_TEXT_BOX);
            Controls.Add(EMAIL_TEXT_BOX);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Font = new Font("High Tower Text", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4, 3, 4, 3);
            Name = "LOGIN_FORM";
            Text = "LOGIN FORM";
            Load += LOGIN_FORM_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button RESET_BUTTON;
        private TextBox EMAIL_TEXT_BOX;
        private TextBox PASSWORD_TEXT_BOX;
        private ImageList imageList1;
        private ColorDialog colorDialog1;
        private Panel panel1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button LOGIN_BUTTON;
        private Button EXIT_BUTTON;
    }
}