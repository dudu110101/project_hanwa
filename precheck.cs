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
    public partial class precheck : Form
    {
        public precheck()
        {
            InitializeComponent();
        }

        private void btn_preout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_precheck_Click(object sender, EventArgs e)
        {
            string inputCode = tb_pre.Text.Trim().ToUpper();

            // 2. 공백 체크
            if (string.IsNullOrEmpty(inputCode))
            {
                MessageBox.Show("예매번호를 입력해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb_pre.Focus();
                return;
            }

            // 3. 저장된 리스트에서 예매번호 검색
            ReservationInfo? found = ReservationManager.ReservationList
                .Find(r => r.ReserveCode.ToUpper() == inputCode);

            // 4. 검색 결과 처리
            if (found != null)
            {
                // 영수증 형식 내역 출력
                string receiptText = $"[ 예매 상세 영수증 ]\n" +
                                     $"=============================\n" +
                                     $"• 예매 번호 : {found.ReserveCode}\n" +
                                     $"• 경기 일정 : {found.Match}\n" +
                                     $"• 관람 구역 : {found.Zone}\n" +
                                     $"• 선택 좌석 : {found.Seats}\n" +
                                     $"• 관람 인원 : 성인 {found.Adult}명, 청소년 {found.Youth}명 (총 {found.Adult + found.Youth}명)\n" +
                                     $"------------------------------------------\n" +
                                     $"★ 총 결제 금액 : {found.TotalPrice:N0} 원\n" +
                                     $"• 결제 일시 : {found.ReserveDate:yyyy-MM-dd HH:mm:ss}\n" +
                                     $"=============================\n\n" +
                                     $"즐거운 관람 되시기 바랍니다!";

                MessageBox.Show(receiptText, "예매 내역 확인", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("입력하신 예매번호와 일치하는 내역이 없습니다.\n번호를 다시 확인해 주세요.",
                                "조회 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);

                tb_pre.SelectAll();
                tb_pre.Focus();
            }
        }
    }
}
