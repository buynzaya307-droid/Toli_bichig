namespace CSharp_лаборатори
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            label1 = new Label();
            lblLanguage = new Label();
            txtSearch = new TextBox();
            cmbLanguage = new ComboBox();
            lblWordsTitle = new Label();
            lblSavedTitle = new Label();
            dgvWords = new DataGridView();
            ColumnNo = new DataGridViewTextBoxColumn();
            colEnglish = new DataGridViewTextBoxColumn();
            colMongolian = new DataGridViewTextBoxColumn();
            colRussian = new DataGridViewTextBoxColumn();
            dgvSavedWords = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnSave = new Button();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lblEnglish = new Label();
            txtEnglish = new TextBox();
            txtMongolian = new TextBox();
            lblMongolian = new Label();
            lblRussian = new Label();
            txtRussian = new TextBox();
            btnAbout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvWords).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSavedWords).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 10);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "Хайх:";
            // 
            // lblLanguage
            // 
            lblLanguage.AutoSize = true;
            lblLanguage.Location = new Point(564, 17);
            lblLanguage.Name = "lblLanguage";
            lblLanguage.Size = new Size(36, 20);
            lblLanguage.TabIndex = 1;
            lblLanguage.Text = "Хэл:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(63, 7);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(347, 27);
            txtSearch.TabIndex = 2;
            txtSearch.Text = "Хайх үг...";
            // 
            // cmbLanguage
            // 
            cmbLanguage.FormattingEnabled = true;
            cmbLanguage.Items.AddRange(new object[] { "Бүгд", "Англи", "Монгол", "Орос" });
            cmbLanguage.Location = new Point(606, 14);
            cmbLanguage.Name = "cmbLanguage";
            cmbLanguage.Size = new Size(151, 28);
            cmbLanguage.TabIndex = 3;
            // 
            // lblWordsTitle
            // 
            lblWordsTitle.AutoSize = true;
            lblWordsTitle.Location = new Point(7, 71);
            lblWordsTitle.Name = "lblWordsTitle";
            lblWordsTitle.Size = new Size(103, 20);
            lblWordsTitle.TabIndex = 4;
            lblWordsTitle.Text = "toli.db · words";
            // 
            // lblSavedTitle
            // 
            lblSavedTitle.AutoSize = true;
            lblSavedTitle.Location = new Point(527, 74);
            lblSavedTitle.Name = "lblSavedTitle";
            lblSavedTitle.Size = new Size(163, 20);
            lblSavedTitle.TabIndex = 5;
            lblSavedTitle.Text = "saved.db · saved_words";
            // 
            // dgvWords
            // 
            dgvWords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWords.BackgroundColor = SystemColors.ButtonFace;
            dgvWords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWords.Columns.AddRange(new DataGridViewColumn[] { ColumnNo, colEnglish, colMongolian, colRussian });
            dgvWords.Location = new Point(12, 106);
            dgvWords.Name = "dgvWords";
            dgvWords.RowHeadersVisible = false;
            dgvWords.RowHeadersWidth = 51;
            dgvWords.Size = new Size(488, 280);
            dgvWords.TabIndex = 6;
            // 
            // ColumnNo
            // 
            ColumnNo.HeaderText = "№";
            ColumnNo.MinimumWidth = 6;
            ColumnNo.Name = "ColumnNo";
            // 
            // colEnglish
            // 
            colEnglish.HeaderText = "Англи";
            colEnglish.MinimumWidth = 6;
            colEnglish.Name = "colEnglish";
            // 
            // colMongolian
            // 
            colMongolian.HeaderText = "Монгол";
            colMongolian.MinimumWidth = 6;
            colMongolian.Name = "colMongolian";
            // 
            // colRussian
            // 
            colRussian.HeaderText = "Орос";
            colRussian.MinimumWidth = 6;
            colRussian.Name = "colRussian";
            // 
            // dgvSavedWords
            // 
            dgvSavedWords.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 192, 0);
            dgvSavedWords.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSavedWords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSavedWords.BackgroundColor = SystemColors.ButtonFace;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.ForestGreen;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = Color.Chartreuse;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSavedWords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSavedWords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSavedWords.Columns.AddRange(new DataGridViewColumn[] { Column1 });
            dgvSavedWords.Location = new Point(527, 106);
            dgvSavedWords.Name = "dgvSavedWords";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvSavedWords.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvSavedWords.RowHeadersVisible = false;
            dgvSavedWords.RowHeadersWidth = 51;
            dgvSavedWords.Size = new Size(230, 180);
            dgvSavedWords.TabIndex = 7;
            // 
            // Column1
            // 
            Column1.HeaderText = "Санасан үгс";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ToolTipText = "Хоосон";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(16, 435);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "+ Нэмэх";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(116, 433);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 9;
            btnEdit.Text = "✎ Засах";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(230, 431);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "🗑 Устгах";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(343, 431);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 11;
            btnClear.Text = "Цэвэрлэх";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(462, 431);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 12;
            btnSave.Text = "Санах";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 477);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 26);
            statusStrip1.TabIndex = 13;
            statusStrip1.Text = "Нийт: 10 үг · Санасан: 0";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(168, 20);
            toolStripStatusLabel1.Text = "Нийт: 10 үг · Санасан: 0";
            // 
            // lblEnglish
            // 
            lblEnglish.AutoSize = true;
            lblEnglish.Location = new Point(16, 399);
            lblEnglish.Name = "lblEnglish";
            lblEnglish.Size = new Size(51, 20);
            lblEnglish.TabIndex = 14;
            lblEnglish.Text = "Англи";
            // 
            // txtEnglish
            // 
            txtEnglish.Location = new Point(66, 396);
            txtEnglish.Name = "txtEnglish";
            txtEnglish.Size = new Size(118, 27);
            txtEnglish.TabIndex = 15;
            // 
            // txtMongolian
            // 
            txtMongolian.Location = new Point(279, 396);
            txtMongolian.Name = "txtMongolian";
            txtMongolian.Size = new Size(125, 27);
            txtMongolian.TabIndex = 16;
            // 
            // lblMongolian
            // 
            lblMongolian.AutoSize = true;
            lblMongolian.Location = new Point(214, 399);
            lblMongolian.Name = "lblMongolian";
            lblMongolian.Size = new Size(63, 20);
            lblMongolian.TabIndex = 17;
            lblMongolian.Text = "Монгол";
            // 
            // lblRussian
            // 
            lblRussian.AutoSize = true;
            lblRussian.Location = new Point(462, 399);
            lblRussian.Name = "lblRussian";
            lblRussian.Size = new Size(45, 20);
            lblRussian.TabIndex = 18;
            lblRussian.Text = "Орос";
            // 
            // txtRussian
            // 
            txtRussian.Location = new Point(511, 396);
            txtRussian.Name = "txtRussian";
            txtRussian.Size = new Size(125, 27);
            txtRussian.TabIndex = 19;
            // 
            // btnAbout
            // 
            btnAbout.BackColor = Color.FromArgb(255, 192, 192);
            btnAbout.Location = new Point(259, 204);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(194, 62);
            btnAbout.TabIndex = 20;
            btnAbout.Text = "Тухай";
            btnAbout.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 503);
            Controls.Add(btnAbout);
            Controls.Add(txtRussian);
            Controls.Add(lblRussian);
            Controls.Add(lblMongolian);
            Controls.Add(txtMongolian);
            Controls.Add(txtEnglish);
            Controls.Add(lblEnglish);
            Controls.Add(statusStrip1);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvSavedWords);
            Controls.Add(dgvWords);
            Controls.Add(lblSavedTitle);
            Controls.Add(lblWordsTitle);
            Controls.Add(cmbLanguage);
            Controls.Add(txtSearch);
            Controls.Add(lblLanguage);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Гурван хэлний толь бичиг";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvWords).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSavedWords).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblLanguage;
        private TextBox txtSearch;
        private ComboBox cmbLanguage;
        private Label lblWordsTitle;
        private Label lblSavedTitle;
        private DataGridView dgvWords;
        private DataGridView dgvSavedWords;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSave;
        private StatusStrip statusStrip1;
        private DataGridViewTextBoxColumn Column1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private DataGridViewTextBoxColumn ColumnNo;
        private DataGridViewTextBoxColumn colEnglish;
        private DataGridViewTextBoxColumn colMongolian;
        private DataGridViewTextBoxColumn colRussian;
        private Label lblEnglish;
        private TextBox txtEnglish;
        private TextBox txtMongolian;
        private Label lblMongolian;
        private Label lblRussian;
        private TextBox txtRussian;
        private Button btnAbout;
    }
}