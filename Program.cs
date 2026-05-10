using System;
using System.Collections.Generic;
using System.Threading;

namespace MedicineReminder
{
    // ─────────────────────────────────────────────
    //  데이터 클래스
    // ─────────────────────────────────────────────
    class Medicine
    {
        public string Name    { get; set; }   // 약 이름
        public string Type    { get; set; }   // 약 종류
        public string Time    { get; set; }   // 복용 시간 (HH:mm)
        public string Warning { get; set; }   // 주의사항
        public bool   Notified { get; set; }  // 오늘 이미 알림 보냈는지
        public bool   Taken    { get; set; }  // 복용 완료 여부
    }

    // ─────────────────────────────────────────────
    //  메인 프로그램
    // ─────────────────────────────────────────────
    class Program
    {
        static List<Medicine> medicines = new List<Medicine>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ShowBanner();

            // ── 메인 메뉴 루프 ──────────────────────
            bool running = true;
            while (running)
            {
                ShowMainMenu();
                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": AddMedicine();       break;
                    case "2": ShowMedicineList();  break;
                    case "3": DeleteMedicine();    break;
                    case "4": StartMonitoring();   break;
                    case "0":
                        running = false;
                        PrintColor("\n프로그램을 종료합니다. 건강 챙기세요! 💊\n",
                                   ConsoleColor.Cyan);
                        break;
                    default:
                        PrintColor("올바른 번호를 입력해주세요.\n", ConsoleColor.Red);
                        break;
                }
            }
        }

        // ─────────────────────────────────────────
        //  시작 배너
        // ─────────────────────────────────────────
        static void ShowBanner()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║                                          ║");
            Console.WriteLine("║        💊  약 시 간  알 리 미  💊        ║");
            Console.WriteLine("║        Medicine Reminder v1.0            ║");
            Console.WriteLine("║                                          ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        // ─────────────────────────────────────────
        //  메인 메뉴
        // ─────────────────────────────────────────
        static void ShowMainMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("┌─────────────────────────────┐");
            Console.WriteLine("│         메인 메뉴            │");
            Console.WriteLine("├─────────────────────────────┤");
            Console.WriteLine("│  1. 약 정보 등록             │");
            Console.WriteLine("│  2. 등록된 약 목록 보기      │");
            Console.WriteLine("│  3. 약 삭제                  │");
            Console.WriteLine("│  4. 알림 모니터링 시작       │");
            Console.WriteLine("│  0. 종료                     │");
            Console.WriteLine("└─────────────────────────────┘");
            Console.ResetColor();
            Console.Write("선택 > ");
        }

        // ─────────────────────────────────────────
        //  약 정보 등록
        // ─────────────────────────────────────────
        static void AddMedicine()
        {
            Console.Clear();
            PrintColor("\n[약 정보 등록]\n", ConsoleColor.Green);
            Console.WriteLine("──────────────────────────────────");

            var med = new Medicine();

            Console.Write("약 이름    : ");
            med.Name = Console.ReadLine();

            Console.Write("약 종류    : ");
            med.Type = Console.ReadLine();

            Console.Write("복용 시간  : ");
            string timeInput = Console.ReadLine();
            // 간단한 형식 검증
            if (!IsValidTime(timeInput))
            {
                PrintColor("⚠ 시간 형식이 올바르지 않습니다. (예: 14:00)\n", ConsoleColor.Red);
                PressAnyKey();
                return;
            }
            med.Time = timeInput;

            Console.Write("주의사항   : ");
            med.Warning = Console.ReadLine();

            medicines.Add(med);

            PrintColor($"\n✅ '{med.Name}' 이(가) 등록되었습니다!\n", ConsoleColor.Green);
            PressAnyKey();
        }

        // ─────────────────────────────────────────
        //  약 목록 출력
        // ─────────────────────────────────────────
        static void ShowMedicineList()
        {
            Console.Clear();
            PrintColor("\n[등록된 약 목록]\n", ConsoleColor.Green);

            if (medicines.Count == 0)
            {
                PrintColor("등록된 약이 없습니다.\n", ConsoleColor.DarkGray);
                PressAnyKey();
                return;
            }

            for (int i = 0; i < medicines.Count; i++)
            {
                var m = medicines[i];
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"┌─── [{i + 1}번] ─────────────────────────────");
                Console.ResetColor();
                Console.WriteLine($"│ 이름     : {m.Name}");
                Console.WriteLine($"│ 종류     : {m.Type}");
                Console.WriteLine($"│ 복용시간 : {m.Time}");
                Console.WriteLine($"│ 주의사항 : {m.Warning}");
                Console.ForegroundColor = m.Taken ? ConsoleColor.Green : ConsoleColor.DarkGray;
                Console.WriteLine($"│ 상태     : {(m.Taken ? "✅ 복용 완료" : "⏳ 대기 중")}");
                Console.ResetColor();
                Console.WriteLine("└─────────────────────────────────────────");
            }

            PressAnyKey();
        }

        // ─────────────────────────────────────────
        //  약 삭제
        // ─────────────────────────────────────────
        static void DeleteMedicine()
        {
            Console.Clear();
            PrintColor("\n[약 삭제]\n", ConsoleColor.Red);

            if (medicines.Count == 0)
            {
                PrintColor("삭제할 약이 없습니다.\n", ConsoleColor.DarkGray);
                PressAnyKey();
                return;
            }

            for (int i = 0; i < medicines.Count; i++)
                Console.WriteLine($"  {i + 1}. {medicines[i].Name} ({medicines[i].Time})");

            Console.Write("\n삭제할 번호 > ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 1 && idx <= medicines.Count)
            {
                string name = medicines[idx - 1].Name;
                medicines.RemoveAt(idx - 1);
                PrintColor($"'{name}' 삭제 완료.\n", ConsoleColor.Green);
            }
            else
            {
                PrintColor("올바른 번호가 아닙니다.\n", ConsoleColor.Red);
            }

            PressAnyKey();
        }

        // ─────────────────────────────────────────
        //  모니터링 (핵심 기능)
        // ─────────────────────────────────────────
        static void StartMonitoring()
        {
            if (medicines.Count == 0)
            {
                PrintColor("\n먼저 약을 등록해주세요!\n", ConsoleColor.Red);
                PressAnyKey();
                return;
            }

            // 복용 상태 초기화
            foreach (var m in medicines) { m.Notified = false; m.Taken = false; }

            Console.Clear();
            PrintColor("⏰ 모니터링 시작! (종료하려면 Ctrl+C 또는 Q)\n", ConsoleColor.Cyan);
            Console.WriteLine("──────────────────────────────────────────");

            while (true)
            {
                // Q 키 누르면 메인메뉴로
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Q)
                    {
                        PrintColor("\n메인 메뉴로 돌아갑니다.\n", ConsoleColor.Yellow);
                        return;
                    }
                }

                string now = DateTime.Now.ToString("HH:mm");

                // 자정이 지나면 알림 초기화 (하루 반복)
                if (now == "00:00")
                {
                    foreach (var m in medicines) { m.Notified = false; m.Taken = false; }
                }

                // 현재 시간 표시 (매 루프마다 같은 줄 덮어쓰기)
                Console.SetCursorPosition(0, 2);
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($"  현재 시각: {DateTime.Now:HH:mm:ss}   약 {medicines.Count}개 등록됨   [Q] 종료   ");
                Console.ResetColor();

                foreach (var med in medicines)
                {
                    if (med.Time == now && !med.Notified && !med.Taken)
                    {
                        med.Notified = true;
                        ShowAlert(med);
                    }
                }

                Thread.Sleep(1000); // 1초 대기
            }
        }

        // ─────────────────────────────────────────
        //  알림 출력
        // ─────────────────────────────────────────
        static void ShowAlert(Medicine med)
        {
            // 소리
            try { Console.Beep(880, 300); Thread.Sleep(100);
                  Console.Beep(1100, 300); Thread.Sleep(100);
                  Console.Beep(880, 500); }
            catch { /* 일부 환경에서 Beep 미지원 */ }

            Console.Clear();

            // 깜빡이는 헤더 효과 (3회)
            for (int i = 0; i < 3; i++)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  ██████████████████████████████████████");
                Console.WriteLine("  ██   💊  약 복용 시간입니다!  💊   ██");
                Console.WriteLine("  ██████████████████████████████████████");
                Console.ResetColor();
                Thread.Sleep(400);
                Console.SetCursorPosition(0, 1);
                Console.Write(new string(' ', 45));
                Console.Write(new string(' ', 45));
                Console.Write(new string(' ', 45));
                Console.SetCursorPosition(0, 1);
                Thread.Sleep(200);
            }

            // 최종 알림 박스
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n  ╔══════════════════════════════════════╗");
            Console.WriteLine("  ║      💊  약 복용 시간입니다!  💊    ║");
            Console.WriteLine("  ╠══════════════════════════════════════╣");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  ║  약 이름  : {med.Name,-26}║");
            Console.WriteLine($"  ║  약 종류  : {med.Type,-26}║");
            Console.WriteLine($"  ║  복용시간 : {med.Time,-26}║");
            Console.WriteLine($"  ║  주의사항 : {med.Warning,-26}║");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ╚══════════════════════════════════════╝");
            Console.ResetColor();

            PrintColor("\n  ✅ 복용 완료 후 Enter를 누르세요...", ConsoleColor.Cyan);
            Console.ReadLine();

            med.Taken = true;
            PrintColor($"\n  '{med.Name}' 복용 완료 처리되었습니다! 👍\n", ConsoleColor.Green);
            Thread.Sleep(1500);
            Console.Clear();
            PrintColor("⏰ 모니터링 중... [Q]를 누르면 메인메뉴로\n", ConsoleColor.Cyan);
            Console.WriteLine("──────────────────────────────────────────");
        }

        // ─────────────────────────────────────────
        //  유틸리티
        // ─────────────────────────────────────────
        static bool IsValidTime(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            var parts = input.Split(':');
            if (parts.Length != 2) return false;
            if (!int.TryParse(parts[0], out int h) || !int.TryParse(parts[1], out int m)) return false;
            return h >= 0 && h <= 23 && m >= 0 && m <= 59;
        }

        static void PrintColor(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }

        static void PressAnyKey()
        {
            PrintColor("\n아무 키나 누르세요...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
            Console.Clear();
            ShowBanner();
        }
    }
}