namespace IT_Help_Desk
{
    partial class AdminForm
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
            listBox1 = new ListBox();
            button1 = new Button();
            listBox2 = new ListBox();
            label1 = new Label();
            label2 = new Label();
            button2 = new Button();
            label3 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
            DeleteTicketButton = new Button();
            button3 = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.HorizontalScrollbar = true;
            listBox1.Items.AddRange(new object[] { "fdsfvds", "sdfgdfs", "gdfgdfg" });
            listBox1.Location = new Point(17, 140);
            listBox1.Margin = new Padding(4, 5, 4, 5);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(414, 379);
            listBox1.TabIndex = 0;
            listBox1.MouseClick += listBox1_MouseClick;
            listBox1.SelectedIndexChanged += ListBoxSelectedTicketHandler;
            listBox1.MouseDoubleClick += listBox1_MouseDoubleClick;
            // 
            // button1
            // 
            button1.Location = new Point(501, 302);
            button1.Margin = new Padding(4, 5, 4, 5);
            button1.Name = "button1";
            button1.Size = new Size(147, 55);
            button1.TabIndex = 1;
            button1.Text = "Close >>>";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.HorizontalScrollbar = true;
            listBox2.Items.AddRange(new object[] { "dfgdfg", "dfgdfg", "dfgdfg" });
            listBox2.Location = new Point(710, 140);
            listBox2.Margin = new Padding(4, 5, 4, 5);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(414, 379);
            listBox2.TabIndex = 2;
            listBox2.MouseClick += listBox2_MouseClick;
            listBox2.SelectedIndexChanged += ListBoxSelectedTicketHandler;
            listBox2.MouseDoubleClick += listBox2_MouseDoubleClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Lime;
            label1.Location = new Point(17, 83);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(84, 38);
            label1.TabIndex = 3;
            label1.Text = "Open";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(710, 83);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(97, 38);
            label2.TabIndex = 4;
            label2.Text = "Closed";
            // 
            // button2
            // 
            button2.Location = new Point(303, 620);
            button2.Margin = new Padding(4, 5, 4, 5);
            button2.Name = "button2";
            button2.Size = new Size(147, 52);
            button2.TabIndex = 5;
            button2.Text = "Change";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 578);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(125, 25);
            label3.TabIndex = 6;
            label3.Text = "Set priority to:";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(154, 578);
            radioButton1.Margin = new Padding(4, 5, 4, 5);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(69, 29);
            radioButton1.TabIndex = 7;
            radioButton1.TabStop = true;
            radioButton1.Text = "Low";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(154, 620);
            radioButton2.Margin = new Padding(4, 5, 4, 5);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(114, 29);
            radioButton2.TabIndex = 8;
            radioButton2.TabStop = true;
            radioButton2.Text = "Moderate";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(154, 662);
            radioButton3.Margin = new Padding(4, 5, 4, 5);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(75, 29);
            radioButton3.TabIndex = 9;
            radioButton3.TabStop = true;
            radioButton3.Text = "High";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(154, 698);
            radioButton4.Margin = new Padding(4, 5, 4, 5);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(89, 29);
            radioButton4.TabIndex = 10;
            radioButton4.TabStop = true;
            radioButton4.Text = "Critical";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // DeleteTicketButton
            // 
            DeleteTicketButton.Location = new Point(474, 367);
            DeleteTicketButton.Margin = new Padding(4, 5, 4, 5);
            DeleteTicketButton.Name = "DeleteTicketButton";
            DeleteTicketButton.Size = new Size(200, 55);
            DeleteTicketButton.TabIndex = 11;
            DeleteTicketButton.Text = "Delete Ticket";
            DeleteTicketButton.UseVisualStyleBackColor = true;
            DeleteTicketButton.Visible = false;
            DeleteTicketButton.Click += DeleteTicketButton_Click;
            // 
            // button3
            // 
            button3.Location = new Point(807, 630);
            button3.Margin = new Padding(4, 3, 4, 3);
            button3.Name = "button3";
            button3.Size = new Size(216, 42);
            button3.TabIndex = 12;
            button3.Text = "User Panel";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(578, 716);
            label4.Name = "label4";
            label4.Size = new Size(474, 21);
            label4.TabIndex = 13;
            label4.Text = "All changes to ticket status are subject approval from Management.";
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Menu;
            ClientSize = new Size(1143, 750);
            Controls.Add(label4);
            Controls.Add(button3);
            Controls.Add(DeleteTicketButton);
            Controls.Add(radioButton4);
            Controls.Add(radioButton3);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(listBox2);
            Controls.Add(button1);
            Controls.Add(listBox1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "AdminForm";
            Text = "Tech Form";
            FormClosed += AdminForm_FormClosed;
            Load += AdminForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        /*        private void InitializeComponent()
                {
                    listBox1 = new ListBox();
                    button1 = new Button();
                    listBox2 = new ListBox();
                    label1 = new Label();
                    label2 = new Label();
                    button2 = new Button();
                    label3 = new Label();
                    radioButton1 = new RadioButton();
                    radioButton2 = new RadioButton();
                    radioButton3 = new RadioButton();
                    radioButton4 = new RadioButton();
                    DeleteTicketButton = new Button();
                    button3 = new Button();
                    SuspendLayout();
                    // 
                    // listBox1
                    // 
                    listBox1.FormattingEnabled = true;
                    listBox1.HorizontalScrollbar = true;
                    listBox1.Items.AddRange(new object[] { "fdsfvds", "sdfgdfs", "gdfgdfg" });
                    listBox1.Location = new Point(12, 84);
                    listBox1.Name = "listBox1";
                    listBox1.Size = new Size(291, 229);
                    listBox1.TabIndex = 0;
                    listBox1.MouseClick += listBox1_MouseClick;
                    listBox1.SelectedIndexChanged += ListBoxSelectedTicketHandler;
                    // 
                    // button1
                    // 
                    button1.Location = new Point(351, 181);
                    button1.Name = "button1";
                    button1.Size = new Size(103, 33);
                    button1.TabIndex = 1;
                    button1.Text = "Close >>>";
                    button1.UseVisualStyleBackColor = true;
                    button1.Click += button1_Click;
                    // 
                    // listBox2
                    // 
                    listBox2.FormattingEnabled = true;
                    listBox2.HorizontalScrollbar = true;
                    listBox2.Items.AddRange(new object[] { "dfgdfg", "dfgdfg", "dfgdfg" });
                    listBox2.Location = new Point(497, 94);
                    listBox2.Name = "listBox2";
                    listBox2.Size = new Size(291, 229);
                    listBox2.TabIndex = 2;
                    listBox2.MouseClick += listBox2_MouseClick;
                    listBox2.SelectedIndexChanged += ListBoxSelectedTicketHandler;
                    // 
                    // label1
                    // 
                    label1.AutoSize = true;
                    label1.Location = new Point(21, 50);
                    label1.Name = "label1";
                    label1.Size = new Size(76, 15);
                    label1.TabIndex = 3;
                    label1.Text = "Open Tickets";
                    // 
                    // label2
                    // 
                    label2.AutoSize = true;
                    label2.Location = new Point(497, 61);
                    label2.Name = "label2";
                    label2.Size = new Size(83, 15);
                    label2.TabIndex = 4;
                    label2.Text = "Closed Tickets";
                    // 
                    // button2
                    // 
                    button2.Location = new Point(212, 372);
                    button2.Name = "button2";
                    button2.Size = new Size(103, 31);
                    button2.TabIndex = 5;
                    button2.Text = "Change";
                    button2.UseVisualStyleBackColor = true;
                    // 
                    // label3
                    // 
                    label3.AutoSize = true;
                    label3.Location = new Point(12, 347);
                    label3.Name = "label3";
                    label3.Size = new Size(81, 15);
                    label3.TabIndex = 6;
                    label3.Text = "Set priority to:";
                    // 
                    // radioButton1
                    // 
                    radioButton1.AutoSize = true;
                    radioButton1.Location = new Point(108, 347);
                    radioButton1.Name = "radioButton1";
                    radioButton1.Size = new Size(47, 19);
                    radioButton1.TabIndex = 7;
                    radioButton1.TabStop = true;
                    radioButton1.Text = "Low";
                    radioButton1.UseVisualStyleBackColor = true;
                    // 
                    // radioButton2
                    // 
                    radioButton2.AutoSize = true;
                    radioButton2.Location = new Point(108, 372);
                    radioButton2.Name = "radioButton2";
                    radioButton2.Size = new Size(76, 19);
                    radioButton2.TabIndex = 8;
                    radioButton2.TabStop = true;
                    radioButton2.Text = "Moderate";
                    radioButton2.UseVisualStyleBackColor = true;
                    // 
                    // radioButton3
                    // 
                    radioButton3.AutoSize = true;
                    radioButton3.Location = new Point(108, 397);
                    radioButton3.Name = "radioButton3";
                    radioButton3.Size = new Size(51, 19);
                    radioButton3.TabIndex = 9;
                    radioButton3.TabStop = true;
                    radioButton3.Text = "High";
                    radioButton3.UseVisualStyleBackColor = true;
                    // 
                    // radioButton4
                    // 
                    radioButton4.AutoSize = true;
                    radioButton4.Location = new Point(108, 419);
                    radioButton4.Name = "radioButton4";
                    radioButton4.Size = new Size(62, 19);
                    radioButton4.TabIndex = 10;
                    radioButton4.TabStop = true;
                    radioButton4.Text = "Critical";
                    radioButton4.UseVisualStyleBackColor = true;
                    // 
                    // DeleteTicketButton
                    // 
                    DeleteTicketButton.Location = new Point(332, 220);
                    DeleteTicketButton.Name = "DeleteTicketButton";
                    DeleteTicketButton.Size = new Size(140, 33);
                    DeleteTicketButton.TabIndex = 11;
                    DeleteTicketButton.Text = "Delete Selected Ticket";
                    DeleteTicketButton.UseVisualStyleBackColor = true;
                    DeleteTicketButton.Visible = false;
                    DeleteTicketButton.Click += DeleteTicketButton_Click;
                    // 
                    // button3
                    // 
                    button3.Location = new Point(547, 383);
                    button3.Name = "button3";
                    button3.Size = new Size(173, 33);
                    button3.TabIndex = 12;
                    button3.Text = "User Panel";
                    button3.UseVisualStyleBackColor = true;
                    button3.Click += button3_Click;
                    // 
                    // AdminForm
                    // 
                    AutoScaleDimensions = new SizeF(7F, 15F);
                    AutoScaleMode = AutoScaleMode.Font;
                    ClientSize = new Size(800, 450);
                    Controls.Add(button3);
                    Controls.Add(DeleteTicketButton);
                    Controls.Add(radioButton4);
                    Controls.Add(radioButton3);
                    Controls.Add(radioButton2);
                    Controls.Add(radioButton1);
                    Controls.Add(label3);
                    Controls.Add(button2);
                    Controls.Add(label2);
                    Controls.Add(label1);
                    Controls.Add(listBox2);
                    Controls.Add(button1);
                    Controls.Add(listBox1);
                    Name = "AdminForm";
                    Text = "OpenCloseForm";
                    Load += AdminForm_Load;
                    ResumeLayout(false);
                    PerformLayout();
                }*/

        #endregion

        private ListBox listBox1;
        private Button button1;
        private ListBox listBox2;
        private Label label1;
        private Label label2;
        private Button button2;
        private Label label3;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private Button DeleteTicketButton;
        private Button button3;
        private Label label4;
    }
}