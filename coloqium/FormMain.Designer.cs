namespace coloqium
{
    partial class FormMain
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
            buttonRestart = new Button();
            buttonNext = new Button();
            menuStripMenu = new MenuStrip();
            тестToolStripMenuItem = new ToolStripMenuItem();
            начатьЗановоToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            labelStatus = new Label();
            labelQuestion = new Label();
            radioButton1 = new RadioButton();
            listBoxResults = new ListBox();
            checkBoxOnlyErrors = new CheckBox();
            groupBox1 = new GroupBox();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            menuStripMenu.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // buttonRestart
            // 
            buttonRestart.Location = new Point(584, 517);
            buttonRestart.Name = "buttonRestart";
            buttonRestart.Size = new Size(189, 37);
            buttonRestart.TabIndex = 0;
            buttonRestart.Text = "Начать заново";
            buttonRestart.UseVisualStyleBackColor = true;
            // 
            // buttonNext
            // 
            buttonNext.Location = new Point(18, 332);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(111, 26);
            buttonNext.TabIndex = 1;
            buttonNext.Text = "Далее";
            buttonNext.UseVisualStyleBackColor = true;
            buttonNext.Click += buttonNext_Click;
            // 
            // menuStripMenu
            // 
            menuStripMenu.Items.AddRange(new ToolStripItem[] { тестToolStripMenuItem, справкаToolStripMenuItem });
            menuStripMenu.Location = new Point(0, 0);
            menuStripMenu.Name = "menuStripMenu";
            menuStripMenu.Size = new Size(1179, 24);
            menuStripMenu.TabIndex = 2;
            menuStripMenu.Text = "menuStrip1";
            // 
            // тестToolStripMenuItem
            // 
            тестToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { начатьЗановоToolStripMenuItem });
            тестToolStripMenuItem.Name = "тестToolStripMenuItem";
            тестToolStripMenuItem.Size = new Size(48, 20);
            тестToolStripMenuItem.Text = "Текст";
            // 
            // начатьЗановоToolStripMenuItem
            // 
            начатьЗановоToolStripMenuItem.Name = "начатьЗановоToolStripMenuItem";
            начатьЗановоToolStripMenuItem.Size = new Size(180, 22);
            начатьЗановоToolStripMenuItem.Text = "Начать заново";
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оПрограммеToolStripMenuItem });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(65, 20);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(149, 22);
            оПрограммеToolStripMenuItem.Text = "О программе";
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(12, 24);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(38, 15);
            labelStatus.TabIndex = 3;
            labelStatus.Text = "label1";
            // 
            // labelQuestion
            // 
            labelQuestion.AutoSize = true;
            labelQuestion.Location = new Point(12, 73);
            labelQuestion.Name = "labelQuestion";
            labelQuestion.Size = new Size(38, 15);
            labelQuestion.TabIndex = 4;
            labelQuestion.Text = "label2";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(6, 22);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(94, 19);
            radioButton1.TabIndex = 5;
            radioButton1.TabStop = true;
            radioButton1.Text = "radioButton1";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // listBoxResults
            // 
            listBoxResults.FormattingEnabled = true;
            listBoxResults.Items.AddRange(new object[] { " " });
            listBoxResults.Location = new Point(12, 472);
            listBoxResults.Name = "listBoxResults";
            listBoxResults.Size = new Size(534, 184);
            listBoxResults.TabIndex = 6;
            // 
            // checkBoxOnlyErrors
            // 
            checkBoxOnlyErrors.AutoSize = true;
            checkBoxOnlyErrors.Location = new Point(584, 472);
            checkBoxOnlyErrors.Name = "checkBoxOnlyErrors";
            checkBoxOnlyErrors.Size = new Size(113, 19);
            checkBoxOnlyErrors.TabIndex = 7;
            checkBoxOnlyErrors.Text = "Только ошибки";
            checkBoxOnlyErrors.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton3);
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Location = new Point(12, 123);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(282, 177);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(6, 140);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(94, 19);
            radioButton3.TabIndex = 9;
            radioButton3.TabStop = true;
            radioButton3.Text = "radioButton3";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(6, 80);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(94, 19);
            radioButton2.TabIndex = 9;
            radioButton2.TabStop = true;
            radioButton2.Text = "radioButton2";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1179, 691);
            Controls.Add(groupBox1);
            Controls.Add(checkBoxOnlyErrors);
            Controls.Add(listBoxResults);
            Controls.Add(labelQuestion);
            Controls.Add(labelStatus);
            Controls.Add(buttonNext);
            Controls.Add(buttonRestart);
            Controls.Add(menuStripMenu);
            MainMenuStrip = menuStripMenu;
            Name = "FormMain";
            Text = "Викторина";
            menuStripMenu.ResumeLayout(false);
            menuStripMenu.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonRestart;
        private Button buttonNext;
        private MenuStrip menuStripMenu;
        private ToolStripMenuItem тестToolStripMenuItem;
        private ToolStripMenuItem начатьЗановоToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private Label labelStatus;
        private Label labelQuestion;
        private RadioButton radioButton1;
        private ListBox listBoxResults;
        private CheckBox checkBoxOnlyErrors;
        private GroupBox groupBox1;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
    }
}
