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
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dgv_reservations.CurrentRow == null)
            {
                MessageBox.Show("취소할 예매 내역을 목록에서 선택해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = dgv_reservations.CurrentRow.Cells["ReserveCode"].Value?.ToString() ?? "";

            if (string.IsNullOrEmpty(code)) return;

            DialogResult result = MessageBox.Show($"예매번호 [{code}] 내역을 정말로 취소(삭제)하시겠습니까?",
                                                  "예매 취소 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                
                ReservationManager.ReservationList.RemoveAll(r => r.ReserveCode == code);

                ReservationManager.SaveToFile();

                MessageBox.Show($"예매번호 [{code}] 건이 성공적으로 취소되었습니다.", "완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData();
            }
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            LoadData(tb_search.Text);
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            tb_search.Clear();
            LoadData();
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadData(string searchKeyword = "")
        {
            var list = ReservationManager.ReservationList;


            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                string keyword = searchKeyword.Trim().ToUpper();

                list = list.Where(r => (r.ReserveCode != null && r.ReserveCode.ToUpper().Contains(keyword)) ||
                                       (r.Match != null && r.Match.ToUpper().Contains(keyword)) ||
                                       (r.Zone != null && r.Zone.ToUpper().Contains(keyword)) ||
                                       (r.Seats != null && r.Seats.ToUpper().Contains(keyword))).ToList();
            }


            dgv_reservations.DataSource = null;
            dgv_reservations.DataSource = list;

           
            SetGridHeader();

            
            UpdateStats();
        }

        
        private void SetGridHeader()
        {
            if (dgv_reservations.Columns["ReserveCode"] != null) dgv_reservations.Columns["ReserveCode"].HeaderText = "예매번호";
            if (dgv_reservations.Columns["Match"] != null) dgv_reservations.Columns["Match"].HeaderText = "경기 일정";
            if (dgv_reservations.Columns["Zone"] != null) dgv_reservations.Columns["Zone"].HeaderText = "구역";
            if (dgv_reservations.Columns["Seats"] != null) dgv_reservations.Columns["Seats"].HeaderText = "좌석";
            if (dgv_reservations.Columns["Adult"] != null) dgv_reservations.Columns["Adult"].HeaderText = "성인";
            if (dgv_reservations.Columns["Youth"] != null) dgv_reservations.Columns["Youth"].HeaderText = "청소년";
            if (dgv_reservations.Columns["TotalPrice"] != null) dgv_reservations.Columns["TotalPrice"].HeaderText = "결제금액";
            if (dgv_reservations.Columns["ReserveDate"] != null) dgv_reservations.Columns["ReserveDate"].HeaderText = "결제일시";
        }

        
        private void UpdateStats()
        {
            int totalCount = ReservationManager.ReservationList.Count;
            int totalRevenue = ReservationManager.ReservationList.Sum(r => r.TotalPrice);

            if (lbl_stats != null)
            {
                lbl_stats.Text = $"📊 [관리 현황] 총 예매 건수: {totalCount}건 | 누적 총 매출: {totalRevenue:N0}원";
            }
        }
    }
}
