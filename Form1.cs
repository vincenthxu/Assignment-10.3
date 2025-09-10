using Assignment_10._3.Data;
using Assignment_10._3.Service;

namespace Assignment_10._3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (var db = new CarContext())
            {
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
            }
            ResetBindings();
        }

        private void ResetBindings()
        {
            carsGridView.DataSource = CRUD.GetAllCars();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                CRUD.AddCar(new() { VIN = textBoxVIN.Text, Make = textBoxMake.Text, Model = textBoxModel.Text, Price = double.Parse(textBoxPrice.Text), Year = textBoxYear.Text });
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                ResetBindings();
            }
        }

        private void buttonGet_Click(object sender, EventArgs e)
        {
            try
            {
                var car = CRUD.GetCar(textBoxVIN.Text);
                textBoxVIN.Text = car.VIN;
                textBoxMake.Text = car.Make;
                textBoxModel.Text = car.Model;
                textBoxYear.Text = car.Year;
                textBoxPrice.Text = car.Price.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                ResetBindings();
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                CRUD.UpdateCar(new() { VIN = textBoxVIN.Text, Make = textBoxMake.Text, Model = textBoxModel.Text, Price = double.Parse(textBoxPrice.Text), Year = textBoxYear.Text });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                ResetBindings();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            try
            {
                CRUD.DeleteCar(CRUD.GetCar(textBoxVIN.Text));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                ResetBindings();
            }
        }
    }
}
