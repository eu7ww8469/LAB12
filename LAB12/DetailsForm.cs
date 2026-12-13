using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB12
{
    public partial class DetailsForm : Form
    {
        public DetailsForm(Contact contact)
        {
            InitializeComponent();

            this.Text = "Подробная информация";
            this.Size = new Size(420, 280);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label titleLabel = new Label();
            titleLabel.Text = "ИНФОРМАЦИЯ О КОНТАКТЕ";
            titleLabel.Font = new Font("Arial", 13, FontStyle.Bold);
            titleLabel.Location = new Point(30, 25);
            titleLabel.AutoSize = true;

            Label labelName = new Label();
            labelName.Text = "Имя: " + contact.Name;
            labelName.Location = new Point(35, 85);
            labelName.AutoSize = true;

            Label labelCity = new Label();
            labelCity.Text = "Город: " + contact.City;
            labelCity.Location = new Point(35, 125);
            labelCity.AutoSize = true;

            Label labelPhone = new Label();
            labelPhone.Text = "Телефон: " + contact.Phone;
            labelPhone.Location = new Point(35, 165);
            labelPhone.AutoSize = true;

            this.Controls.Add(titleLabel);
            this.Controls.Add(labelName);
            this.Controls.Add(labelCity);
            this.Controls.Add(labelPhone);
        }
    }
}