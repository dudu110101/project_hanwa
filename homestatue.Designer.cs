namespace project_hanwa
{
    partial class homestatue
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(homestatue));
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btn_event2 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = SystemColors.ControlLight;
            button1.Location = new Point(120, 501);
            button1.Name = "button1";
            button1.Size = new Size(178, 57);
            button1.TabIndex = 0;
            button1.Text = "나가기";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(173, 403);
            label1.Name = "label1";
            label1.Size = new Size(83, 15);
            label1.TabIndex = 1;
            label1.Text = "중앙 테이블석";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(273, 341);
            label2.Name = "label2";
            label2.Size = new Size(86, 15);
            label2.TabIndex = 2;
            label2.Text = "1루 응원석(홈)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(66, 341);
            label3.Name = "label3";
            label3.Size = new Size(98, 15);
            label3.TabIndex = 3;
            label3.Text = "3루 응원석(원정)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(91, 129);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 4;
            label4.Text = "잔디석";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(255, 104);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 5;
            label5.Text = "외야석";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("맑은 고딕", 21.75F, FontStyle.Bold, GraphicsUnit.Point);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(126, 21);
            label6.Name = "label6";
            label6.Size = new Size(172, 40);
            label6.TabIndex = 6;
            label6.Text = "경기장 정보";
            // 
            // btn_event2
            // 
            btn_event2.BackColor = Color.Transparent;
            btn_event2.FlatAppearance.BorderSize = 0;
            btn_event2.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btn_event2.FlatStyle = FlatStyle.Flat;
            btn_event2.Location = new Point(191, 284);
            btn_event2.Name = "btn_event2";
            btn_event2.Size = new Size(42, 42);
            btn_event2.TabIndex = 7;
            btn_event2.UseVisualStyleBackColor = false;
            btn_event2.Click += btn_event2_Click;
            // 
            // homestatue
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(434, 570);
            Controls.Add(btn_event2);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            DoubleBuffered = true;
            Name = "homestatue";
            Text = "homestatue";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btn_event2;
    }
}