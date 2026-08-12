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
    public partial class homestatue : Form
    {
        public homestatue()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_event2_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"[장서진은 뭐다? 50% 할인쿠폰] 발견!! \n 쿠폰코드 : 꺼드럭보이");
        }
    }
}
