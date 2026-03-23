using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace OOP_lab21
{
    public partial class blank : Form
    {
        public string DocName = "";
        private string BufferText = "";
        public bool IsSaved = false;


        public blank()
        {
            InitializeComponent();
            //Свойству Text панели sbTime устанавливаем системное время, 
            // конвертировав его в тип String
            sbTime.Text = Convert.ToString(System.DateTime.Now.ToLongTimeString());
            //В тексте всплывающей подсказки  выводим текущую дату
            sbTime.ToolTipText = Convert.ToString(System.DateTime.Today.ToLongDateString());

            //Встановлюємо початкове значення для trackBar, яке відповідає 100% масштабу
            trackBar.Value = 100;
            trackBar.TickFrequency = 20;

        }

        // Вирізання тексту
        public void Cut()
        {
            this.BufferText = richTextBox1.SelectedText;
            richTextBox1.SelectedText = "";
        }

        // Копіювання тексту
        public void Copy()
        {
            this.BufferText = richTextBox1.SelectedText;
        }

        // Вставка
        public void Paste()
        {
            richTextBox1.SelectedText = this.BufferText;
        }

        // Виділення всього текста — використовуємо свойство SelectAll елемента управління RichTextBox 
        public void SelectAll()
        {
            richTextBox1.SelectAll();
        }

        // Видалення
        public void Delete()
        {
            richTextBox1.SelectedText = "";
            this.BufferText = "";
        }

        private void cmnuCut_Click(object sender, System.EventArgs e)
        {
            Cut();
        }

        private void cmnuCopy_Click(object sender, System.EventArgs e)
        {
            Copy();
        }

        private void cmnuPaste_Click(object sender, System.EventArgs e)
        {
            Paste();
        }

        private void cmnuDelete_Click(object sender, System.EventArgs e)
        {
            Delete();
        }

        private void cmnuSelectAll_Click(object sender, System.EventArgs e)
        {
            SelectAll();
        }


        //Створюємо метод Open, в якості параметра оголошуємо строку адресу файла.
        public void Open(string OpenFileName)
        {
            //Якщо файл не обраний, повертаємось назад (зявиться вбудоване попередження)
            if (OpenFileName == "")
            {
                return;
            }
            else
            {
                //Створюємо новий об'єкт StreamReader і передаємо йому змінну //OpenFileName
                StreamReader sr = new StreamReader(OpenFileName);
                //Читаємо весь файл и записуємо його в richTextBox1
                richTextBox1.Text = sr.ReadToEnd();
                // Закриваємо поток
                sr.Close();
                //Змінній DocName присвоюємо адресную строку
                DocName = OpenFileName;
            }
        }

        //Создаем метод Save, в качестве параметра объявляем строку адреса  файла.
        public void Save(string SaveFileName)
        {
            //Если файл не выбран, возвращаемся назад (появится встроенное предупреждение)
            if (SaveFileName == "")
            {
                return;
            }
            else
            {
                //Создаем новый объект StreamWriter и передаем ему переменную //OpenFileName
                StreamWriter sw = new StreamWriter(SaveFileName);
                //Содержимое richTextBox1 записываем в файл
                sw.WriteLine(richTextBox1.Text);
                //Закрываем поток
                sw.Close();
                //Устанавливаем в качестве имени документа название сохраненного файла
                DocName = SaveFileName;
            }
        }

        private void blank_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Если переменная IsSaved имеет значение true, т. е.  новый документ 
            //был сохранен (Save As) или в открытом документе были сохранены изменения (Save), то //выполняется условие
            if (IsSaved == true)
                //Появляется диалоговое окно, предлагающее сохранить документ.
                if (MessageBox.Show("Do you want save changes in " + this.DocName + "?",
                    "Message", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                //Если была нажата  кнопка Yes, вызываем метод Save
                {
                    this.Save(this.DocName);
                }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            //Свойству Text панели sbAmount устанавливаем надпись "Аmount of symbols" 
            //и длину  текста в RichTextBox.
            sbAmount.Text = "Аmount of symbols " + richTextBox1.Text.Length.ToString();

        }

        //Трекбар для масштабування тексту
        private void trackBar_Scroll(object sender, EventArgs e)
        {
           
            this.richTextBox1.ZoomFactor = trackBar.Value / 100.0f; // Масштабуємо текст від значення трекбара
            lblPer.Text = trackBar.Value.ToString() + "%";
        }

        private void buttReset_Click(object sender, EventArgs e)
        {
            trackBar.Value = 100; // Скидаємо трекбар на 100% масштаба
            this.richTextBox1.ZoomFactor = 1.0f; // Скидаємо масштаб тексту до 100%
            lblPer.Text = trackBar.Value.ToString() + "%";
        }

        private void richTextBox1_SelectionChanged(object sender, EventArgs e)
        {
            // Отримуємо посилання на головну форму
            frmmain parent = (frmmain)this.MdiParent;
            // Просимо її оновити кнопку
            parent.UpdateBulletButton();
        }
    }
}
