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
    public partial class Pay : Form
    {
        private string matchInfo;
        private string zoneInfo;
        private string seatInfo;
        private int adultCount;
        private int youthCount;
        private int totalPrice;

        private Label lbl_summary = new Label();
        private int discountAmount = 0;
        private bool isCouponApplied = false;

        public Pay()
        {
            InitializeComponent();
            InitPayForm();
        }

        public Pay(string match, string zone, string seats, int adult, int youth, int price)
        {
            InitializeComponent();

            this.matchInfo = match;
            this.zoneInfo = zone;
            this.seatInfo = seats;
            this.adultCount = adult;
            this.youthCount = youth;
            this.totalPrice = price;

            InitPayForm();
        }

        private void InitPayForm()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("신용/체크카드");
            comboBox1.Items.Add("현금결제");
            comboBox1.Items.Add("간편결제");
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            if (radioBt_agree != null)
            {
                radioBt_agree.Checked = false;
            }

            SetupPanelSummary();
        }

        private void SetupPanelSummary()
        {
            panel1.Controls.Clear();

            lbl_summary.Dock = DockStyle.Fill;
            lbl_summary.AutoSize = false;
            lbl_summary.TextAlign = ContentAlignment.TopLeft;
            lbl_summary.Font = new Font("맑은 고딕", 10F, FontStyle.Regular);
            lbl_summary.Padding = new Padding(15);

            string game = string.IsNullOrEmpty(matchInfo) ? "한화 이글스 경기" : matchInfo;
            string zone = string.IsNullOrEmpty(zoneInfo) ? "선택 구역" : zoneInfo;
            string seats = string.IsNullOrEmpty(seatInfo) ? "없음" : seatInfo;

            // ★ [수정] 최종 결제 금액 = 원래 금액 - 할인 금액
            int finalPrice = totalPrice - discountAmount;
            if (finalPrice < 0) finalPrice = 0;

            string infoText = $"[ 예매 내역 상세 ]\n" +
                             $"------------------------------------------\n" +
                             $"• 경기 일정 : {game}\n" +
                             $"• 예매 구역 : {zone}\n" +
                             $"• 선택 좌석 : {seats}\n" +
                             $"• 관람 인원 : 성인 {adultCount}명, 청소년 {youthCount}명 (총 {adultCount + youthCount}명)\n" +
                             $"------------------------------------------\n" +
                             $"• 총 주문 금액 : {totalPrice:N0} 원\n" +
                             $"• 쿠폰 할인 : -{discountAmount:N0} 원\n" +
                             $"• 최종 결제 금액 : {finalPrice:N0} 원";

            lbl_summary.Text = infoText;
            panel1.Controls.Add(lbl_summary);
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            if (comboBox1.SelectedItem == null) return;

            string selectedPayMethod = comboBox1.SelectedItem.ToString() ?? "";

            switch (selectedPayMethod)
            {
                case "신용/체크카드":
                    listBox1.Items.Add("현대카드");
                    listBox1.Items.Add("삼성카드");
                    listBox1.Items.Add("NH농협카드");
                    break;

                case "현금결제":
                    listBox1.Items.Add("무통장입금 (계좌이체)");
                    listBox1.Items.Add("현장 현금결제");
                    break;

                case "간편결제":
                    listBox1.Items.Add("삼성페이");
                    listBox1.Items.Add("카카오페이");
                    listBox1.Items.Add("네이버페이");
                    break;
            }

            if (listBox1.Items.Count > 0)
            {
                listBox1.SelectedIndex = 0;
            }


            if (radioBt_agree != null)
            {
                if (selectedPayMethod == "현금결제")
                {
                    radioBt_agree.Checked = false;
                    radioBt_agree.Enabled = false;
                }
                else
                {
                    radioBt_agree.Enabled = true;
                }
            }
        }

        private void btn_pay_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("결제 수단(신용카드/현금/간편결제)을 선택해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return;
            }

            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("상세 결제 수단을 선택해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                listBox1.Focus();
                return;
            }

            string selectedPayMethod = comboBox1.SelectedItem?.ToString() ?? "";
            if (selectedPayMethod != "현금결제")
            {
                if (radioBt_agree != null && !radioBt_agree.Checked)
                {
                    MessageBox.Show("개인정보 이용동의에 동의하셔야 결제가 진행됩니다.", "동의 필요", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    radioBt_agree.Focus();
                    return;
                }
            }

            string reserveCode = ReservationManager.GenerateReservationCode();

           
            int finalPrice = totalPrice - discountAmount;
            if (finalPrice < 0) finalPrice = 0;

            ReservationInfo newInfo = new ReservationInfo
            {
                ReserveCode = reserveCode,
                Match = string.IsNullOrEmpty(matchInfo) ? "한화 이글스 경기" : matchInfo,
                Zone = string.IsNullOrEmpty(zoneInfo) ? "선택 구역" : zoneInfo,
                Seats = string.IsNullOrEmpty(seatInfo) ? "선택 좌석" : seatInfo,
                Adult = adultCount,
                Youth = youthCount,
                TotalPrice = finalPrice, 
                ReserveDate = DateTime.Now
            };

            ReservationManager.ReservationList.Add(newInfo);
            ReservationManager.SaveToFile();

            string selectedCompany = listBox1.SelectedItem?.ToString() ?? "";

            
            MessageBox.Show($"[{selectedCompany}] (으)로 {finalPrice:N0}원 결제가 성공적으로 \n완료되었습니다!\n\n" +
                            $"★ 고객님의 예매번호: [{reserveCode}]\n" +
                            $"[예매 확인] 메뉴에서 위 번호로 내역 조회가 가능합니다.",
                            "결제 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btn_applyCoupon_Click(object sender, EventArgs e)
        {
            if (isCouponApplied)
            {
                MessageBox.Show("이미 쿠폰이 적용되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            string inputCoupon = tb_coupon.Text.Trim().ToUpper();

            if (string.IsNullOrEmpty(inputCoupon))
            {
                MessageBox.Show("쿠폰 번호를 입력해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (inputCoupon == "승환이짱") 
            {
                discountAmount = (int)(totalPrice * 0.1);
                isCouponApplied = true;
                MessageBox.Show($"[관리자 친구 10% 할인쿠폰]이 적용되어 {discountAmount:N0}원 할인되었습니다!", "쿠폰 적용 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (inputCoupon == "꺼드럭보이") 
            {
                discountAmount = (int)(totalPrice * 0.5);
                isCouponApplied = true;
                MessageBox.Show($"[꺼드럭 꺼드럭 50% 할인쿠폰]이 적용되어 {discountAmount:N0}원 할인되었습니다!", "쿠폰 적용 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (inputCoupon == "교수님짱!")
            {
                discountAmount = totalPrice;
                isCouponApplied = true;
                MessageBox.Show("[VIP 무료 관람권]이 적용되어 결제 금액이 0원이 되었습니다!", "쿠폰 적용 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("유효하지 않거나 기간이 만료된 쿠폰 번호입니다.", "쿠폰 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SetupPanelSummary();
        }
    }
}

