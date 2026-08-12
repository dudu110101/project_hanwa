using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; 

namespace project_hanwa
{
    public class ReservationInfo
    {
        public string ReserveCode { get; set; } = string.Empty;
        public string Match { get; set; } = string.Empty;
        public string Zone { get; set; } = string.Empty;
        public string Seats { get; set; } = string.Empty;
        public int Adult { get; set; }
        public int Youth { get; set; }
        public int TotalPrice { get; set; }
        public DateTime ReserveDate { get; set; }
    }

    public static class ReservationManager
    {
        public static List<ReservationInfo> ReservationList = new List<ReservationInfo>();
        private static string filePath = "reservations.csv";

        public static string GenerateReservationCode()
        {
            Random rand = new Random();
            string code;

            do
            {
                char c1 = (char)rand.Next('A', 'Z' + 1);
                char c2 = (char)rand.Next('A', 'Z' + 1);
                int num = rand.Next(1000, 10000);

                code = $"{c1}{c2}{num}";
            }
            while (ReservationList.Any(r => r.ReserveCode == code));

            return code;
        }
        public static void SaveToFile()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, false, new UTF8Encoding(true)))
                {
                    sw.WriteLine("예매번호,경기일정,구역,좌석,성인,청소년,결제금액,결제일시");

                    foreach (var r in ReservationList)
                    {
                        string line = $"{r.ReserveCode},{r.Match},{r.Zone},{r.Seats},{r.Adult},{r.Youth},{r.TotalPrice},{r.ReserveDate:yyyy-MM-dd HH:mm:ss}";
                        sw.WriteLine(line);
                    }
                }
            }
            catch (IOException)
            {
                MessageBox.Show("파일 저장 실패: 'reservations.csv' 파일이 엑셀 등 다른 프로그램에서 열려 있는지 확인하고 닫아주세요.",
                                "저장 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"파일 저장 중 오류가 발생했습니다.\n오류 내용: {ex.Message}",
                                "저장 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        public static void LoadFromFile()
        {
            if (!File.Exists(filePath)) return;

            try
            {
                ReservationList.Clear();
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;

                    string[] tokens = lines[i].Split(',');
                    if (tokens.Length >= 8)
                    {
                        int.TryParse(tokens[4], out int adult);
                        int.TryParse(tokens[5], out int youth);
                        int.TryParse(tokens[6], out int totalPrice);
                        DateTime.TryParse(tokens[7], out DateTime reserveDate);

                        ReservationInfo info = new ReservationInfo
                        {
                            ReserveCode = tokens[0],
                            Match = tokens[1],
                            Zone = tokens[2],
                            Seats = tokens[3],
                            Adult = adult,
                            Youth = youth,
                            TotalPrice = totalPrice,
                            ReserveDate = reserveDate
                        };
                        ReservationList.Add(info);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"기존 예매 내역 파일을 불러오는 중 오류가 발생했습니다.\n오류 내용: {ex.Message}",
                                "불러오기 오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}