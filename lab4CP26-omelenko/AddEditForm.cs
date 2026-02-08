using System.ComponentModel;

namespace lab4CP26_omelenko
{
    public partial class AddEditForm : CustomForm
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Car? CurrentCar { get; set; } 
        private int? Id { get; set; }
        public AddEditForm()
        {
            label1.Text = "Додати Автомобіль";
            InitializeComponent();
        }

        public AddEditForm(Car car)
        {
            label1.Text = "Редагувати Автомобіль";
            InitializeComponent();
            this.Id = car.Id;
            textBox1.Text = car.Type;
            textBox2.Text = car.Model;
            textBox3.Text = car.Manufacturer;
            textBox4.Text = car.Provider;
            textBox5.Text = car.Price.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CurrentCar = new Car
            (
                textBox1.Text,
                textBox2.Text,
                textBox3.Text,
                textBox4.Text,
                decimal.TryParse(textBox5.Text, out decimal price) ? price : 0
            );
            CurrentCar.Id = this.Id ?? 0;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
