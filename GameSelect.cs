using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_hanwa
{
    public partial class GameSelect : Form
    {
        public GameSelect()
        {
            InitializeComponent();
        }

        private void btn_out_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void OpenSeatForm(object sender)
        {
            if (sender is Button btn)
            {
                // 버튼 텍스트의 줄바꿈(\r\n 또는 \n)을 띄어쓰기 한 칸으로 바꿉니다.
                // 예: "한화 vs 기아\n2026.08.18\n18:30" 
                //  -> "한화 vs 기아 2026.08.18 18:30"
                string rawText = btn.Text;
                string cleanMatchInfo = rawText.Replace("\r\n", " ").Replace("\n", " ").Trim();

                this.Hide();

                // 정리된 경기 정보를 Seat 폼으로 전달!
                Seat st = new Seat(cleanMatchInfo);
                st.ShowDialog();

                this.Close();
            }
        }

        private void btn_kia_Click(object sender, EventArgs e) => OpenSeatForm(sender);
        private void btn_lg_Click(object sender, EventArgs e) => OpenSeatForm(sender);
        private void btn_nc_Click(object sender, EventArgs e) => OpenSeatForm(sender);
        private void btn_kt_Click(object sender, EventArgs e) => OpenSeatForm(sender);

    }
}
