using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_lab21
{
    public partial class frmmain : Form
    {
        private int openDocuments = 0;
        bool isHighlighted = false; // Зберігає стан: підсвічено зараз чи ні

        public frmmain()
        {
            InitializeComponent();
            mnuSave.Enabled = false;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Створюємо новий екземпляр форми  frm
            blank frm = new blank();
            //Вказуємо, що батьківським контейнером 
            //нового екземпляра буду ця, головна форма.
            frm.MdiParent = this;
            //Викликаємо форму
            frm.Show();
        }

        private void mnuNew_Click(object sender, System.EventArgs e)
        {
            blank frm = new blank();
            frm.DocName = "Untitled " + ++openDocuments;
            frm.Text = frm.DocName;
            frm.MdiParent = this;
            frm.Show();
        }
        private void mnuArrangeIcons_Click(object sender, System.EventArgs e)
        {
            this.LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void mnuCascade_Click(object sender, System.EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuTileHorizontal_Click(object sender, System.EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuTileVertical_Click(object sender, System.EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void mnuCut_Click(object sender, System.EventArgs e)
        {
            blank frm = (blank)this.ActiveMdiChild;
            frm.Cut();
        }

        private void mnuCopy_Click(object sender, System.EventArgs e)
        {
            blank frm = (blank)this.ActiveMdiChild;
            frm.Copy();
        }

        private void mnuPaste_Click(object sender, System.EventArgs e)
        {
            blank frm = (blank)this.ActiveMdiChild;
            frm.Paste();
        }

        private void mnuDelete_Click(object sender, System.EventArgs e)
        {
            blank frm = (blank)this.ActiveMdiChild;
            frm.Delete();
        }

        private void mnuSelectAll_Click(object sender, System.EventArgs e)
        {
            blank frm = (blank)this.ActiveMdiChild;
            frm.SelectAll();
        }

        private void mnuOpen_Click(object sender, System.EventArgs e)
        {
            //Можна программно задавать доступні для обзора разширення файлів
            //openFileDialog1.Filter = "Text Files (*.txt)|*.txt|All Files(*.*)|*.*";


            //якщо обраний діалог відкриття файла, виконуємо умову
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                //Створюємо новий документ
                blank frm = new blank();
                //Викликаємо метод Open форми blank
                frm.Open(openFileDialog1.FileName);
                //Вказуємо, що  батьківською формою є форма frmmain
                frm.MdiParent = this;
                //Присвоюємо змінній DocName ім'я файла, що відривається
                frm.DocName = openFileDialog1.FileName;
                //Свойству Text форми присваиваем переменную DocName
                frm.Text = frm.DocName;
                //Вызываем форму frm
                frm.Show();

                mnuSave.Enabled = true;
            }
        }

        private void mnuSave_Click(object sender, System.EventArgs e)
        {
            //Можно программно задавать доступные для обзора расширения файлов 
            //openFileDialog1.Filter = "Text Files (*.txt)|*.txt|All Files(*.*)|*.*";

            //Если выбран диалог открытия файла, выполняем условие
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                //Переключаем фокус на данную форму.
                blank frm = (blank)this.ActiveMdiChild;
                //Вызываем метод Save формы blank
                frm.Save(frm.DocName);

                frm.IsSaved = true;
            }
        }

        private void mnuSaveAs_Click(object sender, EventArgs e)
        {
            //Можно программно задавать доступные для обзора расширения файлов 
            //openFileDialog1.Filter = "Text Files (*.txt)|*.txt|All Files(*.*)|*.*";

            //Если выбран диалог открытия файла, выполняем условие
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                //Переключаем фокус на данную форму.
                blank frm = (blank)this.ActiveMdiChild;
                //Вызываем метод Save формы blank
                frm.Save(saveFileDialog1.FileName);
                //Указываем, что родительской формой является форма frmmain
                frm.MdiParent = this;
                //Присваиваем переменной FileName имя сохраняемого файла
                frm.DocName = saveFileDialog1.FileName;
                //Свойству Text формы присваиваем переменную DocName
                frm.Text = frm.DocName;

                mnuSave.Enabled = true;

                frm.IsSaved = true;
            }
        }

        private void mnuFont_Click(object sender, EventArgs e)
        {
            //Переключаем фокус на данную форму.
            blank frm = (blank)this.ActiveMdiChild;
            //Указываем, что родительской формой является форма frmmain  
            frm.MdiParent = this;
            //Вызываем диалог
            fontDialog1.ShowColor = true;
            //Связываем свойства SelectionFont и SelectionColor элемента RichTextBox 
            //с соответствующими свойствами диалога
            fontDialog1.Font = frm.richTextBox1.SelectionFont;
            fontDialog1.Color = frm.richTextBox1.SelectionColor;
            //Если выбран диалог открытия файла, выполняем условие
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                frm.richTextBox1.SelectionFont = fontDialog1.Font;
                frm.richTextBox1.SelectionColor = fontDialog1.Color;
            }
            //Показываем форму
            frm.Show();

        }

        private void mnuColor_Click(object sender, EventArgs e)
        {
            blank frm = (blank)this.ActiveMdiChild;
            frm.MdiParent = this;
            colorDialog1.Color = frm.richTextBox1.SelectionColor;

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                frm.richTextBox1.SelectionColor = colorDialog1.Color;
            }

            frm.Show();

        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuFind_Click(object sender, EventArgs e)
        {
            //Создаем новый экземпляр формы FindForm
            FindForm frm = new FindForm();
            //Если выбран результат DialogResult.Cancel, закрываем форму (до этого 
            //мы использовали DialogResult.OK)
            if (frm.ShowDialog(this) == DialogResult.Cancel) return;
            ////Переключаем фокус на данную форму.
            blank form = (blank)this.ActiveMdiChild;
            ////Указываем, что родительской формой является форма frmmain  
            form.MdiParent = this;
            //Вводим переменную для поиска в определенной части текста —
            //поиск слова будет осуществляться от текущей позиции курсора
            int start = form.richTextBox1.SelectionStart;
            //Вызываем предопределенный метод Find элемента richTextBox1.
            form.richTextBox1.Find(frm.FindText, start, frm.FindCondition);

        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            //Создаем новый экземпляр формы  About
            About frm = new About();
            frm.ShowDialog();

        }

        private void mnuPasteImage_Click(object sender, EventArgs e)
        {
            blank frm = (blank)this.ActiveMdiChild;
            frm.MdiParent = this;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Зчитуємо картинку
                Image img = Image.FromFile(openFileDialog1.FileName);
                // Копіюємо її в буфер обміну
                Clipboard.SetImage(img);
                // Вставляємо з буфера прямо в твій RichTextBox
                frm.richTextBox1.Paste();

            }
        }

        private void toolBarMain_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            //New
            if (e.ClickedItem.Equals(tbNew))
            {
                mnuNew_Click(this, new EventArgs());
            }
            //Open
            if (e.ClickedItem.Equals(tbOpen))
            {
                mnuOpen_Click(this, new EventArgs());
            }
            //Save
            if (e.ClickedItem.Equals(tbSave))
            {
                mnuSave_Click(this, new EventArgs());
            }
            //Cut
            if (e.ClickedItem.Equals(tbCut))
            {
                mnuCut_Click(this, new EventArgs());
            }
            //Copy
            if (e.ClickedItem.Equals(tbCopy))
            {
                mnuCopy_Click(this, new EventArgs());
            }
            //Paste
            if (e.ClickedItem.Equals(tbPaste))
            {
                mnuPaste_Click(this, new EventArgs());
            }
            //PasteImage
            if (e.ClickedItem.Equals(tbPasteImage))
            {
                mnuPasteImage_Click(this, new EventArgs());
            }
            //Bullets
            if (e.ClickedItem.Equals(tbBullets))
            {
                mnuBullets_Click_1(this, new EventArgs());
            }

        }

        private void mnuBullets_Click_1(object sender, EventArgs e)
        {
            blank frm = (blank)this.ActiveMdiChild;
            frm.MdiParent = this;

            frm.richTextBox1.SelectionBullet = !frm.richTextBox1.SelectionBullet;
            this.tbBullets.Checked = frm.richTextBox1.SelectionBullet;
            frm.Show();
        }

        //Синхронізує стан кнопки на панелі інструментів із текстом.
        public void UpdateBulletButton()
        {
            blank frm = (blank)this.ActiveMdiChild;
            // Кнопка копіює стан тексту: є список - натиснута, немає - віджата
            tbBullets.Checked = frm.richTextBox1.SelectionBullet;
        }

        //Виділення певних слів у тексті, що набирається, за допомогою кольору та фону
        private void mnuHighlightWords_Click(object sender, EventArgs e)
        {
            blank frm = (blank)this.ActiveMdiChild;
           
            if (!isHighlighted)
            {
                List<string> wordsToHighlight = new List<string> {
                     "метод", "клас", "конструктор", "об'єкт",
                     "інтерфейс", "змінна", "поліморфізм", "масив",
                     "спадкування", "деструктор"
                };
                foreach (string word in wordsToHighlight)
                {
                    int startIndex = 0;
                    while (startIndex < frm.richTextBox1.Text.Length)
                    {
                        int wordStartIndex = frm.richTextBox1.Find(word, startIndex, RichTextBoxFinds.WholeWord);
                        if (wordStartIndex != -1)
                        {
                            frm.richTextBox1.Select(wordStartIndex, word.Length);
                            frm.richTextBox1.SelectionColor = Color.Blue;
                            startIndex = wordStartIndex + word.Length;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                List<string> errorWords = new List<string> {
                    "помилка", "невірно", "неправильно", "похибка"
                };

                foreach (string error in errorWords)
                {
                    int startIndex = 0;
                    while (startIndex < frm.richTextBox1.Text.Length)
                    {
                        // Додаємо пошук без урахування регістру
                        int wordStartIndex = frm.richTextBox1.Find(error, startIndex, RichTextBoxFinds.WholeWord);
                        if (wordStartIndex != -1)
                        {
                            frm.richTextBox1.Select(wordStartIndex, error.Length);
                            frm.richTextBox1.SelectionBackColor = Color.Red;
                            frm.richTextBox1.SelectionColor = Color.White;
                            startIndex = wordStartIndex + error.Length;
                        }
                        else break;
                    }
                }
                isHighlighted = true; // Міняємо стан на "підсвічено"
            }
            else // Якщо вже підсвічено, знімаємо підсвітку
            {
                int originalSelection = frm.richTextBox1.SelectionStart;

                frm.richTextBox1.SelectAll();
                frm.richTextBox1.SelectionColor = Color.Black;
                frm.richTextBox1.SelectionBackColor = frm.richTextBox1.BackColor;
                frm.richTextBox1.DeselectAll();

                frm.richTextBox1.SelectionStart = originalSelection;
                isHighlighted = false; // Міняємо стан на "не підсвічено"
            }

            frm.richTextBox1.SelectionStart = frm.richTextBox1.Text.Length;
            frm.richTextBox1.SelectionLength = 0;
            // Встановлюємо колір для нового друку
            frm.richTextBox1.SelectionColor = Color.Black;
        }

        private void mnuFindReplace_Click(object sender, EventArgs e)
        {
            blank form = (blank)this.ActiveMdiChild;
            //Створюємо новий екземпляр форми FindReplace
            FindReplace fr = new FindReplace();
            fr.rtb = form.richTextBox1;
            //Якщо обрано результат DialogResult.Cancel, закриваємо форму
            fr.Show();

        }
    }
}
