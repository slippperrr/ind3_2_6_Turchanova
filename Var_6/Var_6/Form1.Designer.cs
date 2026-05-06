namespace Var_6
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
            btnKeyboard = new Button();
            btnFile = new Button();
            btnShowAll = new Button();
            txtWord = new TextBox();
            btnSearch = new Button();
            btnDelete = new Button();
            btnExit = new Button();
            lstOutput = new ListBox();
            txtPages = new TextBox();
            txtFileName = new TextBox();
            SuspendLayout();
            // 
            // btnKeyboard
            // 
            btnKeyboard.Location = new Point(70, 39);
            btnKeyboard.Name = "btnKeyboard";
            btnKeyboard.Size = new Size(166, 66);
            btnKeyboard.TabIndex = 0;
            btnKeyboard.Text = "Сформировать с клавиатуры";
            btnKeyboard.UseVisualStyleBackColor = true;
            btnKeyboard.Click += btnKeyboard_Click;
            // 
            // btnFile
            // 
            btnFile.Location = new Point(271, 39);
            btnFile.Name = "btnFile";
            btnFile.Size = new Size(155, 66);
            btnFile.TabIndex = 1;
            btnFile.Text = "Сформировать из файла";
            btnFile.UseVisualStyleBackColor = true;
            btnFile.Click += btnFile_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(459, 39);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(128, 66);
            btnShowAll.TabIndex = 2;
            btnShowAll.Text = "Показать всё";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // txtWord
            // 
            txtWord.Location = new Point(70, 129);
            txtWord.Name = "txtWord";
            txtWord.PlaceholderText = "Введите слово";
            txtWord.Size = new Size(150, 31);
            txtWord.TabIndex = 3;
            txtWord.TextChanged += txtWord_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(459, 241);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(128, 34);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Найти";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(459, 181);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(128, 34);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(459, 300);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(128, 34);
            btnExit.TabIndex = 6;
            btnExit.Text = "Выход";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lstOutput
            // 
            lstOutput.FormattingEnabled = true;
            lstOutput.Location = new Point(70, 181);
            lstOutput.Name = "lstOutput";
            lstOutput.Size = new Size(351, 229);
            lstOutput.TabIndex = 7;
            lstOutput.SelectedIndexChanged += lstOutput_SelectedIndexChanged;
            // 
            // txtPages
            // 
            txtPages.Location = new Point(271, 129);
            txtPages.Name = "txtPages";
            txtPages.PlaceholderText = "Введите страницы";
            txtPages.Size = new Size(150, 31);
            txtPages.TabIndex = 8;
            // 
            // txtFileName
            // 
            txtFileName.Location = new Point(459, 129);
            txtFileName.Name = "txtFileName";
            txtFileName.PlaceholderText = "Введите название файла";
            txtFileName.Size = new Size(212, 31);
            txtFileName.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtFileName);
            Controls.Add(txtPages);
            Controls.Add(lstOutput);
            Controls.Add(btnExit);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(txtWord);
            Controls.Add(btnShowAll);
            Controls.Add(btnFile);
            Controls.Add(btnKeyboard);
            Name = "Form1";
            Text = "Предметный указатель";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnKeyboard;
        private Button btnFile;
        private Button btnShowAll;
        private TextBox txtWord;
        private Button btnSearch;
        private Button btnDelete;
        private Button btnExit;
        private ListBox lstOutput;
        private TextBox txtPages;
        private TextBox txtFileName;
    }
}
