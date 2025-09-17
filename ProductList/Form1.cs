using System.Text.RegularExpressions;
using System.Threading.Channels;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace ProductList
{
    public partial class frmAddProduct : Form
    {
        private string _ProductName = string.Empty, 
                        _Category = string.Empty, 
                        _MfgDate = string.Empty, 
                        _ExpDate = string.Empty, 
                        _Description = string.Empty;
        private int _Quantity = 0;
        private double _SellPrice = 0.0;

        private BindingSource showProductList;

        public string Product_Name(string name)
        {
            if (!Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                throw new FormatException("Product name must contain only letters.");
            return name;
        }
        public int Quantity(string qty)
        {
            if (!Regex.IsMatch(qty, @"^\d+$"))
                throw new FormatException("Quantity must be a valid integer.");
            return Convert.ToInt32(qty);
        }
        public double SellingPrice(string price)
        {
            if (!Regex.IsMatch(price, @"^(\d*\.)?\d+$"))
                throw new FormatException("Selling price must be a valid number.");
            return Convert.ToDouble(price);
        }
        public frmAddProduct()
        {
            InitializeComponent();
            showProductList = new BindingSource();
        }

        private void frmAddProduct_Load(object sender, EventArgs e)
        {
            string[] ListOfProductCategory = { "Beverages", "Bread / Bakery", "Canned / Jarred Goods", "Dairy/Frozen Goods", "Meat", "Personal Care", "Other" };
            foreach (string variableName in ListOfProductCategory)
            {
                cbCategory.Items.Add(variableName);
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                string _ProductName = Product_Name(txtProductName.Text);
                string _Category = cbCategory.Text;
                string _MfgDate = dtPickerMfgDate.Value.ToString("yyyy-MM-dd");
                string _ExpDate = dtPickerExpDate.Value.ToString("yyyy-MM-dd");
                string _Description = richTxtDescription.Text;
                int _Quantity = Quantity(txtQuantity.Text);
                double _SellPrice = SellingPrice(txtSellPrice.Text);

                // Add to BindingSource
                showProductList.Add(new ProductClass(
                    _ProductName, _Category, _MfgDate, _ExpDate, _SellPrice, _Quantity, _Description));

                // Display in DataGridView
                gridViewProductList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                gridViewProductList.DataSource = showProductList;
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Input error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Add Product attempt finished.");
            }
        }
    }
}
