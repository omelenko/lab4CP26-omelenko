using Microsoft.EntityFrameworkCore;

namespace lab4CP26_omelenko;

public partial class Form1 : CustomForm
{
    public Form1()
    {
        InitializeComponent();
    }

    private void LoadCars()
    {
        using (var db = new MyDbContext())
        {
            dataGridView1.DataSource = db.Cars.AsNoTracking().ToList();
        }
    }

    private void AddCar(Car car)
    {
        using (var db = new MyDbContext())
        {
            db.Cars.Add(car);
            db.SaveChanges();
        }
    }

    private void UpdateCar(Car car)
    {
        using (var db = new MyDbContext())
        {
            db.Cars.Update(car);
            db.SaveChanges();
        }
    }

    private void DeleteCar(Car car)
    {
        using (var db = new MyDbContext())
        {
            db.Cars.Remove(car);
            db.SaveChanges();
        }
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        try
        {
            using (var db = new MyDbContext())
            {
                db.Database.EnsureCreated();
                var cars = db.Cars.ToList();
                if (cars.Count == 0)
                {
                    Car car = new Car
                    (
                        "Sedan",
                        "Model S",
                        "Tesla",
                        "Tesla Store",
                        79999.99m
                    );
                    db.Cars.Add(car);
                    db.SaveChanges();
                    dataGridView1.DataSource = cars;
                }
                else
                {
                    dataGridView1.DataSource = cars;
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"ÑÒÀËÀÑß ÏÎÌÈËÊÀ: {ex.Message}\n\n{ex.InnerException?.Message}");
        }
    }

    private void button1_Click(object sender, EventArgs e)
    {
        AddEditForm addForm = new AddEditForm();
        addForm.ShowDialog();
        if (addForm.DialogResult == DialogResult.OK)
        {
            AddCar(addForm.CurrentCar);
            LoadCars();
        }
    }

    private void button2_Click(object sender, EventArgs e)
    {
        AddEditForm addForm = new AddEditForm(dataGridView1.CurrentRow.DataBoundItem as Car);
        addForm.ShowDialog();
        if (addForm.DialogResult == DialogResult.OK)
        {
            UpdateCar(addForm.CurrentCar);
            LoadCars();
        }
    }

    private void button4_Click(object sender, EventArgs e)
    {
        DeleteCar(dataGridView1.CurrentRow.DataBoundItem as Car);
        LoadCars();
    }

    private void textBox1_TextChanged(object sender, EventArgs e)
    {
        string searchText = textBox1.Text.Trim().ToLower();

        using (var db = new MyDbContext())
        {
            var query = db.Cars.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(c => c.Model.ToLower().Contains(searchText) ||
                                         c.Type.ToLower().Contains(searchText) ||
                                         c.Manufacturer.ToLower().Contains(searchText) ||
                                         c.Provider.ToLower().Contains(searchText) ||
                                         c.Price.ToString().Contains(searchText));
            }

            dataGridView1.DataSource = query.ToList();
        }
    }
}
