namespace project_hanwa
{
    partial class Pay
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pay));
            label1 = new Label();
            panel1 = new Panel();
            label2 = new Label();
            comboBox1 = new ComboBox();
            listBox1 = new ListBox();
            btn_cancel = new Button();
            btn_pay = new Button();
            groupBox1 = new GroupBox();
            radiobt_disagree = new RadioButton();
            radioBt_agree = new RadioButton();
            label3 = new Label();
            tb_coupon = new TextBox();
            btn_applyCoupon = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("맑은 고딕", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(109, 9);
            label1.Name = "label1";
            label1.Size = new Size(203, 45);
            label1.TabIndex = 0;
            label1.Text = "[ 결제 하기 ]";
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Location = new Point(64, 70);
            panel1.Name = "panel1";
            panel1.Size = new Size(293, 263);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(64, 442);
            label2.Name = "label2";
            label2.Size = new Size(80, 21);
            label2.TabIndex = 2;
            label2.Text = "결제 방법";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(64, 466);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 3;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(217, 466);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(140, 49);
            listBox1.TabIndex = 4;
            // 
            // btn_cancel
            // 
            btn_cancel.BackgroundImage = (Image)resources.GetObject("btn_cancel.BackgroundImage");
            btn_cancel.BackgroundImageLayout = ImageLayout.Stretch;
            btn_cancel.FlatAppearance.BorderSize = 0;
            btn_cancel.FlatStyle = FlatStyle.Flat;
            btn_cancel.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_cancel.ForeColor = SystemColors.ButtonHighlight;
            btn_cancel.Location = new Point(33, 521);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(178, 37);
            btn_cancel.TabIndex = 5;
            btn_cancel.Text = "나가기";
            btn_cancel.UseVisualStyleBackColor = true;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // btn_pay
            // 
            btn_pay.BackgroundImage = (Image)resources.GetObject("btn_pay.BackgroundImage");
            btn_pay.BackgroundImageLayout = ImageLayout.Stretch;
            btn_pay.FlatAppearance.BorderSize = 0;
            btn_pay.FlatStyle = FlatStyle.Flat;
            btn_pay.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_pay.ForeColor = SystemColors.ButtonHighlight;
            btn_pay.Location = new Point(217, 521);
            btn_pay.Name = "btn_pay";
            btn_pay.Size = new Size(178, 37);
            btn_pay.TabIndex = 6;
            btn_pay.Text = "결제하기";
            btn_pay.UseVisualStyleBackColor = true;
            btn_pay.Click += btn_pay_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackgroundImage = (Image)resources.GetObject("groupBox1.BackgroundImage");
            groupBox1.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox1.Controls.Add(radiobt_disagree);
            groupBox1.Controls.Add(radioBt_agree);
            groupBox1.ForeColor = SystemColors.ButtonFace;
            groupBox1.Location = new Point(64, 397);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(293, 46);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "개인정보 이용 동의";
            // 
            // radiobt_disagree
            // 
            radiobt_disagree.AutoSize = true;
            radiobt_disagree.BackColor = Color.Transparent;
            radiobt_disagree.Location = new Point(190, 21);
            radiobt_disagree.Name = "radiobt_disagree";
            radiobt_disagree.Size = new Size(77, 19);
            radiobt_disagree.TabIndex = 1;
            radiobt_disagree.TabStop = true;
            radiobt_disagree.Text = "동의 안함";
            radiobt_disagree.UseVisualStyleBackColor = false;
            // 
            // radioBt_agree
            // 
            radioBt_agree.AutoSize = true;
            radioBt_agree.BackColor = Color.Transparent;
            radioBt_agree.Location = new Point(31, 21);
            radioBt_agree.Name = "radioBt_agree";
            radioBt_agree.Size = new Size(49, 19);
            radioBt_agree.TabIndex = 0;
            radioBt_agree.TabStop = true;
            radioBt_agree.Text = "동의";
            radioBt_agree.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(64, 336);
            label3.Name = "label3";
            label3.Size = new Size(80, 21);
            label3.TabIndex = 8;
            label3.Text = "쿠폰 입력";
            // 
            // tb_coupon
            // 
            tb_coupon.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            tb_coupon.Location = new Point(64, 360);
            tb_coupon.Name = "tb_coupon";
            tb_coupon.Size = new Size(215, 33);
            tb_coupon.TabIndex = 9;
            // 
            // btn_applyCoupon
            // 
            btn_applyCoupon.BackColor = Color.Transparent;
            btn_applyCoupon.BackgroundImage = (Image)resources.GetObject("btn_applyCoupon.BackgroundImage");
            btn_applyCoupon.BackgroundImageLayout = ImageLayout.Stretch;
            btn_applyCoupon.FlatAppearance.BorderSize = 0;
            btn_applyCoupon.FlatStyle = FlatStyle.Flat;
            btn_applyCoupon.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            btn_applyCoupon.ForeColor = SystemColors.ButtonHighlight;
            btn_applyCoupon.Location = new Point(285, 360);
            btn_applyCoupon.Name = "btn_applyCoupon";
            btn_applyCoupon.Size = new Size(72, 33);
            btn_applyCoupon.TabIndex = 10;
            btn_applyCoupon.Text = "입력";
            btn_applyCoupon.UseVisualStyleBackColor = false;
            btn_applyCoupon.Click += btn_applyCoupon_Click;
            // 
            // Pay
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(434, 570);
            Controls.Add(btn_applyCoupon);
            Controls.Add(tb_coupon);
            Controls.Add(label3);
            Controls.Add(groupBox1);
            Controls.Add(btn_pay);
            Controls.Add(btn_cancel);
            Controls.Add(listBox1);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(label1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Pay";
            Text = "결제";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label label2;
        private ComboBox comboBox1;
        private ListBox listBox1;
        private Button btn_cancel;
        private Button btn_pay;
        private GroupBox groupBox1;
        private RadioButton radiobt_disagree;
        private RadioButton radioBt_agree;
        private Label label3;
        private TextBox tb_coupon;
        private Button btn_applyCoupon;
    }
}