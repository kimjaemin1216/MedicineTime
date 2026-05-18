using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace MedicineReminder
{
    public class MainForm : Form
    {
        // ──────────────────────────────────────────────────
        //  필드
        // ──────────────────────────────────────────────────
        private List<Medicine> medicines = new();
        private Color normalBg    = Color.FromArgb(240, 248, 255); // 기본 배경
        private Color alertBg1    = Color.FromArgb(255, 80,  80);  // 알림 깜빡 1
        private Color alertBg2    = Color.FromArgb(255, 200, 50);  // 알림 깜빡 2

        // ──────────────────────────────────────────────────
        //  컨트롤 선언
        // ──────────────────────────────────────────────────
#pragma warning disable CS8618
        private Label      lblTitle;
        private Label      lblClock;

        // 입력 영역
        private GroupBox   grpInput;
        private Label      lblName, lblType, lblTime, lblWarning;
        private TextBox    txtName, txtWarning;
        private ComboBox   cmbType;
        private DateTimePicker dtpTime;

        // 버튼
        private Button btnAdd, btnDelete, btnEdit, btnTaken;

        // 목록
        private DataGridView dgvMedicines;

        // 상태바
        private Label lblStatus;

        // 타이머
        private Timer timerClock;   // 1초 – 시계 + 시간 체크
        private Timer timerBlink;   // 0.5초 – 알림 배경 깜빡임
#pragma warning restore CS8618

        // ──────────────────────────────────────────────────
        //  생성자
        // ──────────────────────────────────────────────────
        public MainForm()
        {
            InitializeComponent();
            LoadData();
            RefreshGrid();
        }

        // ──────────────────────────────────────────────────
        //  UI 초기화
        // ──────────────────────────────────────────────────
        private void InitializeComponent()
        {
            this.Text            = "💊 약시간 – 약 복용 알리미";
            this.Size            = new Size(900, 680);
            this.MinimumSize     = new Size(860, 640);
            this.BackColor       = normalBg;
            this.Font            = new Font("맑은 고딕", 11F);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormClosing    += (s, e) => DataStore.Save(medicines);

            // ── 제목 ─────────────────────────────────────
            lblTitle = new Label
            {
                Text      = "💊  약 복용 알리미",
                Font      = new Font("맑은 고딕", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 90, 180),
                AutoSize  = true,
                Location  = new Point(20, 16)
            };

            lblClock = new Label
            {
                Text      = DateTime.Now.ToString("HH:mm:ss"),
                Font      = new Font("맑은 고딕", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 60),
                AutoSize  = true,
                Location  = new Point(700, 22)
            };

            var lblClockHint = new Label
            {
                Text      = "현재 시간",
                Font      = new Font("맑은 고딕", 9F),
                ForeColor = Color.Gray,
                AutoSize  = true,
                Location  = new Point(720, 50)
            };

            // ── 입력 그룹박스 ─────────────────────────────
            grpInput = new GroupBox
            {
                Text     = "  약 정보 입력",
                Font     = new Font("맑은 고딕", 11F, FontStyle.Bold),
                ForeColor= Color.FromArgb(30, 90, 180),
                Location = new Point(20, 75),
                Size     = new Size(840, 165)
            };

            // 약 이름
            lblName = MakeLabel("약 이름 *", 20, 34);
            txtName = new TextBox { Location = new Point(100, 30), Size = new Size(180, 34), Font = new Font("맑은 고딕", 12F) };

            // 약 종류
            lblType = MakeLabel("약 종류", 310, 34);
            cmbType = new ComboBox
            {
                Location     = new Point(390, 30),
                Size         = new Size(140, 34),
                Font         = new Font("맑은 고딕", 12F),
                DropDownStyle= ComboBoxStyle.DropDownList
            };
            cmbType.Items.AddRange(new[] { "알약", "캡슐", "시럽", "연고", "주사", "기타" });
            cmbType.SelectedIndex = 0;

            // 복용 시간
            lblTime = MakeLabel("복용 시간 *", 555, 34);
            dtpTime = new DateTimePicker
            {
                Location   = new Point(670, 30),
                Size       = new Size(140, 34),
                Format     = DateTimePickerFormat.Custom,
                CustomFormat = "HH:mm",
                ShowUpDown = true,
                Font       = new Font("맑은 고딕", 12F),
                Value      = DateTime.Today.AddHours(DateTime.Now.Hour)
                                          .AddMinutes(DateTime.Now.Minute)
            };

            // 주의사항
            lblWarning = MakeLabel("주의사항", 20, 90);
            txtWarning = new TextBox
            {
                Location  = new Point(100, 86),
                Size      = new Size(710, 60),
                Font      = new Font("맑은 고딕", 11F),
                Multiline = true,
                ScrollBars= ScrollBars.Vertical
            };

            grpInput.Controls.AddRange(new Control[]
                { lblName, txtName, lblType, cmbType,
                  lblTime, dtpTime, lblWarning, txtWarning });

            // ── 버튼 ─────────────────────────────────────
            btnAdd    = MakeButton("➕  약 추가",     Color.FromArgb(40,  140, 60),  20,  260);
            btnDelete = MakeButton("🗑  선택 삭제",   Color.FromArgb(200, 60,  50),  200, 260);
            btnEdit   = MakeButton("✏  수정",         Color.FromArgb(90,  90,  200), 380, 260);
            btnTaken  = MakeButton("✅  복용 완료",   Color.FromArgb(30,  140, 180), 560, 260);

            btnAdd.Click    += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnEdit.Click   += BtnEdit_Click;
            btnTaken.Click  += BtnTaken_Click;

            // ── DataGridView ──────────────────────────────
            dgvMedicines = new DataGridView
            {
                Location            = new Point(20, 320),
                Size                = new Size(840, 300),
                Font                = new Font("맑은 고딕", 12F),
                BackgroundColor     = Color.White,
                RowHeadersVisible   = false,
                AllowUserToAddRows  = false,
                AllowUserToDeleteRows = false,
                ReadOnly            = true,
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor           = Color.FromArgb(200, 210, 230),
                ColumnHeadersHeight = 40,
                RowTemplate         = { Height = 38 }
            };
            dgvMedicines.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            dgvMedicines.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 90, 180);
            dgvMedicines.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMedicines.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMedicines.EnableHeadersVisualStyles = false;

            // 컬럼 정의
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name="colName",    HeaderText="약 이름",    FillWeight=25 });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name="colType",    HeaderText="약 종류",    FillWeight=15 });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name="colTime",    HeaderText="복용 시간",  FillWeight=15 });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name="colWarning", HeaderText="주의사항",   FillWeight=30 });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name="colStatus",  HeaderText="상태",       FillWeight=15 });

            foreach (DataGridViewColumn col in dgvMedicines.Columns)
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMedicines.Columns["colWarning"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvMedicines.CellFormatting += DgvMedicines_CellFormatting;

            // ── 상태 레이블 ───────────────────────────────
            lblStatus = new Label
            {
                Text      = "💡 약을 등록하고 복용 시간을 관리하세요.",
                Font      = new Font("맑은 고딕", 10F),
                ForeColor = Color.DimGray,
                AutoSize  = true,
                Location  = new Point(20, 635)
            };

            // ── 폼에 컨트롤 추가 ──────────────────────────
            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblClock, lblClockHint,
                grpInput,
                btnAdd, btnDelete, btnEdit, btnTaken,
                dgvMedicines,
                lblStatus
            });

            // ── 타이머 설정 ───────────────────────────────
            timerClock = new Timer { Interval = 1000, Enabled = true };
            timerClock.Tick += TimerClock_Tick;

            timerBlink = new Timer { Interval = 500, Enabled = false };
            timerBlink.Tick += TimerBlink_Tick;
        }

        // ──────────────────────────────────────────────────
        //  헬퍼 – 레이블 / 버튼 생성
        // ──────────────────────────────────────────────────
        private Label MakeLabel(string text, int x, int y) => new Label
        {
            Text      = text,
            Font      = new Font("맑은 고딕", 11F),
            ForeColor = Color.FromArgb(50, 50, 50),
            AutoSize  = true,
            Location  = new Point(x, y + 4)
        };

        private Button MakeButton(string text, Color back, int x, int y) => new Button
        {
            Text      = text,
            Font      = new Font("맑은 고딕", 12F, FontStyle.Bold),
            BackColor = back,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Size      = new Size(160, 50),
            Location  = new Point(x, y),
            Cursor    = Cursors.Hand
        };

        // ──────────────────────────────────────────────────
        //  타이머 이벤트
        // ──────────────────────────────────────────────────
        private void TimerClock_Tick(object? sender, EventArgs e)
        {
            // 시계 갱신
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");

            string nowHHmm = DateTime.Now.ToString("HH:mm");

            // 자정 → 알림·복용 상태 초기화
            if (nowHHmm == "00:00")
                foreach (var m in medicines) { m.IsTaken = false; m.Alerted = false; }

            // 복용 시간 체크
            foreach (var med in medicines)
            {
                if (med.IsTaken || med.Alerted) continue;
                if (med.TimeString == nowHHmm)
                {
                    med.Alerted = true;
                    TriggerAlert(med);
                }
            }
        }

        private bool blinkState = false;
        private void TimerBlink_Tick(object? sender, EventArgs e)
        {
            this.BackColor = blinkState ? alertBg1 : alertBg2;
            blinkState = !blinkState;
        }

        // ──────────────────────────────────────────────────
        //  알림 발생
        // ──────────────────────────────────────────────────
        private void TriggerAlert(Medicine med)
        {
            // 배경 깜빡 시작
            timerBlink.Enabled = true;

            // 소리
            try { SystemSounds.Exclamation.Play(); } catch { }

            // 팝업
            string msg =
                $"💊  약 먹을 시간입니다!\n\n" +
                $"  약 이름  :  {med.Name}\n" +
                $"  약 종류  :  {med.Type}\n" +
                $"  복용 시간 :  {med.TimeString}\n" +
                $"  주의사항 :  {(string.IsNullOrWhiteSpace(med.Warning) ? "(없음)" : med.Warning)}\n\n" +
                $"복용 후 목록에서 '복용 완료'를 눌러주세요.";

            MessageBox.Show(msg, "⏰ 약 복용 알림",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 팝업 닫히면 행 강조 남기기
            RefreshGrid();

            // 배경 원래대로 (팝업이 닫힌 뒤)
            timerBlink.Enabled = false;
            this.BackColor = normalBg;
        }

        // ──────────────────────────────────────────────────
        //  버튼 이벤트
        // ──────────────────────────────────────────────────
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            // 유효성 검사
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("약 이름을 입력해주세요.", "입력 오류", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            // 중복 체크
            string newHHmm = dtpTime.Value.ToString("HH:mm");
            if (medicines.Any(m => m.Name.Equals(txtName.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                                && m.TimeString == newHHmm))
            { MessageBox.Show("같은 이름과 시간의 약이 이미 등록되어 있습니다.", "중복", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            medicines.Add(new Medicine
            {
                Name    = txtName.Text.Trim(),
                Type    = cmbType.SelectedItem?.ToString() ?? "",
                Time    = dtpTime.Value,
                Warning = txtWarning.Text.Trim()
            });

            DataStore.Save(medicines);
            RefreshGrid();
            ClearInputs();
            lblStatus.Text = $"✅ '{txtName.Text.Trim()}' 이(가) 등록되었습니다.";
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count == 0)
            { MessageBox.Show("삭제할 약을 선택해주세요.", "선택 없음", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            int idx = dgvMedicines.SelectedRows[0].Index;
            if (idx < 0 || idx >= medicines.Count) return;

            string name = medicines[idx].Name;
            if (MessageBox.Show($"'{name}' 을(를) 삭제하시겠습니까?", "삭제 확인",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                medicines.RemoveAt(idx);
                DataStore.Save(medicines);
                RefreshGrid();
                lblStatus.Text = $"🗑 '{name}' 삭제 완료.";
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count == 0)
            { MessageBox.Show("수정할 약을 선택해주세요.", "선택 없음", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            int idx = dgvMedicines.SelectedRows[0].Index;
            if (idx < 0 || idx >= medicines.Count) return;

            var med = medicines[idx];
            // 입력 폼에 값 채우기
            txtName.Text       = med.Name;
            cmbType.SelectedItem = med.Type;
            if (cmbType.SelectedIndex < 0) cmbType.SelectedIndex = 0;
            dtpTime.Value      = med.Time;
            txtWarning.Text    = med.Warning;

            // 원본 제거 후 재추가 방식
            medicines.RemoveAt(idx);
            RefreshGrid();
            lblStatus.Text = "✏ 내용을 수정한 후 '약 추가' 버튼을 눌러 저장하세요.";
            txtName.Focus();
        }

        private void BtnTaken_Click(object? sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count == 0)
            { MessageBox.Show("복용 완료할 약을 선택해주세요.", "선택 없음", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            int idx = dgvMedicines.SelectedRows[0].Index;
            if (idx < 0 || idx >= medicines.Count) return;

            medicines[idx].IsTaken  = true;
            medicines[idx].Alerted  = true;
            DataStore.Save(medicines);
            RefreshGrid();
            lblStatus.Text = $"💊 '{medicines[idx].Name}' 복용 완료 처리되었습니다.";
        }

        // ──────────────────────────────────────────────────
        //  Grid 갱신 & 행 색상
        // ──────────────────────────────────────────────────
        private void RefreshGrid()
        {
            dgvMedicines.Rows.Clear();
            foreach (var m in medicines)
            {
                dgvMedicines.Rows.Add(
                    m.Name, m.Type, m.TimeString,
                    string.IsNullOrWhiteSpace(m.Warning) ? "-" : m.Warning,
                    m.StatusText);
            }
            // 통계 업데이트
            int total  = medicines.Count;
            int taken  = medicines.Count(m => m.IsTaken);
            if (total > 0)
                lblStatus.Text = $"📊 오늘 복용 완료: {taken} / {total}";
        }

        private void DgvMedicines_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= medicines.Count) return;
            var med = medicines[e.RowIndex];
            var row = dgvMedicines.Rows[e.RowIndex];

            if (med.IsTaken)
            {
                // 복용 완료 → 연한 초록
                row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(60, 130, 60);
            }
            else if (med.Alerted)
            {
                // 알림 발생(미복용) → 연한 빨강
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(180, 30, 30);
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        // ──────────────────────────────────────────────────
        //  기타 헬퍼
        // ──────────────────────────────────────────────────
        private void ClearInputs()
        {
            txtName.Text    = "";
            txtWarning.Text = "";
            cmbType.SelectedIndex = 0;
            dtpTime.Value   = DateTime.Today.AddHours(DateTime.Now.Hour)
                                            .AddMinutes(DateTime.Now.Minute);
        }

        private void LoadData()
        {
            medicines = DataStore.Load();
            // 불러온 약들은 알림 초기화 (프로그램 재시작)
            foreach (var m in medicines) m.Alerted = false;
        }
    }
}