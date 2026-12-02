namespace IT_Help_Desk
{
    partial class Form2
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
            radioButton4 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            label3 = new Label();
            button2 = new Button();
            label2 = new Label();
            label1 = new Label();
            lbxClosed = new ListBox();
            btnCloseTicket = new Button();
            lbxOpen = new ListBox();
            btnOpenTicket = new Button();
            SuspendLayout();
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(108, 400);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(62, 19);
            radioButton4.TabIndex = 21;
            radioButton4.TabStop = true;
            radioButton4.Text = "Critical";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(108, 378);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(51, 19);
            radioButton3.TabIndex = 20;
            radioButton3.TabStop = true;
            radioButton3.Text = "High";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(108, 353);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(76, 19);
            radioButton2.TabIndex = 19;
            radioButton2.TabStop = true;
            radioButton2.Text = "Moderate";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(108, 328);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(47, 19);
            radioButton1.TabIndex = 18;
            radioButton1.TabStop = true;
            radioButton1.Text = "Low";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 328);
            label3.Name = "label3";
            label3.Size = new Size(81, 15);
            label3.TabIndex = 17;
            label3.Text = "Set priority to:";
            // 
            // button2
            // 
            button2.Location = new Point(212, 353);
            button2.Name = "button2";
            button2.Size = new Size(103, 31);
            button2.TabIndex = 16;
            button2.Text = "Change";
            button2.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(497, 42);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 15;
            label2.Text = "Closed Tickets";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 31);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 14;
            label1.Text = "Open Tickets";
            // 
            // lbxClosed
            // 
            lbxClosed.FormattingEnabled = true;
            lbxClosed.HorizontalScrollbar = true;
            lbxClosed.Location = new Point(497, 75);
            lbxClosed.Name = "lbxClosed";
            lbxClosed.Size = new Size(291, 229);
            lbxClosed.TabIndex = 13;
            // 
            // btnCloseTicket
            // 
            btnCloseTicket.Location = new Point(342, 162);
            btnCloseTicket.Name = "btnCloseTicket";
            btnCloseTicket.Size = new Size(112, 33);
            btnCloseTicket.TabIndex = 12;
            btnCloseTicket.Text = "Close >>>";
            btnCloseTicket.UseVisualStyleBackColor = true;
            // 
            // lbxOpen
            // 
            lbxOpen.FormattingEnabled = true;
            lbxOpen.HorizontalScrollbar = true;
            lbxOpen.Location = new Point(12, 65);
            lbxOpen.Name = "lbxOpen";
            lbxOpen.Size = new Size(291, 229);
            lbxOpen.TabIndex = 11;
            // 
            // btnOpenTicket
            // 
            btnOpenTicket.Location = new Point(342, 220);
            btnOpenTicket.Name = "btnOpenTicket";
            btnOpenTicket.Size = new Size(112, 38);
            btnOpenTicket.TabIndex = 22;
            btnOpenTicket.Text = "<<< Open";
            btnOpenTicket.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOpenTicket);
            Controls.Add(radioButton4);
            Controls.Add(radioButton3);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lbxClosed);
            Controls.Add(btnCloseTicket);
            Controls.Add(lbxOpen);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton radioButton4;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Label label3;
        private Button button2;
        private Label label2;
        private Label label1;
        private ListBox lbxClosed;
        private Button btnCloseTicket;
        private ListBox lbxOpen;
        private Button btnOpenTicket;
    }
}