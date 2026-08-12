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
    public partial class Seat : Form
    {
        List<string> selectedSeats = new List<string>();
        private string selectedMatch = "한화 이글스 경기";

        public Seat()
        {
            InitializeComponent();
            AttachSeatEvents();
            this.Shown += Seat_Shown;
        }

        public Seat(string matchTitle)
        {
            InitializeComponent();
            AttachSeatEvents();
            this.selectedMatch = matchTitle;
            this.Shown += Seat_Shown;
        }

        private void Seat_Shown(object? sender, EventArgs e)
        {
            DisableReservedSeats();
        }

        private void DisableReservedSeats()
        {
            foreach (TabPage page in tabC.TabPages)
            {
                List<string> zoneReservedSeats = ReservationManager.ReservationList
                    .Where(r => r.Match == selectedMatch && r.Zone.Contains(page.Text))
                    .SelectMany(r => r.Seats.Split(new string[] { " ", "/", "," }, StringSplitOptions.RemoveEmptyEntries))
                    .Select(s => s.Trim())
                    .ToList();

                DisableSeatsInControlContainer(page, zoneReservedSeats);
            }
        }

        private void DisableSeatsInControlContainer(Control container, List<string> reservedSeats)
        {
            foreach (Control ctrl in container.Controls)
            {
                if (ctrl is Button btn && btn != btn_Back && btn != btn_pre)
                {
                    if (reservedSeats.Contains(btn.Text.Trim()))
                    {
                        btn.Enabled = false;
                        btn.BackColor = Color.Crimson;
                        btn.ForeColor = Color.White;
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.FlatAppearance.BorderSize = 0;
                    }
                }

                if (ctrl.HasChildren)
                {
                    DisableSeatsInControlContainer(ctrl, reservedSeats);
                }
            }
        }

        private void AttachSeatEvents()
        {
            foreach (TabPage page in tabC.TabPages)
            {
                BindButtonsInControl(page);
            }
        }

        private void BindButtonsInControl(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Button btn)
                {
                    if (btn != btn_Back && btn != btn_pre)
                    {
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.FlatAppearance.BorderSize = 0;

                        btn.Click -= btnSeat_Click;
                        btn.Click += btnSeat_Click;
                    }
                }
                if (ctrl.HasChildren)
                {
                    BindButtonsInControl(ctrl);
                }
            }
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void num_adult_ValueChanged(object sender, EventArgs e)
        {
            CheckMaxPeople(num_adult);
            CalculateTotal();
        }

        private void num_youth_ValueChanged(object sender, EventArgs e)
        {
            CheckMaxPeople(num_youth);
            CalculateTotal();
        }

        private void CheckMaxPeople(NumericUpDown currentNum)
        {
            string currentTab = tabC.SelectedTab.Text;
            int totalPeople = (int)num_adult.Value + (int)num_youth.Value;

            // 1. 중앙 / 잔디 : 최대 4명
            if (currentTab.Contains("중앙") || currentTab.Contains("잔디"))
            {
                if (totalPeople > 4)
                {
                    MessageBox.Show($"[{currentTab}] 구역은 한 번에 최대 4명까지만 예매 가능합니다.",
                                    "인원 제한", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    currentNum.Value -= 1;
                    return;
                }
            }
            // 2. 1루 / 3루 : 최대 25명
            else if (currentTab.Contains("1루") || currentTab.Contains("3루"))
            {
                if (totalPeople > 25)
                {
                    MessageBox.Show($"[{currentTab}] 구역은 한 번에 최대 25명까지만 예매 가능합니다.",
                                    "인원 제한", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    currentNum.Value -= 1;
                    return;
                }
            }
            // 3. 외야 : 최대 20명
            else if (currentTab.Contains("외야"))
            {
                if (totalPeople > 20)
                {
                    MessageBox.Show($"[{currentTab}] 구역은 한 번에 최대 20명까지만 예매 가능합니다.",
                                    "인원 제한", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    currentNum.Value -= 1;
                    return;
                }
            }

            // 선택한 인원수가 기존에 골라둔 좌석 수보다 적어지면 선택 초기화
            if (totalPeople < selectedSeats.Count)
            {
                ResetSeatSelection();
            }
        }

        private void btnSeat_Click(object? sender, EventArgs e)
        {
            Button? btn = sender as Button;
            if (btn == null) return;

            int totalPeople = (int)num_adult.Value + (int)num_youth.Value;

            if (totalPeople == 0)
            {
                MessageBox.Show("관람 인원을 먼저 선택해 주세요!", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentTab = tabC.SelectedTab.Text;

            if (currentTab.Contains("중앙") || currentTab.Contains("잔디"))
            {
                if (btn.FlatAppearance.BorderSize == 3)
                {
                    btn.FlatAppearance.BorderSize = 0;
                    selectedSeats.Remove(btn.Text);
                }
                else
                {
                    ResetTabSeatBorders(tabC.SelectedTab);
                    selectedSeats.Clear();

                    btn.FlatAppearance.BorderSize = 3;
                    btn.FlatAppearance.BorderColor = Color.Orange;
                    selectedSeats.Add(btn.Text);
                }
            }
            else // 1루, 3루, 외야 구역 (설정한 인원수만큼 여러 개 클릭 가능)
            {
                if (btn.FlatAppearance.BorderSize == 3) // 이미 누른 좌석 해제
                {
                    btn.FlatAppearance.BorderSize = 0;
                    selectedSeats.Remove(btn.Text);
                }
                else // 새 좌석 클릭
                {
                    if (selectedSeats.Count >= totalPeople)
                    {
                        MessageBox.Show($"선택하신 인원수({totalPeople}명)만큼만 좌석을 선택할 수 있습니다.",
                                        "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    btn.FlatAppearance.BorderSize = 3;
                    btn.FlatAppearance.BorderColor = Color.Orange;
                    selectedSeats.Add(btn.Text);
                }
            }
            CalculateTotal();
        }

        private void ResetTabSeatBorders(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Button btn)
                {
                    if (btn.Enabled)
                    {
                        btn.FlatAppearance.BorderSize = 0;
                    }
                }
                if (ctrl.HasChildren)
                {
                    ResetTabSeatBorders(ctrl);
                }
            }
        }

        private void tabC_SelectedIndexChanged(object sender, EventArgs e)
        {
            num_adult.Value = 0;
            num_youth.Value = 0;
            ResetSeatSelection();
            CalculateTotal();
        }

        private void ResetSeatSelection()
        {
            selectedSeats.Clear();
            foreach (TabPage page in tabC.TabPages)
            {
                ResetSeatSelectionInControl(page);
            }
        }

        private void ResetSeatSelectionInControl(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Button btn)
                {
                    if (btn.Enabled)
                    {
                        btn.FlatAppearance.BorderSize = 0;
                    }
                }
                if (ctrl.HasChildren)
                {
                    ResetSeatSelectionInControl(ctrl);
                }
            }
        }

        private void CalculateTotal()
        {
            int adultCount = (int)num_adult.Value;
            int youthCount = (int)num_youth.Value;
            int totalPeople = adultCount + youthCount;

            string currentTab = tabC.SelectedTab.Text;

            int adultPrice = 15000;
            int youthPrice = 10000;

            if (currentTab.Contains("중앙"))
            {
                adultPrice = 30000;
                youthPrice = 20000;
            }
            else if (currentTab.Contains("잔디"))
            {
                adultPrice = 25000;
                youthPrice = 15000;
            }

            int adultTotal = adultCount * adultPrice;
            int youthTotal = youthCount * youthPrice;
            int grandTotal = adultTotal + youthTotal;

            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"[ {currentTab} ]");

            if (selectedSeats.Count > 0)
            {
                string seatListStr = string.Join(" ", selectedSeats);
                sb.AppendLine($"• 선택 좌석: {seatListStr} ({selectedSeats.Count}석)");
            }
            else
            {
                sb.AppendLine("• 선택 좌석: 없음");
            }

            sb.AppendLine("--------------------------------");

            if (adultCount > 0)
            {
                sb.AppendLine($"• 성인 {adultCount}명 : {adultTotal:N0}원");
            }
            if (youthCount > 0)
            {
                sb.AppendLine($"• 청소년 {youthCount}명 : {youthTotal:N0}원");
            }
            if (totalPeople == 0)
            {
                sb.AppendLine("• 인원을 선택해 주세요.");
            }

            sb.AppendLine("--------------------------------");
            sb.AppendLine($"★ 총 결제 금액: {grandTotal:N0}원");

            txt_price.Text = sb.ToString();
        }

        private void btn_pre_Click(object sender, EventArgs e)
        {
            int totalPeople = (int)num_adult.Value + (int)num_youth.Value;

            if (totalPeople == 0)
            {
                MessageBox.Show("관람 인원을 먼저 선택해 주세요!", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentTab = tabC.SelectedTab.Text;

            // ★ 핵심 수정: 구역별로 좌석 선택 개수 다르게 검사
            if (currentTab.Contains("중앙") || currentTab.Contains("잔디"))
            {
                if (selectedSeats.Count != 1)
                {
                    MessageBox.Show($"[{currentTab}] 구역은 좌석(구역)을 1개 선택해 주세요.",
                                    "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else // 1루, 3루, 외야
            {
                if (selectedSeats.Count != totalPeople)
                {
                    MessageBox.Show($"선택하신 인원수({totalPeople}명)에 맞게 좌석을 선택해 주세요.\n(현재 선택된 좌석: {selectedSeats.Count}개)",
                                    "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string seatListStr = string.Join(" ", selectedSeats);
            int adult = (int)num_adult.Value;
            int youth = (int)num_youth.Value;

            int adultPrice = currentTab.Contains("중앙") ? 30000 : (currentTab.Contains("잔디") ? 25000 : 15000);
            int youthPrice = currentTab.Contains("중앙") ? 20000 : (currentTab.Contains("잔디") ? 15000 : 10000);
            int total = (adult * adultPrice) + (youth * youthPrice);

            this.Hide();

            Pay pay = new Pay(selectedMatch, currentTab, seatListStr, adult, youth, total);
            pay.ShowDialog();

            this.Close();
        }

        private void btn_event1_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"[관리자 친구 10% 할인쿠폰] 발견!! \n 쿠폰코드 : 승환이짱");
        }
    }
}