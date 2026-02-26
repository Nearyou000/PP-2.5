using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PP_2._5
{
    public partial class Form1 : Form
    {
        TextBox[] inputTextBoxes = new TextBox[5];
        Label originalArrayLabel;
        Label shiftedArrayLabel;
        NumericUpDown shiftCountInput;

        public Form1()
        {
            InitializeComponent();
            CreateControls();
        }
        private void CreateControls()
        {
            Label titleLabel = new Label();
            titleLabel.Text = "Введите 5 целых чисел:";
            titleLabel.Location = new Point(20, 20);
            titleLabel.Size = new Size(150, 20);
            this.Controls.Add(titleLabel);

            for (int i = 0; i < 5; i++)
            {
                Label label = new Label();
                label.Text = $"Число {i + 1}:";
                label.Location = new Point(20, 50 + i * 30);
                label.Size = new Size(50, 20);
                this.Controls.Add(label);

                inputTextBoxes[i] = new TextBox();
                inputTextBoxes[i].Location = new Point(80, 50 + i * 30);
                inputTextBoxes[i].Size = new Size(100, 20);
                this.Controls.Add(inputTextBoxes[i]);
            }

            Button shiftButton = new Button();
            shiftButton.Text = "Выполнить сдвиг";
            shiftButton.Location = new Point(20, 220);
            shiftButton.Size = new Size(120, 30);
            shiftButton.Click += ShiftButton_Click;
            this.Controls.Add(shiftButton);

            Label originalLabel = new Label();
            originalLabel.Text = "Исходный массив:";
            originalLabel.Location = new Point(20, 270);
            originalLabel.Size = new Size(100, 20);
            this.Controls.Add(originalLabel);

            originalArrayLabel = new Label();
            originalArrayLabel.Location = new Point(130, 270);
            originalArrayLabel.Size = new Size(200, 20);
            originalArrayLabel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(originalArrayLabel);

            Label shiftedLabel = new Label();
            shiftedLabel.Text = "После сдвига:";
            shiftedLabel.Location = new Point(20, 310);
            shiftedLabel.Size = new Size(100, 20);
            this.Controls.Add(shiftedLabel);

            shiftedArrayLabel = new Label();
            shiftedArrayLabel.Location = new Point(130, 310);
            shiftedArrayLabel.Size = new Size(200, 20);
            shiftedArrayLabel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(shiftedArrayLabel);
        }

        private void ShiftButton_Click(object sender, EventArgs e)
        {
            try
            {
                int[] array = new int[5];
                for (int i = 0; i < 5; i++)
                {
                    array[i] = int.Parse(inputTextBoxes[i].Text);
                }

                originalArrayLabel.Text = string.Join(" ", array);

                int lastElement = array[4];
                for (int i = 4; i > 0; i--)
                {
                    array[i] = array[i - 1];
                }
                array[0] = lastElement;

                shiftedArrayLabel.Text = string.Join(" ", array);
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка! Введите целые числа во все поля.", "Ошибка");
            }
        }
    }
}