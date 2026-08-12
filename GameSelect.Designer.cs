namespace project_hanwa
{
    partial class GameSelect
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameSelect));
            label1 = new Label();
            btn_kia = new Button();
            btn_lg = new Button();
            btn_nc = new Button();
            btn_kt = new Button();
            btn_out = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(64, 64, 64);
            label1.Font = new Font("맑은 고딕", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(255, 224, 192);
            label1.Location = new Point(147, 28);
            label1.Name = "label1";
            label1.Size = new Size(118, 32);
            label1.TabIndex = 0;
            label1.Text = "경기 선택";
            // 
            // btn_kia
            // 
            btn_kia.BackgroundImage = (Image)resources.GetObject("btn_kia.BackgroundImage");
            btn_kia.BackgroundImageLayout = ImageLayout.Stretch;
            btn_kia.FlatAppearance.BorderSize = 0;
            btn_kia.FlatStyle = FlatStyle.Flat;
            btn_kia.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btn_kia.ForeColor = SystemColors.Control;
            btn_kia.Location = new Point(97, 86);
            btn_kia.Name = "btn_kia";
            btn_kia.Size = new Size(227, 86);
            btn_kia.TabIndex = 1;
            btn_kia.Text = "한화 vs 기아\r\n2026.08.18\r\n18:30\r\n";
            btn_kia.UseVisualStyleBackColor = true;
            btn_kia.Click += btn_kia_Click;
            // 
            // btn_lg
            // 
            btn_lg.BackgroundImage = (Image)resources.GetObject("btn_lg.BackgroundImage");
            btn_lg.BackgroundImageLayout = ImageLayout.Stretch;
            btn_lg.FlatAppearance.BorderSize = 0;
            btn_lg.FlatStyle = FlatStyle.Flat;
            btn_lg.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btn_lg.ForeColor = SystemColors.Control;
            btn_lg.Location = new Point(97, 188);
            btn_lg.Name = "btn_lg";
            btn_lg.Size = new Size(227, 86);
            btn_lg.TabIndex = 2;
            btn_lg.Text = "한화 vs LG\r\n2026.08.21\r\n18:30";
            btn_lg.UseVisualStyleBackColor = true;
            btn_lg.Click += btn_lg_Click;
            // 
            // btn_nc
            // 
            btn_nc.BackgroundImage = (Image)resources.GetObject("btn_nc.BackgroundImage");
            btn_nc.BackgroundImageLayout = ImageLayout.Stretch;
            btn_nc.FlatAppearance.BorderSize = 0;
            btn_nc.FlatStyle = FlatStyle.Flat;
            btn_nc.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btn_nc.ForeColor = SystemColors.Control;
            btn_nc.Location = new Point(97, 290);
            btn_nc.Name = "btn_nc";
            btn_nc.Size = new Size(227, 86);
            btn_nc.TabIndex = 3;
            btn_nc.Text = "한화 vs NC\r\n2026.08.28\r\n18:30";
            btn_nc.UseVisualStyleBackColor = true;
            btn_nc.Click += btn_nc_Click;
            // 
            // btn_kt
            // 
            btn_kt.BackgroundImage = (Image)resources.GetObject("btn_kt.BackgroundImage");
            btn_kt.BackgroundImageLayout = ImageLayout.Stretch;
            btn_kt.FlatAppearance.BorderSize = 0;
            btn_kt.FlatStyle = FlatStyle.Flat;
            btn_kt.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btn_kt.ForeColor = SystemColors.Control;
            btn_kt.Location = new Point(97, 392);
            btn_kt.Name = "btn_kt";
            btn_kt.Size = new Size(227, 86);
            btn_kt.TabIndex = 4;
            btn_kt.Text = "한화 vs KT\r\n2026.09.01\r\n18:30";
            btn_kt.UseVisualStyleBackColor = true;
            btn_kt.Click += btn_kt_Click;
            // 
            // btn_out
            // 
            btn_out.BackgroundImage = (Image)resources.GetObject("btn_out.BackgroundImage");
            btn_out.BackgroundImageLayout = ImageLayout.Stretch;
            btn_out.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_out.ForeColor = SystemColors.Control;
            btn_out.Location = new Point(123, 499);
            btn_out.Name = "btn_out";
            btn_out.Size = new Size(178, 59);
            btn_out.TabIndex = 5;
            btn_out.Text = "나가기";
            btn_out.UseVisualStyleBackColor = true;
            btn_out.Click += btn_out_Click;
            // 
            // GameSelect
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(434, 570);
            Controls.Add(btn_out);
            Controls.Add(btn_kt);
            Controls.Add(btn_nc);
            Controls.Add(btn_lg);
            Controls.Add(btn_kia);
            Controls.Add(label1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "GameSelect";
            Text = "경기 예매";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btn_kia;
        private Button btn_lg;
        private Button btn_nc;
        private Button btn_kt;
        private Button btn_out;
    }
}