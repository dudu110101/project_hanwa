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
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void btn_adsale_Click(object sender, EventArgs e)
        {
            GameSelect select = new GameSelect();
            select.ShowDialog();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_guide_Click(object sender, EventArgs e)
        {
            homestatue hs = new homestatue();
            hs.ShowDialog();
        }

        private void btn_saleck_Click(object sender, EventArgs e)
        {
            precheck pk = new precheck();
            pk.ShowDialog();
        }

        private void btn_admin_Click(object sender, EventArgs e)
        {
            string inputPw = Microsoft.VisualBasic.Interaction.InputBox("관리자 비밀번호를 입력해 주세요.", "관리자 인증", "");


            if (string.IsNullOrEmpty(inputPw)) return;


            if (inputPw == "정원형")
            {
                MessageBox.Show("관리자 인증에 성공하였습니다.", "인증 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);


                Admin ad = new Admin();
                ad.ShowDialog();
            }
            else
            {
                MessageBox.Show("비밀번호가 올바르지 않습니다.", "인증 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_event3_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"[VIP 무료 관람권] 발견!! \n 쿠폰코드 : 교수님짱!");
        }
    }
}
