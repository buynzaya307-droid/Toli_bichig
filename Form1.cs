using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CSharp_лаборатори
{
    public partial class Form1 : Form
    {
        public class WordItem
        {
            public int Number { get; set; }
            public string English { get; set; }
            public string Mongolian { get; set; }
            public string Russian { get; set; }
        }

        private readonly List<WordItem> allWords = new List<WordItem>();
        private readonly BindingList<string> savedWords = new BindingList<string>();
        private int selectedWordNumber = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetupLanguageComboBox();
            SetupGrids();
            SeedInitialWords();
            WireEvents();
            RefreshWordsGrid();
            RefreshSavedWordsGrid();
            UpdateStatusLabel();
        }

        private void SetupLanguageComboBox()
        {
            if (cmbLanguage.Items.Count == 0)
            {
                cmbLanguage.Items.AddRange(new object[] { "Бүгд", "Англи", "Монгол", "Орос" });
            }

            if (cmbLanguage.SelectedIndex < 0)
            {
                cmbLanguage.SelectedIndex = 0;
            }
        }

        private void SetupGrids()
        {
            dgvWords.AutoGenerateColumns = false;
            dgvWords.AllowUserToAddRows = false;
            dgvWords.MultiSelect = false;
            dgvWords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (dgvWords.Columns.Count == 0)
            {
                dgvWords.Columns.Add("ColumnNo", "№");
                dgvWords.Columns.Add("colEnglish", "Англи");
                dgvWords.Columns.Add("colMongolian", "Монгол");
                dgvWords.Columns.Add("colRussian", "Орос");
            }

            dgvSavedWords.AutoGenerateColumns = false;
            dgvSavedWords.AllowUserToAddRows = false;
            dgvSavedWords.ReadOnly = true;
            dgvSavedWords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (dgvSavedWords.Columns.Count == 0)
            {
                dgvSavedWords.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Санасан үгс",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                });
            }
        }

        private void SeedInitialWords()
        {
            allWords.Clear();
            allWords.AddRange(new[]
            {
                new WordItem { Number = 1,  English = "one",   Mongolian = "нэг",    Russian = "один" },
                new WordItem { Number = 2,  English = "two",   Mongolian = "хоёр",   Russian = "два" },
                new WordItem { Number = 3,  English = "three", Mongolian = "гурав",  Russian = "три" },
                new WordItem { Number = 4,  English = "four",  Mongolian = "дөрөв",  Russian = "четыре" },
                new WordItem { Number = 5,  English = "five",  Mongolian = "тав",    Russian = "пять" },
                new WordItem { Number = 6,  English = "six",   Mongolian = "зургаа", Russian = "шесть" },
                new WordItem { Number = 7,  English = "seven", Mongolian = "долоо",  Russian = "семь" },
                new WordItem { Number = 8,  English = "eight", Mongolian = "найм",   Russian = "восемь" },
                new WordItem { Number = 9,  English = "nine",  Mongolian = "ес",     Russian = "девять" },
                new WordItem { Number = 10, English = "ten",   Mongolian = "арав",   Russian = "десять" }
            });
        }

        private void WireEvents()
        {
            txtSearch.TextChanged += (s, e) => RefreshWordsGrid();
            cmbLanguage.SelectedIndexChanged += (s, e) => RefreshWordsGrid();

            dgvWords.SelectionChanged += dgvWords_SelectionChanged;
            dgvWords.CellClick += dgvWords_SelectionChanged;

            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSave.Click += btnSave_Click;
            btnAbout.Click += btnAbout_Click;
        }

        private void RefreshWordsGrid()
        {
            string rawSearch = txtSearch.Text.Trim();
            string query = (rawSearch == "Хайх үг...") ? "" : rawSearch.ToLowerInvariant();

            string lang = (cmbLanguage.SelectedItem?.ToString() ?? "Бүгд").Trim();

            var filtered = allWords.Where(w =>
            {
                if (string.IsNullOrEmpty(query)) return true;

                string eng = (w.English ?? "").ToLowerInvariant();
                string mon = (w.Mongolian ?? "").ToLowerInvariant();
                string rus = (w.Russian ?? "").ToLowerInvariant();

                switch (lang)
                {
                    case "Англи":
                        return eng.Contains(query);
                    case "Монгол":
                        return mon.Contains(query);
                    case "Орос":
                        return rus.Contains(query);
                    default:
                        return eng.Contains(query) || mon.Contains(query) || rus.Contains(query);
                }
            }).ToList();

            dgvWords.Rows.Clear();
            foreach (var item in filtered)
            {
                dgvWords.Rows.Add(item.Number, item.English, item.Mongolian, item.Russian);
            }

            UpdateStatusLabel();
        }

        private void RefreshSavedWordsGrid()
        {
            dgvSavedWords.Rows.Clear();

            if (savedWords.Count == 0)
            {
                int rowIndex = dgvSavedWords.Rows.Add("Санасан үг алга");
                dgvSavedWords.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Gray;
                dgvSavedWords.ClearSelection();
            }
            else
            {
                foreach (var word in savedWords)
                {
                    dgvSavedWords.Rows.Add(word);
                }
            }
        }

        private void dgvWords_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvWords.CurrentRow == null || dgvWords.CurrentRow.Index < 0) return;

            var row = dgvWords.CurrentRow;
            if (row.Cells[0].Value != null && int.TryParse(row.Cells[0].Value.ToString(), out int num))
            {
                selectedWordNumber = num;
            }

            txtEnglish.Text = row.Cells.Count > 1 ? row.Cells[1].Value?.ToString() ?? "" : "";
            txtMongolian.Text = row.Cells.Count > 2 ? row.Cells[2].Value?.ToString() ?? "" : "";
            txtRussian.Text = row.Cells.Count > 3 ? row.Cells[3].Value?.ToString() ?? "" : "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string eng = txtEnglish.Text.Trim();
            string mon = txtMongolian.Text.Trim();
            string rus = txtRussian.Text.Trim();

            if (string.IsNullOrWhiteSpace(eng) && string.IsNullOrWhiteSpace(mon) && string.IsNullOrWhiteSpace(rus))
            {
                MessageBox.Show("Ядаж нэг хэл дээр үг оруулна уу.", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int nextNo = allWords.Count > 0 ? allWords.Max(x => x.Number) + 1 : 1;

            allWords.Add(new WordItem
            {
                Number = nextNo,
                English = eng,
                Mongolian = mon,
                Russian = rus
            });

            RefreshWordsGrid();
            ClearInputs();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedWordNumber <= 0)
            {
                MessageBox.Show("Засах үгээ хүснэгтээс сонгоно уу.", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var target = allWords.FirstOrDefault(x => x.Number == selectedWordNumber);
            if (target == null) return;

            target.English = txtEnglish.Text.Trim();
            target.Mongolian = txtMongolian.Text.Trim();
            target.Russian = txtRussian.Text.Trim();

            RefreshWordsGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedWordNumber <= 0)
            {
                MessageBox.Show("Устгах үгээ хүснэгтээс сонгоно уу.", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var target = allWords.FirstOrDefault(x => x.Number == selectedWordNumber);
            if (target == null) return;

            allWords.Remove(target);
            RenumberWords();
            RefreshWordsGrid();
            ClearInputs();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
            txtSearch.Clear();
            if (cmbLanguage.Items.Count > 0)
            {
                cmbLanguage.SelectedIndex = 0;
            }
            selectedWordNumber = -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string eng = txtEnglish.Text.Trim();
            string mon = txtMongolian.Text.Trim();
            string rus = txtRussian.Text.Trim();

            if (string.IsNullOrWhiteSpace(eng) && string.IsNullOrWhiteSpace(mon) && string.IsNullOrWhiteSpace(rus))
            {
                MessageBox.Show("Санах үг сонгох эсвэл бичнэ үү.", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string displayText = $"{eng} - {mon} - {rus}".Trim(' ', '-');
            if (!savedWords.Contains(displayText))
            {
                savedWords.Add(displayText);
                RefreshSavedWordsGrid();
            }

            UpdateStatusLabel();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            string info =
                "Толь бичиг\n" +
                "Хувилбар: 1.0.0.1\n\n" +
                "Англи – Монгол – Орос толь бичиг.\n\n" +
                "Оюутны код: M.SW24D005\n" +
                "Оюутан: Буянзаяа\n" +
                "Хийсэн он 2026";

            MessageBox.Show(
                info,
                "Програмын тухай",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void ClearInputs()
        {
            txtEnglish.Clear();
            txtMongolian.Clear();
            txtRussian.Clear();
        }

        private void RenumberWords()
        {
            for (int i = 0; i < allWords.Count; i++)
            {
                allWords[i].Number = i + 1;
            }
        }

        private void UpdateStatusLabel()
        {
            toolStripStatusLabel1.Text = $"Нийт: {allWords.Count} үг · Санасан: {savedWords.Count}";
        }
    }
}