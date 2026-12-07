namespace IT_Help_Desk
{
    partial class TicketForm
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
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            button1 = new Button();
            label4 = new Label();
            label5 = new Label();
            comboBox1 = new ComboBox();
            menuStrip1 = new MenuStrip();
            helpToolStripMenuItem = new ToolStripMenuItem();
            labelTicketType = new Label();
            comboTicketType = new ComboBox();
            BTN_signout = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.AliceBlue;
            label1.Location = new Point(43, 106);
            label1.Name = "label1";
            label1.Size = new Size(48, 19);
            label1.TabIndex = 0;
            label1.Text = "Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.AliceBlue;
            label2.Location = new Point(32, 186);
            label2.Name = "label2";
            label2.Size = new Size(86, 19);
            label2.TabIndex = 1;
            label2.Text = "Department:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(97, 102);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(209, 23);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(124, 182);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(209, 23);
            textBox2.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.AliceBlue;
            label3.Location = new Point(32, 240);
            label3.Name = "label3";
            label3.Size = new Size(151, 19);
            label3.TabIndex = 4;
            label3.Text = "Describe your problem:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(32, 268);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.ScrollBars = ScrollBars.Vertical;
            textBox3.Size = new Size(374, 170);
            textBox3.TabIndex = 5;
            // 
            // button1
            // 
            button1.Location = new Point(446, 344);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "Submit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ActiveCaption;
            label4.BorderStyle = BorderStyle.Fixed3D;
            label4.FlatStyle = FlatStyle.Flat;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(327, 47);
            label4.Name = "label4";
            label4.Size = new Size(242, 23);
            label4.TabIndex = 7;
            label4.Text = "Please fill out the prompts below.";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.AliceBlue;
            label5.Location = new Point(487, 106);
            label5.Name = "label5";
            label5.Size = new Size(110, 19);
            label5.TabIndex = 8;
            label5.Text = "Severity of issue:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Low", "Moderate", "High", "Critical" });
            comboBox1.Location = new Point(487, 124);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(140, 23);
            comboBox1.TabIndex = 9;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(872, 24);
            menuStrip1.TabIndex = 10;
            menuStrip1.Text = "menuStrip1";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "Help";
            helpToolStripMenuItem.Click += helpToolStripMenuItem_Click;
            // 
            // labelTicketType
            // 
            labelTicketType.AutoSize = true;
            labelTicketType.BackColor = Color.Transparent;
            labelTicketType.Font = new Font("Segoe UI", 10F);
            labelTicketType.ForeColor = Color.AliceBlue;
            labelTicketType.Location = new Point(701, 106);
            labelTicketType.Name = "labelTicketType";
            labelTicketType.Size = new Size(83, 19);
            labelTicketType.TabIndex = 11;
            labelTicketType.Text = "Ticket Type: ";
            // 
            // comboTicketType
            // 
            comboTicketType.FormattingEnabled = true;
            comboTicketType.Location = new Point(701, 124);
            comboTicketType.Margin = new Padding(3, 2, 3, 2);
            comboTicketType.Name = "comboTicketType";
            comboTicketType.Size = new Size(133, 23);
            comboTicketType.TabIndex = 12;
            // 
            // BTN_signout
            // 
            BTN_signout.Location = new Point(720, 365);
            BTN_signout.Name = "BTN_signout";
            BTN_signout.Size = new Size(114, 57);
            BTN_signout.TabIndex = 13;
            BTN_signout.Text = "Sign Out";
            BTN_signout.UseVisualStyleBackColor = true;
            BTN_signout.Click += BTN_signout_Click;
            // 
            // TicketForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.istockphoto_2148659111_612x612;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(872, 450);
            Controls.Add(BTN_signout);
            Controls.Add(comboTicketType);
            Controls.Add(labelTicketType);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "TicketForm";
            Text = "Problem Ticket";
            FormClosed += TicketForm_FormClosed;
            Load += TicketForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox3;
        private Button button1;
        private Label label4;
        private Label label5;
        private ComboBox comboBox1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem helpToolStripMenuItem;
		private Label labelTicketType;
		private ComboBox comboTicketType;
        private Button BTN_signout;
    }
}