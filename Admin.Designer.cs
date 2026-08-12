namespace project_hanwa
{
    partial class Admin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            label1 = new Label();
            lbl_stats = new Label();
            tb_search = new TextBox();
            dgv_reservations = new DataGridView();
            btn_search = new Button();
            btn_refresh = new Button();
            btn_delete = new Button();
            btn_close = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_reservations).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("맑은 고딕", 21.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(12, 43);
            label1.Name = "label1";
            label1.Size = new Size(409, 40);
            label1.TabIndex = 0;
            label1.Text = "[ 관리자 시스템  - 예매 관리 ]";
            // 
            // lbl_stats
            // 
            lbl_stats.AutoSize = true;
            lbl_stats.Location = new Point(50, 121);
            lbl_stats.Name = "lbl_stats";
            lbl_stats.Size = new Size(290, 15);
            lbl_stats.TabIndex = 1;
            lbl_stats.Text = "📊 [관리 현황] 총 예매 건수: 0건 | 누적 총 매출 : 0원";
            // 
            // tb_search
            // 
            tb_search.Location = new Point(74, 152);
            tb_search.Name = "tb_search";
            tb_search.Size = new Size(274, 23);
            tb_search.TabIndex = 2;
            // 
            // dgv_reservations
            // 
            dgv_reservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_reservations.Location = new Point(74, 222);
            dgv_reservations.Name = "dgv_reservations";
            dgv_reservations.RowTemplate.Height = 25;
            dgv_reservations.Size = new Size(274, 176);
            dgv_reservations.TabIndex = 3;
            // 
            // btn_search
            // 
            btn_search.BackgroundImage = (Image)resources.GetObject("btn_search.BackgroundImage");
            btn_search.BackgroundImageLayout = ImageLayout.Stretch;
            btn_search.FlatAppearance.BorderSize = 0;
            btn_search.FlatStyle = FlatStyle.Flat;
            btn_search.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_search.ForeColor = SystemColors.ButtonHighlight;
            btn_search.Location = new Point(74, 181);
            btn_search.Name = "btn_search";
            btn_search.Size = new Size(134, 35);
            btn_search.TabIndex = 4;
            btn_search.Text = "검색";
            btn_search.UseVisualStyleBackColor = true;
            btn_search.Click += btn_search_Click;
            // 
            // btn_refresh
            // 
            btn_refresh.BackgroundImage = (Image)resources.GetObject("btn_refresh.BackgroundImage");
            btn_refresh.BackgroundImageLayout = ImageLayout.Stretch;
            btn_refresh.FlatAppearance.BorderSize = 0;
            btn_refresh.FlatStyle = FlatStyle.Flat;
            btn_refresh.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_refresh.ForeColor = SystemColors.ButtonHighlight;
            btn_refresh.Location = new Point(215, 181);
            btn_refresh.Name = "btn_refresh";
            btn_refresh.Size = new Size(134, 35);
            btn_refresh.TabIndex = 5;
            btn_refresh.Text = "새로고침";
            btn_refresh.UseVisualStyleBackColor = true;
            btn_refresh.Click += btn_refresh_Click;
            // 
            // btn_delete
            // 
            btn_delete.BackgroundImage = (Image)resources.GetObject("btn_delete.BackgroundImage");
            btn_delete.BackgroundImageLayout = ImageLayout.Stretch;
            btn_delete.FlatAppearance.BorderSize = 0;
            btn_delete.FlatStyle = FlatStyle.Flat;
            btn_delete.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_delete.ForeColor = SystemColors.ButtonHighlight;
            btn_delete.Location = new Point(75, 404);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(134, 35);
            btn_delete.TabIndex = 6;
            btn_delete.Text = "선택 예매 취소";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_close
            // 
            btn_close.BackgroundImage = (Image)resources.GetObject("btn_close.BackgroundImage");
            btn_close.BackgroundImageLayout = ImageLayout.Stretch;
            btn_close.FlatAppearance.BorderSize = 0;
            btn_close.FlatStyle = FlatStyle.Flat;
            btn_close.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_close.ForeColor = SystemColors.ButtonHighlight;
            btn_close.Location = new Point(215, 404);
            btn_close.Name = "btn_close";
            btn_close.Size = new Size(134, 35);
            btn_close.TabIndex = 7;
            btn_close.Text = "닫기";
            btn_close.UseVisualStyleBackColor = true;
            btn_close.Click += btn_close_Click;
            // 
            // Admin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(434, 570);
            Controls.Add(btn_close);
            Controls.Add(btn_delete);
            Controls.Add(btn_refresh);
            Controls.Add(btn_search);
            Controls.Add(dgv_reservations);
            Controls.Add(tb_search);
            Controls.Add(lbl_stats);
            Controls.Add(label1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Admin";
            Text = "관리자 모드";
            Load += Admin_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_reservations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lbl_stats;
        private TextBox tb_search;
        private DataGridView dgv_reservations;
        private Button btn_search;
        private Button btn_refresh;
        private Button btn_delete;
        private Button btn_close;
    }
}