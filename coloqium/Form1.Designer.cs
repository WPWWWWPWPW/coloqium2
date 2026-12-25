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
            buttonAgain = new Button();
            buttonNext = new Button();
            menuStripMenu = new MenuStrip();
            текстToolStripMenuItem = new ToolStripMenuItem();
            начатьЗановоToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            button1 = new Button();
            menuStripMenu.SuspendLayout();
            SuspendLayout();
            // 
            // buttonAgain
            // 
            buttonAgain.Location = new Point(988, 392);
            buttonAgain.Name = "buttonAgain";
            buttonAgain.Size = new Size(75, 23);
            buttonAgain.TabIndex = 0;
            buttonAgain.Text = "button1";
            buttonAgain.UseVisualStyleBackColor = true;
            // 
            // buttonNext
            // 
            buttonNext.Location = new Point(91, 229);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(75, 23);
            buttonNext.TabIndex = 1;
            buttonNext.Text = "button2";
            buttonNext.UseVisualStyleBackColor = true;
            // 
            // menuStripMenu
            // 
            menuStripMenu.Items.AddRange(new ToolStripItem[] { текстToolStripMenuItem, справкаToolStripMenuItem });
            menuStripMenu.Location = new Point(0, 0);
            menuStripMenu.Name = "menuStripMenu";
            menuStripMenu.Size = new Size(1179, 24);
            menuStripMenu.TabIndex = 2;
            menuStripMenu.Text = "menuStrip1";
            // 
            // текстToolStripMenuItem
            // 
            текстToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { начатьЗановоToolStripMenuItem });
            текстToolStripMenuItem.Name = "текстToolStripMenuItem";
            текстToolStripMenuItem.Size = new Size(48, 20);
            текстToolStripMenuItem.Text = "Текст";
            // 
            // начатьЗановоToolStripMenuItem
            // 
            начатьЗановоToolStripMenuItem.Name = "начатьЗановоToolStripMenuItem";
            начатьЗановоToolStripMenuItem.Size = new Size(154, 22);
            начатьЗановоToolStripMenuItem.Text = "Начать заново";
            начатьЗановоToolStripMenuItem.Click += начатьЗановоToolStripMenuItem_Click;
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
            оПрограммеToolStripMenuItem.Size = new Size(180, 22);
            оПрограммеToolStripMenuItem.Text = "О программе";
            // 
            // button1
            // 
            button1.Location = new Point(561, 154);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 3;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1179, 691);
            Controls.Add(button1);
            Controls.Add(buttonNext);
            Controls.Add(buttonAgain);
            Controls.Add(menuStripMenu);
            MainMenuStrip = menuStripMenu;
            Name = "FormMain";
            Text = "Викторина";
            menuStripMenu.ResumeLayout(false);
            menuStripMenu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonAgain;
        private Button buttonNext;
        private MenuStrip menuStripMenu;
        private ToolStripMenuItem текстToolStripMenuItem;
        private ToolStripMenuItem начатьЗановоToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private Button button1;
    }
}
