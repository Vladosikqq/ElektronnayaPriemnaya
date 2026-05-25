using System;
using System.Drawing;
using System.Windows.Forms;

namespace ElektronnayaPriemnaya
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Электронная приёмная колледжа";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 248, 255);
            ShowMainMenu();
        }

        private void ShowMainMenu()
        {
            this.Controls.Clear();

            Label lblTitle = new Label()
            {
                Text = "🏫 ЭЛЕКТРОННАЯ ПРИЁМНАЯ КОЛЛЕДЖА",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 70, 150),
                Location = new Point(250, 30),
                Size = new Size(450, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnAbitu = CreateButton("👨‍🎓 Абитуриент", 100);
            Button btnOperator = CreateButton("👨‍💼 Оператор", 170);
            Button btnPred = CreateButton("👔 Председатель", 240);
            Button btnAdmin = CreateButton("⚙️ Администратор", 310);
            Button btnReg = CreateButton("📝 Регистрация", 380);
            Button btnExit = CreateButton("🚪 Выход", 450);

            btnAbitu.Click += (s, e) => ShowLoginForm("Абитуриент");
            btnOperator.Click += (s, e) => ShowZayavkiList();
            btnPred.Click += (s, e) => ShowPredMenu();
            btnAdmin.Click += (s, e) => ShowAdminMenu();
            btnReg.Click += (s, e) => ShowRegForm();
            btnExit.Click += (s, e) => Application.Exit();

            this.Controls.Add(lblTitle);
            this.Controls.Add(btnAbitu);
            this.Controls.Add(btnOperator);
            this.Controls.Add(btnPred);
            this.Controls.Add(btnAdmin);
            this.Controls.Add(btnReg);
            this.Controls.Add(btnExit);
        }

        private Button CreateButton(string text, int y)
        {
            return new Button()
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(350, y),
                Size = new Size(200, 50),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }

        private void ShowLoginForm(string role)
        {
            this.Controls.Clear();

            Label lblTitle = new Label()
            {
                Text = $"🔐 ВХОД ДЛЯ {role.ToUpper()}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 70, 150),
                Location = new Point(300, 30),
                Size = new Size(300, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblLogin = new Label() { Text = "Логин:", Font = new Font("Segoe UI", 12), Location = new Point(250, 120), Size = new Size(80, 30) };
            TextBox txtLogin = new TextBox() { Location = new Point(350, 120), Size = new Size(200, 30), Font = new Font("Segoe UI", 12) };

            Label lblPass = new Label() { Text = "Пароль:", Font = new Font("Segoe UI", 12), Location = new Point(250, 170), Size = new Size(80, 30) };
            TextBox txtPass = new TextBox() { Location = new Point(350, 170), Size = new Size(200, 30), Font = new Font("Segoe UI", 12), PasswordChar = '*' };

            Button btnLogin = new Button()
            {
                Text = "Войти",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(320, 230),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += (s, e) => MessageBox.Show($"✓ Вход выполнен!\nРоль: {role}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Button btnBack = new Button()
            {
                Text = "Назад",
                Font = new Font("Segoe UI", 12),
                Location = new Point(460, 230),
                Size = new Size(120, 40),
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat
            };
            btnBack.Click += (s, e) => ShowMainMenu();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblLogin);
            this.Controls.Add(txtLogin);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnBack);
        }

        private void ShowRegForm()
        {
            this.Controls.Clear();

            Label lblTitle = new Label()
            {
                Text = "📝 РЕГИСТРАЦИЯ АБИТУРИЕНТА",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 70, 150),
                Location = new Point(250, 20),
                Size = new Size(400, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            string[] fields = { "Фамилия:", "Имя:", "Email:", "Пароль:" };
            TextBox[] txtBoxes = new TextBox[4];
            int y = 90;

            for (int i = 0; i < fields.Length; i++)
            {
                Label lbl = new Label() { Text = fields[i], Font = new Font("Segoe UI", 12), Location = new Point(220, y), Size = new Size(100, 30) };
                txtBoxes[i] = new TextBox() { Location = new Point(340, y), Size = new Size(250, 30), Font = new Font("Segoe UI", 12) };
                if (i == 3) txtBoxes[i].PasswordChar = '*';
                this.Controls.Add(lbl);
                this.Controls.Add(txtBoxes[i]);
                y += 55;
            }

            Button btnReg = new Button()
            {
                Text = "Зарегистрироваться",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(320, 300),
                Size = new Size(180, 40),
                BackColor = Color.FromArgb(0, 150, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnReg.Click += (s, e) => MessageBox.Show("✓ Регистрация прошла успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Button btnBack = new Button()
            {
                Text = "Назад",
                Font = new Font("Segoe UI", 12),
                Location = new Point(520, 300),
                Size = new Size(120, 40),
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat
            };
            btnBack.Click += (s, e) => ShowMainMenu();

            this.Controls.Add(lblTitle);
            this.Controls.Add(btnReg);
            this.Controls.Add(btnBack);
        }

        private void ShowZayavkiList()
        {
            this.Controls.Clear();

            Label lblTitle = new Label()
            {
                Text = "📋 СПИСОК ЗАЯВЛЕНИЙ",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 70, 150),
                Location = new Point(300, 20),
                Size = new Size(300, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            DataGridView dgv = new DataGridView()
            {
                Location = new Point(50, 80),
                Size = new Size(780, 380),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10),
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(245, 245, 250) }
            };

            dgv.Columns.Add("ID", "ID");
            dgv.Columns.Add("FIO", "ФИО АБИТУРИЕНТА");
            dgv.Columns.Add("Special", "СПЕЦИАЛЬНОСТЬ");
            dgv.Columns.Add("Status", "СТАТУС");

            dgv.Rows.Add("101", "Иванов Алексей", "Информационные системы", "На проверке");
            dgv.Rows.Add("102", "Петрова Светлана", "Экономика и бухучёт", "Требует исправления");
            dgv.Rows.Add("103", "Сидоров Кирилл", "Технология машиностроения", "Принято");
            dgv.Rows.Add("104", "Кузнецова Ольга", "Информационные системы", "Новая");
            dgv.Rows.Add("105", "Воронов Дмитрий", "Экономика и бухучёт", "Новая");
            dgv.Rows.Add("106", "Морозов Андрей", "Технология машиностроения", "На проверке");
            dgv.Rows.Add("107", "Соколова Елена", "Информационные системы", "Принято");

            Button btnBack = new Button()
            {
                Text = "◀ Назад",
                Font = new Font("Segoe UI", 11),
                Location = new Point(750, 480),
                Size = new Size(120, 40),
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat
            };
            btnBack.Click += (s, e) => ShowMainMenu();

            this.Controls.Add(lblTitle);
            this.Controls.Add(dgv);
            this.Controls.Add(btnBack);
        }

        private void ShowPredMenu()
        {
            this.Controls.Clear();

            Label lblTitle = new Label()
            {
                Text = "👔 ПАНЕЛЬ ПРЕДСЕДАТЕЛЯ",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 70, 150),
                Location = new Point(250, 20),
                Size = new Size(400, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnRating = CreateButton("📊 Рейтинговый список", 100);
            Button btnStats = CreateButton("📈 Статистика и отчёты", 170);
            Button btnSettings = CreateButton("⚙️ Настройки кампании", 240);
            Button btnBack = CreateButton("◀ Назад", 350);
            btnBack.BackColor = Color.LightGray;
            btnBack.ForeColor = Color.Black;

            btnRating.Click += (s, e) => MessageBox.Show("Рейтинговый список абитуриентов\n\n1. Иванов А. - 4.9\n2. Петрова С. - 4.8\n3. Сидоров К. - 4.7", "Рейтинг", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnStats.Click += (s, e) => MessageBox.Show("Статистика приёмной кампании\n\nВсего заявок: 156\nСредний балл: 4.65", "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnSettings.Click += (s, e) => MessageBox.Show("Настройки сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnBack.Click += (s, e) => ShowMainMenu();

            this.Controls.Add(lblTitle);
            this.Controls.Add(btnRating);
            this.Controls.Add(btnStats);
            this.Controls.Add(btnSettings);
            this.Controls.Add(btnBack);
        }

        private void ShowAdminMenu()
        {
            this.Controls.Clear();

            Label lblTitle = new Label()
            {
                Text = "⚙️ ПАНЕЛЬ АДМИНИСТРАТОРА",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 70, 150),
                Location = new Point(250, 20),
                Size = new Size(400, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnUsers = CreateButton("👥 Управление сотрудниками", 100);
            Button btnMonitor = CreateButton("📊 Мониторинг системы", 170);
            Button btnLogs = CreateButton("📜 Журнал событий", 240);
            Button btnBack = CreateButton("◀ Назад", 350);
            btnBack.BackColor = Color.LightGray;
            btnBack.ForeColor = Color.Black;

            btnUsers.Click += (s, e) => MessageBox.Show("Список сотрудников:\n\n1. Петрова С. - Оператор\n2. Сидоров И. - Председатель\n3. Козлов М. - Администратор", "Сотрудники", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnMonitor.Click += (s, e) => MessageBox.Show("Статус сервера: ОНЛАЙН\nДокументов загружено: 1247\nПользователей онлайн: 23", "Мониторинг", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnLogs.Click += (s, e) => MessageBox.Show("10:30 - Вход оператора\n10:15 - Изменение статуса\n09:45 - Загрузка документов", "Логи", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnBack.Click += (s, e) => ShowMainMenu();

            this.Controls.Add(lblTitle);
            this.Controls.Add(btnUsers);
            this.Controls.Add(btnMonitor);
            this.Controls.Add(btnLogs);
            this.Controls.Add(btnBack);
        }
    }
}