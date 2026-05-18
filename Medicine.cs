using System;

namespace MedicineReminder
{
    public class Medicine
    {
        public string Name    { get; set; } = "";
        public string Type    { get; set; } = "";
        public DateTime Time  { get; set; }
        public string Warning { get; set; } = "";
        public bool IsTaken   { get; set; } = false;
        public bool Alerted   { get; set; } = false;  // 오늘 알림 발생 여부

        // DataGridView 바인딩용 읽기 전용 속성
        public string TimeString  => Time.ToString("HH:mm");
        public string StatusText  => IsTaken ? "✅ 복용완료" : "⏳ 대기중";
    }
}
