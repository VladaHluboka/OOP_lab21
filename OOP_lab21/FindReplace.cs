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
    public partial class FindReplace : Form
    {
        public FindReplace()
        {
            InitializeComponent();
        }
        public RichTextBox rtb;

        // Створюємо властивість для визначення умов пошуку, в даному випадку - ціле слово 
        public RichTextBoxFinds FindReplaceCondition
        {
            get
            {
                return RichTextBoxFinds.WholeWord;
            }
        }

        public string FindText
        {
            get { return txtFindWord.Text; }
            set { txtFindWord.Text = value; }
        }

        public string ReplaceText
        {
            get { return txtReplaceWord.Text; }
            set { txtReplaceWord.Text = value; }
        }

        private void buttFindNext_Click(object sender, EventArgs e)
        {
            //Пошук починаємо з поточної позиції курсора
            int index = rtb.Find(FindText, rtb.SelectionStart + rtb.SelectionLength, FindReplaceCondition);

            if (index != -1)
            {
                rtb.Select(index, FindText.Length);
                rtb.ScrollToCaret();
            }
            else
            {
                // Якщо не знайшли нічого далі, пробуємо почати з самого початку документа
                index = rtb.Find(FindText, 0, FindReplaceCondition);
                if (index != -1)
                {
                    rtb.Select(index, FindText.Length);
                    rtb.ScrollToCaret();
                }
                else
                {
                    MessageBox.Show("Текст не знайдений!", "Результат пошуку");
                }
            }

        }

        private void buttReplace_Click(object sender, EventArgs e)
        {
            if (rtb.SelectedText.Length > 0 && rtb.SelectedText.ToLower() == FindText.ToLower())
            {
                rtb.SelectedText = ReplaceText;
            }

            // Після заміни одразу шукаємо наступне
            buttFindNext_Click(sender, e);
        }

        private void buttReplaceAll_Click(object sender, EventArgs e)
        {
            txtFindWord.Focus();
            int count = 0;
            int index = rtb.Find(FindText, 0, FindReplaceCondition);
            while (index != -1)
            {
                rtb.Select(index, FindText.Length);
                rtb.SelectedText = ReplaceText;
                count++;
                index = rtb.Find(FindText, index + ReplaceText.Length, FindReplaceCondition);
            }
            MessageBox.Show($"Заміна виконана! Кількість замін: {count}");
        }

        private void buttCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
