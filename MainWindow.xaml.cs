using Lab4_061226.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Lab4_061226
{
    public partial class MainWindow : Window
    {
        private Laba4061226Context _context;
        private bool _sortAscending = true;

        public MainWindow()
        {
            InitializeComponent();
            _context = new Laba4061226Context();
            LoadData();
            LoadTypes();
        }

        private void LoadData()
        {
            IQueryable<Product> query = _context.Products
                .Include(p => p.MaterialNavigation)
                .Include(p => p.TypeNavigation);

            if (!string.IsNullOrEmpty(SearchBox.Text))
            {
                query = query.Where(p =>
                    p.Name.Contains(SearchBox.Text));
            }

            if (TypeFilter.SelectedItem is ProductType selectedType)
            {
                query = query.Where(p => p.Type == selectedType.Id);
            }
            query = _sortAscending
                ? query.OrderBy(p => p.MinPrice)
                : query.OrderByDescending(p => p.MinPrice);

            ProductsGrid.ItemsSource = query.ToList();
        }

        private void LoadTypes()
        {
            TypeFilter.ItemsSource = _context.ProductTypes.ToList();
            TypeFilter.DisplayMemberPath = "Name";
        }

        private void SearchBox_TextChanged(object sender,
            TextChangedEventArgs e)
        {
            LoadData();
        }

        private void TypeFilter_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            LoadData();
        }

        private void SortButton_Click(object sender, RoutedEventArgs e)
        {
            _sortAscending = !_sortAscending;
            LoadData();
        }

        protected override void OnClosed(EventArgs e)
        {
            _context.Dispose();
            base.OnClosed(e);
        }
    }
}