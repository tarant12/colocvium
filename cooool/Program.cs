using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace cooool
{
    public enum ProductCategory { Electronics, Clothing, Food, Appliances, Construction }

    public class Product
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int Days { get; set; }
        public ProductCategory Category { get; set; }

        public Product(string name, decimal price, int quantity, ProductCategory category, int days = 30)
        {
            ProductName = name;
            Price = price;
            Quantity = quantity;
            Category = category;
            Days = days;
        }

        public void Upgrade()
        {
            int daysToReduce = 1;

            if (Category == ProductCategory.Electronics)
                daysToReduce = 7;
            else if (Category == ProductCategory.Clothing)
                daysToReduce = 14;
            else if (Category == ProductCategory.Appliances)
                daysToReduce = 10;
            else if (Category == ProductCategory.Construction)
                daysToReduce = 30;

            Days = Math.Max(0, Days - daysToReduce);
        }
    }

    public class Warehouse
    {
        public string WarehouseName { get; set; }
        public List<Product> Products { get; set; }

        public Warehouse(string name)
        {
            WarehouseName = name;
            Products = new List<Product>();
        }

        public void AddProduct(Product product)
        {
            Products.Add(product);
        }
    }

    public class DataManager
    {
        private const string FilePath = "warehouse.txt";
        public List<Warehouse> Warehouses { get; private set; }

        public DataManager()
        {
            Warehouses = new List<Warehouse>();
            LoadData();
        }

        public void SaveData()
        {
            using (StreamWriter writer = new StreamWriter(FilePath))
            {
                foreach (var warehouse in Warehouses)
                {
                    writer.WriteLine($"WAREHOUSE:{warehouse.WarehouseName}");
                    foreach (var product in warehouse.Products)
                    {
                        writer.WriteLine($"PRODUCT:{product.ProductName}|{product.Price}|{product.Quantity}|{product.Days}|{product.Category}");
                    }
                    writer.WriteLine("ENDWAREHOUSE");
                }
            }
        }

        public void LoadData()
        {
            Warehouses.Clear();

            if (!File.Exists(FilePath)) return;

            using (StreamReader reader = new StreamReader(FilePath))
            {
                Warehouse currentWarehouse = null;

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    line = line.Trim();

                    if (line.StartsWith("WAREHOUSE:"))
                    {
                        string warehouseName = line.Substring(10);
                        currentWarehouse = new Warehouse(warehouseName);
                        Warehouses.Add(currentWarehouse);
                    }
                    else if (line.StartsWith("PRODUCT:") && currentWarehouse != null)
                    {
                        string[] parts = line.Substring(8).Split('|');
                        if (parts.Length == 5)
                        {
                            string name = parts[0];
                            decimal price = decimal.Parse(parts[1]);
                            int quantity = int.Parse(parts[2]);
                            int days = int.Parse(parts[3]);
                            ProductCategory category = (ProductCategory)Enum.Parse(typeof(ProductCategory), parts[4]);

                            currentWarehouse.AddProduct(new Product(name, price, quantity, category, days));
                        }
                    }
                }
            }
        }
    }

    public partial class MainForm : Form
    {
        private DataManager dataManager;
        private DataGridView dataGridView;
        private ToolStrip toolStrip;
        private ToolStripTextBox priceFilter;
        private ToolStripButton query1Button;
        private ToolStripButton query2Button;
        private ToolStripButton query3Button;
        private ToolStripButton saveButton;
        private ToolStripButton loadButton;
        private ToolStripButton addWarehouseButton;
        private ToolStripButton addProductButton;

        public MainForm()
        {
            dataManager = new DataManager();
            InitializeComponent();
            InitializeSampleData();
            RefreshDataGridView();
        }

        private void InitializeComponent()
        {
            this.Text = "Warehouse Management System";
            this.Size = new System.Drawing.Size(1000, 600);

            toolStrip = new ToolStrip();
            toolStrip.Padding = new Padding(5);

            priceFilter = new ToolStripTextBox();
            priceFilter.Width = 100;
            priceFilter.ToolTipText = "Max Price";

            query1Button = new ToolStripButton("Products by Price");
            query2Button = new ToolStripButton("Warehouses by Total Quantity");
            query3Button = new ToolStripButton("Products by Category");
            saveButton = new ToolStripButton("Save");
            loadButton = new ToolStripButton("Load");
            addWarehouseButton = new ToolStripButton("Add Warehouse");
            addProductButton = new ToolStripButton("Add Product");

            query1Button.Click += Query1Button_Click;
            query2Button.Click += Query2Button_Click;
            query3Button.Click += Query3Button_Click;
            saveButton.Click += SaveButton_Click;
            loadButton.Click += LoadButton_Click;
            addWarehouseButton.Click += AddWarehouseButton_Click;
            addProductButton.Click += AddProductButton_Click;

            toolStrip.Items.Add(new ToolStripLabel("Max Price:"));
            toolStrip.Items.Add(priceFilter);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(query1Button);
            toolStrip.Items.Add(query2Button);
            toolStrip.Items.Add(query3Button);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(addWarehouseButton);
            toolStrip.Items.Add(addProductButton);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(saveButton);
            toolStrip.Items.Add(loadButton);

            dataGridView = new DataGridView();
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ReadOnly = true;

            this.Controls.Add(dataGridView);
            this.Controls.Add(toolStrip);
        }

        private void InitializeSampleData()
        {
            if (dataManager.Warehouses.Count == 0)
            {
                var warehouse1 = new Warehouse("Центральный склад");
                warehouse1.AddProduct(new Product("Смартфон X", 1500m, 50, ProductCategory.Electronics));
                warehouse1.AddProduct(new Product("Джинсы", 1000m, 200, ProductCategory.Clothing));
                warehouse1.AddProduct(new Product("Холодильник", 30000m, 15, ProductCategory.Appliances));

                var warehouse2 = new Warehouse("Восточный склад");
                warehouse2.AddProduct(new Product("Молоко", 80m, 300, ProductCategory.Food));
                warehouse2.AddProduct(new Product("Цемент", 500m, 1000, ProductCategory.Construction));
                warehouse2.AddProduct(new Product("Футболка", 500m, 150, ProductCategory.Clothing));

                dataManager.Warehouses.Add(warehouse1);
                dataManager.Warehouses.Add(warehouse2);
                dataManager.SaveData();
            }
        }

        private void RefreshDataGridView()
        {
            dataGridView.DataSource = null;

            var tableData = new List<object>();

            foreach (var warehouse in dataManager.Warehouses)
            {
                foreach (var product in warehouse.Products)
                {
                    tableData.Add(new
                    {
                        Warehouse = warehouse.WarehouseName,
                        ProductName = product.ProductName,
                        Price = product.Price,
                        Quantity = product.Quantity,
                        Days = product.Days,
                        Category = product.Category.ToString()
                    });
                }
            }

            dataGridView.DataSource = tableData;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.Columns["Warehouse"].HeaderText = "Склад";
            dataGridView.Columns["ProductName"].HeaderText = "Наименование";
            dataGridView.Columns["Price"].HeaderText = "Цена (руб.)";
            dataGridView.Columns["Quantity"].HeaderText = "Количество";
            dataGridView.Columns["Days"].HeaderText = "Срок хранения (дней)";
            dataGridView.Columns["Category"].HeaderText = "Категория";
        }

        private void Query1Button_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(priceFilter.Text, out decimal maxPrice))
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }

            var result = new List<object>();

            foreach (var warehouse in dataManager.Warehouses)
            {
                foreach (var product in warehouse.Products)
                {
                    if (product.Price <= maxPrice)
                    {
                        result.Add(new
                        {
                            Warehouse = warehouse.WarehouseName,
                            ProductName = product.ProductName,
                            Price = product.Price,
                            Quantity = product.Quantity,
                            Days = product.Days,
                            Category = product.Category.ToString()
                        });
                    }
                }
            }

            result = result.OrderBy(x => ((dynamic)x).Price).ToList();
            dataGridView.DataSource = result;
        }

        private void Query2Button_Click(object sender, EventArgs e)
        {
            var result = dataManager.Warehouses
                .Select(w => new
                {
                    WarehouseName = w.WarehouseName,
                    TotalQuantity = w.Products.Sum(p => p.Quantity),
                    ProductCount = w.Products.Count
                })
                .OrderByDescending(w => w.TotalQuantity)
                .ToList();

            dataGridView.DataSource = result;
        }

        private void Query3Button_Click(object sender, EventArgs e)
        {
            var result = new List<object>();

            foreach (var warehouse in dataManager.Warehouses)
            {
                var grouped = warehouse.Products
                    .GroupBy(p => p.Category)
                    .Select(g => new
                    {
                        Warehouse = warehouse.WarehouseName,
                        Category = g.Key.ToString(),
                        TotalQuantity = g.Sum(p => p.Quantity),
                        ProductCount = g.Count()
                    });

                result.AddRange(grouped);
            }

            result = result
                .OrderBy(x => ((dynamic)x).Warehouse)
                .ThenBy(x => ((dynamic)x).Category)
                .ToList();

            dataGridView.DataSource = result;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            dataManager.SaveData();
            MessageBox.Show("Данные сохранены");
        }

        private void LoadButton_Click(object sender, EventArgs e)
        {
            dataManager.LoadData();
            RefreshDataGridView();
            MessageBox.Show("Данные загружены");
        }

        private void AddWarehouseButton_Click(object sender, EventArgs e)
        {
            string input = Form.InputBox("Введите название склада:", "Добавить склад", "");
            if (!string.IsNullOrWhiteSpace(input))
            {
                dataManager.Warehouses.Add(new Warehouse(input));
                RefreshDataGridView();
            }
        }

        private void AddProductButton_Click(object sender, EventArgs e)
        {
            if (dataManager.Warehouses.Count == 0)
            {
                MessageBox.Show("Сначала добавьте склад");
                return;
            }

            var form = new AddProductForm(dataManager);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshDataGridView();
            }
        }
    }

    public class AddProductForm : Form
    {
        private DataManager dataManager;
        private ComboBox warehouseComboBox;
        private TextBox nameTextBox;
        private TextBox priceTextBox;
        private TextBox quantityTextBox;
        private ComboBox categoryComboBox;
        private Button okButton;
        private Button cancelButton;

        public AddProductForm(DataManager dm)
        {
            dataManager = dm;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Добавить товар";
            this.Size = new System.Drawing.Size(300, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var tableLayout = new TableLayoutPanel();
            tableLayout.Dock = DockStyle.Fill;
            tableLayout.ColumnCount = 2;
            tableLayout.RowCount = 6;
            tableLayout.Padding = new Padding(10);

            warehouseComboBox = new ComboBox();
            warehouseComboBox.Dock = DockStyle.Fill;
            warehouseComboBox.Items.AddRange(dataManager.Warehouses.Select(w => w.WarehouseName).ToArray());
            if (warehouseComboBox.Items.Count > 0) warehouseComboBox.SelectedIndex = 0;

            nameTextBox = new TextBox();
            nameTextBox.Dock = DockStyle.Fill;
            priceTextBox = new TextBox();
            priceTextBox.Dock = DockStyle.Fill;
            quantityTextBox = new TextBox();
            quantityTextBox.Dock = DockStyle.Fill;
            categoryComboBox = new ComboBox();
            categoryComboBox.Dock = DockStyle.Fill;
            categoryComboBox.Items.AddRange(Enum.GetNames(typeof(ProductCategory)));
            categoryComboBox.SelectedIndex = 0;

            okButton = new Button();
            okButton.Text = "OK";
            okButton.DialogResult = DialogResult.OK;
            cancelButton = new Button();
            cancelButton.Text = "Отмена";
            cancelButton.DialogResult = DialogResult.Cancel;

            tableLayout.Controls.Add(new Label { Text = "Склад:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 0);
            tableLayout.Controls.Add(warehouseComboBox, 1, 0);
            tableLayout.Controls.Add(new Label { Text = "Наименование:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 1);
            tableLayout.Controls.Add(nameTextBox, 1, 1);
            tableLayout.Controls.Add(new Label { Text = "Цена:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 2);
            tableLayout.Controls.Add(priceTextBox, 1, 2);
            tableLayout.Controls.Add(new Label { Text = "Количество:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 3);
            tableLayout.Controls.Add(quantityTextBox, 1, 3);
            tableLayout.Controls.Add(new Label { Text = "Категория:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 4);
            tableLayout.Controls.Add(categoryComboBox, 1, 4);
            tableLayout.Controls.Add(okButton, 0, 5);
            tableLayout.Controls.Add(cancelButton, 1, 5);

            okButton.Click += OkButton_Click;

            this.Controls.Add(tableLayout);
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            if (warehouseComboBox.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(nameTextBox.Text) ||
                !decimal.TryParse(priceTextBox.Text, out decimal price) ||
                !int.TryParse(quantityTextBox.Text, out int quantity))
            {
                MessageBox.Show("Заполните все поля корректно");
                this.DialogResult = DialogResult.None;
                return;
            }

            var warehouse = dataManager.Warehouses[warehouseComboBox.SelectedIndex];
            var category = (ProductCategory)Enum.Parse(typeof(ProductCategory), categoryComboBox.SelectedItem.ToString());

            warehouse.AddProduct(new Product(nameTextBox.Text, price, quantity, category));
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}