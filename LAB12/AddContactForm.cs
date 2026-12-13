using System;
using System.Windows.Forms;
using System.Drawing;

namespace LAB12
{
    public partial class AddContactForm : Form
    {
        private TextBox textBoxName;
        private TextBox textBoxCity;
        private TextBox textBoxPhone;
        public Contact CreatedContact { get; private set; }

        public AddContactForm()
        {
            InitializeComponent();

            this.Text = "Добавить контакт";
            this.Size = new Size(420, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label labelName = new Label();
            labelName.Text = "Имя:";
            labelName.Location = new Point(30, 30);
            labelName.AutoSize = true;

            textBoxName = new TextBox();
            textBoxName.Location = new Point(130, 27);
            textBoxName.Width = 220;

            Label labelCity = new Label();
            labelCity.Text = "Город:";
            labelCity.Location = new Point(30, 75);
            labelCity.AutoSize = true;

            textBoxCity = new TextBox();
            textBoxCity.Location = new Point(130, 72);
            textBoxCity.Width = 220;

            Label labelPhone = new Label();
            labelPhone.Text = "Телефон:";
            labelPhone.Location = new Point(30, 120);
            labelPhone.AutoSize = true;

            textBoxPhone = new TextBox();
            textBoxPhone.Location = new Point(130, 117);
            textBoxPhone.Width = 220;

            Button buttonAdd = new Button();
            buttonAdd.Text = "Добавить";
            buttonAdd.Location = new Point(65, 185);
            buttonAdd.Size = new Size(120, 35);
            buttonAdd.Click += buttonAdd_Click;

            Button buttonCancel = new Button();
            buttonCancel.Text = "Отмена";
            buttonCancel.Location = new Point(220, 185);
            buttonCancel.Size = new Size(120, 35);
            buttonCancel.Click += buttonCancel_Click;

            this.Controls.Add(labelName);
            this.Controls.Add(textBoxName);
            this.Controls.Add(labelCity);
            this.Controls.Add(textBoxCity);
            this.Controls.Add(labelPhone);
            this.Controls.Add(textBoxPhone);
            this.Controls.Add(buttonAdd);
            this.Controls.Add(buttonCancel);

            this.AcceptButton = buttonAdd;
            this.CancelButton = buttonCancel;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show(
                    "Введите имя контакта!",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            CreatedContact = new Contact(
                textBoxName.Text,
                textBoxCity.Text,
                textBoxPhone.Text
            );

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
