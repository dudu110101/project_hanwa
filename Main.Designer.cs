namespace project_hanwa
{
    partial class Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            btn_saleck = new Button();
            btn_guide = new Button();
            btn_Exit = new Button();
            btn_adsale = new Button();
            btn_admin = new Button();
            btn_event3 = new Button();
            SuspendLayout();
            // 
            // btn_saleck
            // 
            btn_saleck.BackColor = Color.Transparent;
            btn_saleck.BackgroundImage = (Image)resources.GetObject("btn_saleck.BackgroundImage");
            btn_saleck.BackgroundImageLayout = ImageLayout.Stretch;
            btn_saleck.FlatAppearance.BorderSize = 0;
            btn_saleck.FlatStyle = FlatStyle.Flat;
            btn_saleck.Font = new Font("한컴 말랑말랑 Bold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_saleck.ForeColor = Color.White;
            btn_saleck.Location = new Point(213, 438);
            btn_saleck.Name = "btn_saleck";
            btn_saleck.Size = new Size(160, 38);
            btn_saleck.TabIndex = 0;
            btn_saleck.Text = "예매 확인";
            btn_saleck.UseVisualStyleBackColor = false;
            btn_saleck.Click += btn_saleck_Click;
            // 
            // btn_guide
            // 
            btn_guide.BackColor = Color.Transparent;
            btn_guide.BackgroundImage = (Image)resources.GetObject("btn_guide.BackgroundImage");
            btn_guide.BackgroundImageLayout = ImageLayout.Stretch;
            btn_guide.FlatAppearance.BorderSize = 0;
            btn_guide.FlatStyle = FlatStyle.Flat;
            btn_guide.Font = new Font("한컴 말랑말랑 Bold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_guide.ForeColor = Color.White;
            btn_guide.Location = new Point(47, 482);
            btn_guide.Name = "btn_guide";
            btn_guide.Size = new Size(160, 38);
            btn_guide.TabIndex = 1;
            btn_guide.Text = "경기장 안내";
            btn_guide.UseVisualStyleBackColor = false;
            btn_guide.Click += btn_guide_Click;
            // 
            // btn_Exit
            // 
            btn_Exit.BackColor = Color.Transparent;
            btn_Exit.BackgroundImage = (Image)resources.GetObject("btn_Exit.BackgroundImage");
            btn_Exit.BackgroundImageLayout = ImageLayout.Stretch;
            btn_Exit.FlatAppearance.BorderSize = 0;
            btn_Exit.FlatStyle = FlatStyle.Flat;
            btn_Exit.Font = new Font("한컴 말랑말랑 Bold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_Exit.ForeColor = Color.White;
            btn_Exit.Location = new Point(213, 482);
            btn_Exit.Name = "btn_Exit";
            btn_Exit.Size = new Size(160, 38);
            btn_Exit.TabIndex = 2;
            btn_Exit.Text = "종료";
            btn_Exit.UseVisualStyleBackColor = false;
            btn_Exit.Click += btn_Exit_Click;
            // 
            // btn_adsale
            // 
            btn_adsale.BackColor = Color.Transparent;
            btn_adsale.BackgroundImage = (Image)resources.GetObject("btn_adsale.BackgroundImage");
            btn_adsale.BackgroundImageLayout = ImageLayout.Stretch;
            btn_adsale.FlatAppearance.BorderSize = 0;
            btn_adsale.FlatStyle = FlatStyle.Flat;
            btn_adsale.Font = new Font("한컴 말랑말랑 Bold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_adsale.ForeColor = Color.White;
            btn_adsale.Location = new Point(47, 438);
            btn_adsale.Name = "btn_adsale";
            btn_adsale.Size = new Size(160, 38);
            btn_adsale.TabIndex = 0;
            btn_adsale.Text = "경기 예매";
            btn_adsale.UseVisualStyleBackColor = false;
            btn_adsale.Click += btn_adsale_Click;
            // 
            // btn_admin
            // 
            btn_admin.BackColor = Color.Transparent;
            btn_admin.BackgroundImage = (Image)resources.GetObject("btn_admin.BackgroundImage");
            btn_admin.BackgroundImageLayout = ImageLayout.Stretch;
            btn_admin.FlatAppearance.BorderSize = 0;
            btn_admin.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btn_admin.FlatStyle = FlatStyle.Flat;
            btn_admin.Location = new Point(-2, 537);
            btn_admin.Name = "btn_admin";
            btn_admin.Size = new Size(36, 33);
            btn_admin.TabIndex = 3;
            btn_admin.UseVisualStyleBackColor = false;
            btn_admin.Click += btn_admin_Click;
            // 
            // btn_event3
            // 
            btn_event3.BackColor = Color.Transparent;
            btn_event3.FlatAppearance.BorderSize = 0;
            btn_event3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btn_event3.FlatStyle = FlatStyle.Flat;
            btn_event3.ForeColor = Color.Transparent;
            btn_event3.Location = new Point(190, 237);
            btn_event3.Name = "btn_event3";
            btn_event3.Size = new Size(40, 40);
            btn_event3.TabIndex = 4;
            btn_event3.UseVisualStyleBackColor = false;
            btn_event3.Click += btn_event3_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(434, 570);
            Controls.Add(btn_event3);
            Controls.Add(btn_admin);
            Controls.Add(btn_Exit);
            Controls.Add(btn_guide);
            Controls.Add(btn_adsale);
            Controls.Add(btn_saleck);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Main";
            Text = "한화생명 볼파크 예매";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_saleck;
        private Button btn_guide;
        private Button btn_Exit;
        private Button btn_adsale;
        private Button btn_admin;
        private Button btn_event3;
    }
}