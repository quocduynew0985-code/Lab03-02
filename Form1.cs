using System.Drawing.Text;

namespace Lab03_02
{
    public partial class Form1 : Form
    {
        private string currentFileName = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void CreateNewDocument()
        {
            richText.Clear();
            cmbFonts.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = "14";
        }

        private void OpenFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                richText.LoadFile(openFileDialog.FileName);
            }
        }

        private void SaveFile()
        {
            if (string.IsNullOrEmpty(currentFileName))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    richText.SaveFile(saveFileDialog.FileName);
                    currentFileName = saveFileDialog.FileName;
                }
            }
            else
            {
                richText.SaveFile(currentFileName);
            }
        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {
            {
                richText.Clear();
                cmbFonts.SelectedItem = "Tahoma";
                cmbSize.SelectedItem = "14";
            }
        }

        private void FontMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richText.ForeColor = fontDlg.Color;
                richText.Font = fontDlg.Font;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Tạo dữ liệu cho ComboBox Font
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                cmbFonts.Items.Add(font.Name);
            }

            // Tạo dữ liệu cho ComboBox Size
            for (int size = 8; size <= 72; size++)
            {
                cmbSize.Items.Add(size);
            }

            // Đặt giá trị mặc định cho font và size
            cmbFonts.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = 14;
        }

        private void BoldButton_Click(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                FontStyle style = richText.SelectionFont.Style;
                style = (richText.SelectionFont.Bold ? style & ~FontStyle.Bold : style | FontStyle.Bold);
                richText.SelectionFont = new Font(richText.SelectionFont, style);
            }
        }

        private void ItalicButton_Click(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                FontStyle style = richText.SelectionFont.Style;
                style = (richText.SelectionFont.Italic ? style & ~FontStyle.Italic : style | FontStyle.Italic);
                richText.SelectionFont = new Font(richText.SelectionFont, style);
            }
        }

        private void UnderlineButton_Click(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                FontStyle style = richText.SelectionFont.Style;
                style = (richText.SelectionFont.Underline ? style & ~FontStyle.Underline : style | FontStyle.Underline);
                richText.SelectionFont = new Font(richText.SelectionFont, style);
            }
        }

        private void NewDocumentMenuItem_Click(object sender, EventArgs e)
        {
            Form newDocumentForm = new Form();
            RichTextBox newRichText = new RichTextBox();
            newRichText.Dock = DockStyle.Fill;
            newDocumentForm.Controls.Add(newRichText);
            newDocumentForm.MdiParent = this;
            newDocumentForm.Show();
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            // Chỉ cho phép chọn file *.txt hoặc *.rtf
            openFileDialog.Filter = "Text files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf";
            openFileDialog.Title = "Mở tập tin văn bản";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;

                // Kiểm tra đuôi file để load đúng định dạng
                if (Path.GetExtension(filePath).ToLower() == ".rtf")
                {
                    richText.LoadFile(filePath, RichTextBoxStreamType.RichText);
                }
                else
                {
                    richText.LoadFile(filePath, RichTextBoxStreamType.PlainText);
                }

                // Lưu tên file để dùng cho việc lưu
                currentFileName = filePath;
            }
        }

        private void lưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFileName))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    richText.SaveFile(saveFileDialog.FileName);
                    currentFileName = saveFileDialog.FileName;
                }
            }
            else
            {
                richText.SaveFile(currentFileName);
            }


            if (string.IsNullOrEmpty(currentFileName))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf";
                saveFileDialog.Title = "Lưu tập tin văn bản";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFileName = saveFileDialog.FileName;
                    richText.SaveFile(currentFileName, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Lưu file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                richText.SaveFile(currentFileName, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null && cmbSize.SelectedItem != null)
            {
                float newSize;

                // Chuyển giá trị trong ComboBox thành số thực (float)
                if (float.TryParse(cmbSize.SelectedItem.ToString(), out newSize))
                {
                    Font currentFont = richText.SelectionFont;
                    // Tạo font mới với size mới, giữ lại style hiện tại (đậm, nghiêng, gạch dưới)
                    richText.SelectionFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);
                }
            }
        }

        private void FontMenuItem_Click_1(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;
            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richText.ForeColor = fontDlg.Color;
                richText.Font = fontDlg.Font;
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            richText.Clear();
            cmbFonts.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = "14";
            currentFileName = ""; // Reset tên file hiện tại
        }

        private void bntSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFileName))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf";
                saveFileDialog.Title = "Lưu tập tin văn bản";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFileName = saveFileDialog.FileName;
                    richText.SaveFile(currentFileName, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Lưu file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                richText.SaveFile(currentFileName, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
