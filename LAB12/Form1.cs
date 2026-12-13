using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LAB12
{
    public partial class Form1 : Form
    {
        private BindingList<Contact> contacts;
        private BindingSource bindingSource;
        private DataGridView dataGridViewContacts;
        private Label labelStatus;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Мои контакты";
            this.Size = new Size(900, 550);
            this.MinimumSize = new Size(750, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label titleLabel = new Label();
            titleLabel.Text = "МОИ КОНТАКТЫ";
            titleLabel.Font = new Font("Arial", 18, FontStyle.Bold);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Location = new Point(30, 15);
            titleLabel.Size = new Size(820, 45);

            contacts = new BindingList<Contact>();

            contacts.Add(new Contact(
                "Анна", "Минск", "+375291111111"));

            contacts.Add(new Contact(
                "Иван", "Гродно", "+375292222222"));

            contacts.Add(new Contact(
                "Мария", "Брест", "+375293333333"));

            bindingSource = new BindingSource();
            bindingSource.DataSource = contacts;

            dataGridViewContacts = new DataGridView();

            dataGridViewContacts.Name = "dataGridViewContacts";
            dataGridViewContacts.Location = new Point(50, 80);
            dataGridViewContacts.Size = new Size(800, 290);

            dataGridViewContacts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewContacts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridViewContacts.MultiSelect = false;
            dataGridViewContacts.ReadOnly = true;
            dataGridViewContacts.AllowUserToAddRows = false;
            dataGridViewContacts.AllowUserToDeleteRows = false;
            dataGridViewContacts.AutoGenerateColumns = false;
            dataGridViewContacts.RowHeadersVisible = false;

            dataGridViewContacts.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Имя",
                    DataPropertyName = "Name"
                });

            dataGridViewContacts.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Город",
                    DataPropertyName = "City"
                });

            dataGridViewContacts.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Телефон",
                    DataPropertyName = "Phone"
                });

            dataGridViewContacts.DataSource = bindingSource;

            Button buttonAdd = new Button();
            buttonAdd.Text = "Добавить";
            buttonAdd.Location = new Point(110, 395);
            buttonAdd.Size = new Size(150, 40);
            buttonAdd.Click += buttonAdd_Click;

            Button buttonDetails = new Button();
            buttonDetails.Text = "Подробности";
            buttonDetails.Location = new Point(370, 395);
            buttonDetails.Size = new Size(150, 40);
            buttonDetails.Click += buttonDetails_Click;

            Button buttonDelete = new Button();
            buttonDelete.Text = "Удалить";
            buttonDelete.Location = new Point(630, 395);
            buttonDelete.Size = new Size(150, 40);
            buttonDelete.Click += buttonDelete_Click;

            labelStatus = new Label();
            labelStatus.Text = "Готово";
            labelStatus.Font = new Font("Arial", 11);
            labelStatus.TextAlign = ContentAlignment.MiddleCenter;
            labelStatus.Location = new Point(50, 455);
            labelStatus.Size = new Size(800, 35);

            this.Controls.Add(titleLabel);
            this.Controls.Add(dataGridViewContacts);
            this.Controls.Add(buttonAdd);
            this.Controls.Add(buttonDetails);
            this.Controls.Add(buttonDelete);
            this.Controls.Add(labelStatus);
        }

        private Contact GetSelectedContact()
        {
            if (dataGridViewContacts.SelectedRows.Count == 0)
            {
                return null;
            }

            return dataGridViewContacts.SelectedRows[0].DataBoundItem as Contact;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AddContactForm addForm = new AddContactForm();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                contacts.Add(addForm.CreatedContact);

                labelStatus.Text = "Контакт успешно добавлен";

                MessageBox.Show(
                    "Контакт успешно добавлен!",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void buttonDetails_Click(object sender, EventArgs e)
        {
            Contact selectedContact = GetSelectedContact();

            if (selectedContact == null)
            {
                MessageBox.Show(
                    "Выберите контакт!",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DetailsForm detailsForm =
                new DetailsForm(selectedContact);

            detailsForm.Show();

            labelStatus.Text =
                "Открыты подробности контакта";
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            Contact selectedContact = GetSelectedContact();

            if (selectedContact == null)
            {
                MessageBox.Show(
                    "Выберите контакт для удаления!",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите удалить контакт "
                + selectedContact.Name + "?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                contacts.Remove(selectedContact);

                labelStatus.Text = "Контакт удалён";

                MessageBox.Show(
                    "Контакт успешно удалён!",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
    }
}