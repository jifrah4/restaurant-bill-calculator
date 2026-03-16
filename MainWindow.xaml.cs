using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Lab3_Q2_RestaurantBill
{
    public partial class MainWindow : Window
    {
        ObservableCollection<BillItem> items = new ObservableCollection<BillItem>();

        public MainWindow()
        {
            InitializeComponent();

            dgBill.ItemsSource = items;

            cmbBeverage.ItemsSource = new string[]
            {
                "Soda","Tea","Coffee","Mineral Water","Juice","Milk"
            };

            cmbAppetizer.ItemsSource = new string[]
            {
                "Buffalo Wings","Buffalo Fingers","Potato Skins",
                "Nachos","Mushroom Caps","Shrimp Cocktail"
            };

            cmbMainCourse.ItemsSource = new string[]
            {
                "Chicken Alfredo","Turkey Club","Prime Rib","Shrimp Scampi"
            };

            cmbDessert.ItemsSource = new string[]
            {
                "Apple Pie","Sundae","Carrot Cake","Mud Pie"
            };
        }

        void AddItem(string name, string category, double price)
        {
            var existing = items.FirstOrDefault(x => x.Name == name);

            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                items.Add(new BillItem
                {
                    Name = name,
                    Category = category,
                    Price = price,
                    Quantity = 1
                });
            }

            dgBill.Items.Refresh();
            UpdateTotals();
        }

        void UpdateTotals()
        {
            double subtotal = items.Sum(i => i.Total);
            double tax = subtotal * 0.13;
            double total = subtotal + tax;

            txtSubtotal.Text = $"Subtotal: {subtotal:C}";
            txtTax.Text = $"Tax: {tax:C}";
            txtTotal.Text = $"Total: {total:C}";
        }

        private void cmbBeverage_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbBeverage.SelectedItem != null)
                AddItem(cmbBeverage.SelectedItem.ToString(), "Beverage", 2.0);
        }

        private void cmbAppetizer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbAppetizer.SelectedItem != null)
                AddItem(cmbAppetizer.SelectedItem.ToString(), "Appetizer", 6.0);
        }

        private void cmbMainCourse_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbMainCourse.SelectedItem != null)
                AddItem(cmbMainCourse.SelectedItem.ToString(), "Main", 15.0);
        }

        private void cmbDessert_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbDessert.SelectedItem != null)
                AddItem(cmbDessert.SelectedItem.ToString(), "Dessert", 5.0);
        }

        private void btnClearBill_Click(object sender, RoutedEventArgs e)
        {
            items.Clear();
            UpdateTotals();
        }
    }
}