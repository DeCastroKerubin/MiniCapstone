using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Driver;
using MongoDB.Bson;
using MongoDB.Driver.GridFS;
using System.IO;



namespace MiniCapstone
{
    public partial class Dashboard : Form
    {
        private DatabaseConnections dbConnections = new DatabaseConnections();
        private string selectedImagePath;
        public Dashboard()
        {
            InitializeComponent();
            LoadItems();
        }

        private void LoadItems()
        {
            var items = dbConnections.ItemsCollection.Find(new BsonDocument()).ToList();
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("ItemID");
            dataTable.Columns.Add("ItemImage", typeof(Image));
            dataTable.Columns.Add("ItemName");
            dataTable.Columns.Add("Category");
            dataTable.Columns.Add("Type");
            dataTable.Columns.Add("Location");
            dataTable.Columns.Add("DateReported");
            dataTable.Columns.Add("Status");

            foreach (var item in items)
            {
                DataRow row = dataTable.NewRow();
                row["ItemID"] = item.GetValue("ItemID", "").ToString();
                row["ItemName"] = item.GetValue("ItemName", "").ToString();
                row["Category"] = item.GetValue("Category", "").ToString();
                row["Type"] = item.GetValue("Type", "").ToString();
                row["Location"] = item.GetValue("Location", "").ToString();
                row["DateReported"] = item.GetValue("DateReported", "").ToString();
                row["Status"] = item.GetValue("Status", "").ToString();

                dataTable.Rows.Add(row);
            }
            poisonDataGridViewInventory.AutoGenerateColumns = false;
            poisonDataGridViewInventory.DataSource = dataTable;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void aloneComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void metroPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnRegisterItem_Click(object sender, EventArgs e)
        {

        }

        private void txtBoxDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog.Title = "Select Item Image";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox.Image = Image.FromFile(openFileDialog.FileName);
                selectedImagePath = openFileDialog.FileName;
            }
        }
    }
}
