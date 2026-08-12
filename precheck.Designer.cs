namespace project_hanwa
{
    partial class precheck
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(precheck));
            label1 = new Label();
            tb_pre = new TextBox();
            label2 = new Label();
            btn_precheck = new Button();
            label3 = new Label();
            btn_preout = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("맑은 고딕", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(78, 21);
            label1.Name = "label1";
            label1.Size = new Size(278, 45);
            label1.TabIndex = 0;
            label1.Text = "[ 예매 내역 조회 ]";
            // 
            // tb_pre
            // 
            tb_pre.Location = new Point(78, 146);
            tb_pre.Name = "tb_pre";
            tb_pre.Size = new Size(278, 23);
            tb_pre.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(66, 107);
            label2.Name = "label2";
            label2.Size = new Size(310, 21);
            label2.TabIndex = 2;
            label2.Text = "예매 시 발급된 예매번호를 입력해주세요.";
            // 
            // btn_precheck
            // 
            btn_precheck.BackgroundImage = (Image)resources.GetObject("btn_precheck.BackgroundImage");
            btn_precheck.BackgroundImageLayout = ImageLayout.Stretch;
            btn_precheck.FlatAppearance.BorderSize = 0;
            btn_precheck.FlatStyle = FlatStyle.Flat;
            btn_precheck.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_precheck.ForeColor = Color.WhiteSmoke;
            btn_precheck.Location = new Point(118, 211);
            btn_precheck.Name = "btn_precheck";
            btn_precheck.Size = new Size(195, 44);
            btn_precheck.TabIndex = 3;
            btn_precheck.Text = "조회하기";
            btn_precheck.UseVisualStyleBackColor = true;
            btn_precheck.Click += btn_precheck_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(118, 281);
            label3.Name = "label3";
            label3.Size = new Size(201, 30);
            label3.TabIndex = 4;
            label3.Text = "※ 예매번호를 잊으신 경우 고객센터\r\n(1588-1234)로 문의 바랍니다.";
            // 
            // btn_preout
            // 
            btn_preout.BackgroundImage = (Image)resources.GetObject("btn_preout.BackgroundImage");
            btn_preout.BackgroundImageLayout = ImageLayout.Stretch;
            btn_preout.FlatAppearance.BorderSize = 0;
            btn_preout.FlatStyle = FlatStyle.Flat;
            btn_preout.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_preout.ForeColor = SystemColors.ButtonHighlight;
            btn_preout.Location = new Point(118, 473);
            btn_preout.Name = "btn_preout";
            btn_preout.Size = new Size(178, 57);
            btn_preout.TabIndex = 5;
            btn_preout.Text = "나가기";
            btn_preout.UseVisualStyleBackColor = true;
            btn_preout.Click += btn_preout_Click;
            // 
            // precheck
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(434, 570);
            Controls.Add(btn_preout);
            Controls.Add(label3);
            Controls.Add(btn_precheck);
            Controls.Add(label2);
            Controls.Add(tb_pre);
            Controls.Add(label1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "precheck";
            Text = "예매 확인";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tb_pre;
        private Label label2;
        private Button btn_precheck;
        private Label label3;
        private Button btn_preout;
    }
}