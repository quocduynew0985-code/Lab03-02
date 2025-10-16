namespace Lab03_02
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            hệThốngToolStripMenuItem = new ToolStripMenuItem();
            NewDocumentMenuItem = new ToolStripMenuItem();
            mởTậpTinToolStripMenuItem = new ToolStripMenuItem();
            lưuNộiDungVănBảnToolStripMenuItem = new ToolStripMenuItem();
            thoátToolStripMenuItem = new ToolStripMenuItem();
            FontMenuItem = new ToolStripMenuItem();
            richText = new RichTextBox();
            toolStrip1 = new ToolStrip();
            btnOpen = new ToolStripButton();
            bntSave = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            cmbFonts = new ToolStripComboBox();
            cmbSize = new ToolStripComboBox();
            BoldButton = new ToolStripButton();
            ItalicButton = new ToolStripButton();
            UnderlineButton = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { hệThốngToolStripMenuItem, FontMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            hệThốngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { NewDocumentMenuItem, mởTậpTinToolStripMenuItem, lưuNộiDungVănBảnToolStripMenuItem, thoátToolStripMenuItem });
            hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            hệThốngToolStripMenuItem.Size = new Size(72, 20);
            hệThốngToolStripMenuItem.Text = "Hệ Thống";
            // 
            // NewDocumentMenuItem
            // 
            NewDocumentMenuItem.Image = (Image)resources.GetObject("NewDocumentMenuItem.Image");
            NewDocumentMenuItem.Name = "NewDocumentMenuItem";
            NewDocumentMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            NewDocumentMenuItem.Size = new Size(230, 22);
            NewDocumentMenuItem.Text = "Tạo văn bản mới";
            NewDocumentMenuItem.Click += NewDocumentMenuItem_Click;
            // 
            // mởTậpTinToolStripMenuItem
            // 
            mởTậpTinToolStripMenuItem.Image = (Image)resources.GetObject("mởTậpTinToolStripMenuItem.Image");
            mởTậpTinToolStripMenuItem.Name = "mởTậpTinToolStripMenuItem";
            mởTậpTinToolStripMenuItem.Size = new Size(230, 22);
            mởTậpTinToolStripMenuItem.Text = "Mở tập tin";
            mởTậpTinToolStripMenuItem.Click += mởTậpTinToolStripMenuItem_Click;
            // 
            // lưuNộiDungVănBảnToolStripMenuItem
            // 
            lưuNộiDungVănBảnToolStripMenuItem.Image = (Image)resources.GetObject("lưuNộiDungVănBảnToolStripMenuItem.Image");
            lưuNộiDungVănBảnToolStripMenuItem.Name = "lưuNộiDungVănBảnToolStripMenuItem";
            lưuNộiDungVănBảnToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            lưuNộiDungVănBảnToolStripMenuItem.Size = new Size(230, 22);
            lưuNộiDungVănBảnToolStripMenuItem.Text = "Lưu nội dung văn bản";
            lưuNộiDungVănBảnToolStripMenuItem.Click += lưuNộiDungVănBảnToolStripMenuItem_Click;
            // 
            // thoátToolStripMenuItem
            // 
            thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            thoátToolStripMenuItem.Size = new Size(230, 22);
            thoátToolStripMenuItem.Text = "Thoát";
            // 
            // FontMenuItem
            // 
            FontMenuItem.Name = "FontMenuItem";
            FontMenuItem.Size = new Size(75, 20);
            FontMenuItem.Text = "Định Dạng";
            FontMenuItem.Click += FontMenuItem_Click_1;
            // 
            // richText
            // 
            richText.Location = new Point(0, 62);
            richText.Name = "richText";
            richText.Size = new Size(800, 411);
            richText.TabIndex = 2;
            richText.Text = "";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnOpen, bntSave, toolStripSeparator1, cmbFonts, cmbSize, BoldButton, ItalicButton, UnderlineButton, toolStripSeparator2 });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 3;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnOpen
            // 
            btnOpen.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnOpen.Image = (Image)resources.GetObject("btnOpen.Image");
            btnOpen.ImageTransparentColor = Color.Magenta;
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(23, 22);
            btnOpen.Text = "toolStripButton1";
            btnOpen.Click += btnOpen_Click;
            // 
            // bntSave
            // 
            bntSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
            bntSave.Image = (Image)resources.GetObject("bntSave.Image");
            bntSave.ImageTransparentColor = Color.Magenta;
            bntSave.Name = "bntSave";
            bntSave.Size = new Size(23, 22);
            bntSave.Text = "toolStripButton2";
            bntSave.Click += bntSave_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // cmbFonts
            // 
            cmbFonts.Name = "cmbFonts";
            cmbFonts.Size = new Size(121, 25);
            cmbFonts.Click += toolStripComboBox1_Click;
            // 
            // cmbSize
            // 
            cmbSize.Name = "cmbSize";
            cmbSize.Size = new Size(121, 25);
            cmbSize.SelectedIndexChanged += cmbSize_SelectedIndexChanged;
            // 
            // BoldButton
            // 
            BoldButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            BoldButton.Image = (Image)resources.GetObject("BoldButton.Image");
            BoldButton.ImageTransparentColor = Color.Magenta;
            BoldButton.Name = "BoldButton";
            BoldButton.Size = new Size(23, 22);
            BoldButton.Text = "toolStripButton3";
            BoldButton.Click += BoldButton_Click;
            // 
            // ItalicButton
            // 
            ItalicButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ItalicButton.Image = (Image)resources.GetObject("ItalicButton.Image");
            ItalicButton.ImageTransparentColor = Color.Magenta;
            ItalicButton.Name = "ItalicButton";
            ItalicButton.Size = new Size(23, 22);
            ItalicButton.Text = "toolStripButton4";
            ItalicButton.Click += ItalicButton_Click;
            // 
            // UnderlineButton
            // 
            UnderlineButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            UnderlineButton.Image = (Image)resources.GetObject("UnderlineButton.Image");
            UnderlineButton.ImageTransparentColor = Color.Magenta;
            UnderlineButton.Name = "UnderlineButton";
            UnderlineButton.Size = new Size(23, 22);
            UnderlineButton.Text = "toolStripButton5";
            UnderlineButton.Click += UnderlineButton_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 25);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 496);
            Controls.Add(toolStrip1);
            Controls.Add(richText);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Soạn thảo văn bản";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem FontMenuItem;
        private RichTextBox richText;
        private ToolStrip toolStrip1;
        private ToolStripButton btnOpen;
        private ToolStripButton bntSave;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripComboBox cmbFonts;
        private ToolStripComboBox cmbSize;
        private ToolStripButton BoldButton;
        private ToolStripButton ItalicButton;
        private ToolStripButton UnderlineButton;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem NewDocumentMenuItem;
        private ToolStripMenuItem mởTậpTinToolStripMenuItem;
        private ToolStripMenuItem lưuNộiDungVănBảnToolStripMenuItem;
        private ToolStripMenuItem thoátToolStripMenuItem;
    }
}
