using Avalonia.Markup.Xaml.MarkupExtensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using test2.Services;
using test2.Shared.Dtos;
using System;
using Avalonia;


namespace test2.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly IProductApiService _productApi;

        [ObservableProperty]
        private ViewModelBase currentPage;

        public MainWindowViewModel(IProductApiService productApi)
        {
            _productApi = productApi;
            currentPage = new Page1ViewModel();
            SelectedCategory = "All";
            SelectedSort = "Reset";
            SelectedStatus = "All";
            
            SelectedProducts.CollectionChanged += (_, _) =>
            {
            DeleteSelectedCommand.NotifyCanExecuteChanged();
            OnPropertyChanged(nameof(DeleteSelectedText));
            OnPropertyChanged(nameof(SelectAllText));
            };

            LoadProductsCommand.Execute(null);
            LoadCategoriesCommand.Execute(null);
        }
        [ObservableProperty]
        private string _selectedStatus;

        [ObservableProperty]
        private string _selectedCategory;

        [ObservableProperty]
        private string _selectedSort;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _searchId = string.Empty;

        public List<string> SortOptions { get; } = new()
        {
            "Reset",
            "Name ↑",
            "Name ↓",
            "Price ↑",
            "Price ↓",
            "Category ↑",
            "Category ↓"
        };
        public ObservableCollection<string> Categories { get; } = new();

        

        public ObservableCollection<string> SortCategories { get; } = new()
        {
            "All"
        };

        public List<string> Statuses { get; } = new()
        {
            "Out of Stock",
            "In Stock"
        };

        public List<string> SortStatuses { get; } = new()
        {
            "All",
            "Out of Stock",
            "In Stock"
        };




        partial void OnSelectedCategoryChanged(string value)
        {
            ApplyFilters();
        }

        partial void OnSelectedSortChanged(string value)
        {
            ApplyFilters();
        }

        partial void OnSearchIdChanged(string value)
        {
            ApplyFilters();
        }
        partial void OnSelectedStatusChanged(string value)
        {
            ApplyFilters();
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilters();
        }

    [ObservableProperty]
    private double priceLimitMax = 0;

    [ObservableProperty]
    private double priceFrom = 0;

    [ObservableProperty]
    private double priceTo = 0;

    partial void OnPriceFromChanged(double value)
    {
        if (value > PriceTo)
            PriceTo = value;   // «от» уткнулся в «до» и подтолкнул его
        ApplyFilters();
    }

    partial void OnPriceToChanged(double value)
    {
        if (value < PriceFrom)
            PriceFrom = value; // «до» уткнулся в «от» и подтолкнул его
        ApplyFilters();
    }

    private void UpdatePriceBounds(bool reset)
    {
    var max = _allproducts.Count == 0
        ? 0
        : (double)Math.Ceiling(_allproducts.Max(p => p.Price));

    bool toWasAtMax = PriceTo >= PriceLimitMax;

    PriceLimitMax = max;

    if (reset)
    {
        PriceFrom = 0;
        PriceTo = max;
    }
    else
    {
        if (toWasAtMax)
            PriceTo = max;          // если «до» стояло на максимуме, новый дорогой товар не пропадёт
        if (PriceFrom > max)
            PriceFrom = max;
    }
}




        private void ApplyFilters()
        {
            var query = _allproducts.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                
                bool isIdSearch = int.TryParse(SearchText, out int idValue);

                query = query.Where(p =>
                    p.Name.ToLower().Contains(SearchText.ToLower()) ||
                    (isIdSearch && p.Id == idValue)
                );
            }



            if (SelectedCategory != "All")
            {
                query = query.Where(p => p.Category == SelectedCategory);
            }

            query = query.Where(p => (double)p.Price >= PriceFrom && (double)p.Price <= PriceTo);
            query = SelectedSort switch
            {
                "Name ↑" => query.OrderBy(p => p.Name),
                "Name ↓" => query.OrderByDescending(p => p.Name),
                "Price ↑" => query.OrderBy(p => p.Price),
                "Price ↓" => query.OrderByDescending(p => p.Price),
                "Category ↑" => query.OrderBy(p => p.Category).ThenBy(p => p.Name),
                "Category ↓" => query.OrderByDescending(p => p.Category).ThenBy(p => p.Name),
                _ => query
            };


            if (SelectedStatus != "All")
            {
                query = query.Where(p => p.Status == SelectedStatus);
            }

            Debug.WriteLine(query.ToString());

            Products.Clear();

            foreach (var item in query)
            {
                Products.Add(item);
            }
            RefreshCounters();
        }


        [ObservableProperty]
        private bool sortIsVisible = false;


        [RelayCommand]
        private void ShowSort()
        {
            SortIsVisible = !(SortIsVisible);
        }

        [RelayCommand]
        private void GoPage1()
        {
            CurrentPage = new Page1ViewModel();
        }

        [RelayCommand]
        private void GoPage2()
        {
            CurrentPage = new Page2ViewModel();

        }

        [RelayCommand]
        private void GoPage3()
        {
            CurrentPage = new Page3ViewModel();

        }


        private List<ProductDto> _allproducts = new();
        public ObservableCollection<ProductDto> Products { get; } = new();

        public ObservableCollection<ProductDto> SelectedProducts { get; } = new();

        public string DeleteSelectedText => $"Удалить выбранные ({SelectedProducts.Count})";
        public string CounterText => $"Найдено: {Products.Count} из {_allproducts.Count}";
        public bool IsEmptyResult => Products.Count == 0;

        private void RefreshCounters()
        {
            OnPropertyChanged(nameof(CounterText));
            OnPropertyChanged(nameof(IsEmptyResult));
            OnPropertyChanged(nameof(SelectAllText));
        }
        

        [ObservableProperty]
        private string productName = string.Empty;

        [ObservableProperty]
        private decimal productPrice;

        [ObservableProperty]
        private int productId;
        [ObservableProperty]
        private string productCategory = string.Empty;
        [ObservableProperty]
        private string productTittleOfStatus = string.Empty;
        [ObservableProperty]
        private string productAddres = string.Empty;
        [ObservableProperty]
        private string productStatus = string.Empty;


        [RelayCommand]
        private async Task LoadProducts()
        {
            try
            {
                _allproducts = await _productApi.GetAllAsync();
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine(ex.Message);
                return;
            }
            UpdatePriceBounds(reset: true);
            ApplyFilters();
        }
        [ObservableProperty]
        private string verificationOfClear = "Очистить";

       [RelayCommand]
private async Task ClearProducts()
{
    Count += 1;
    if (Count == 1)
    {
        VerificationOfClear = "Вы уверены?";
        return;
    }

    Count = 0;
    VerificationOfClear = "Очистить";

    try
    {
        await _productApi.ClearAsync();
    }
    catch (HttpRequestException ex)
    {
        Debug.WriteLine(ex.Message);
        return;
    }

    _allproducts.Clear();
    UpdatePriceBounds(reset: true);
    RefreshCounters();
    Products.Clear();
}

private bool CanDeleteSelected() => SelectedProducts.Count > 0;

[RelayCommand(CanExecute = nameof(CanDeleteSelected))]
private async Task DeleteSelected()
{
    var toDelete = SelectedProducts.ToList();
    if (toDelete.Count == 0)
        return;

    var deletedIds = new HashSet<int>();

    foreach (var product in toDelete)
    {
        try
        {
            await _productApi.DeleteAsync(product.Id);
            deletedIds.Add(product.Id);
        }
        catch (HttpRequestException ex)
        {
            Debug.WriteLine(ex.Message);
        }
    }

    // убираем из локального кэша только то, что реально удалилось на сервере
    _allproducts.RemoveAll(p => deletedIds.Contains(p.Id));
    ApplyFilters(); // перестроит Products и сбросит выделение
}

        [RelayCommand]
        private void ResetFilters()
        {
            SearchText = string.Empty;
            SelectedCategory = "All";
            SelectedStatus = "All";
            SelectedSort = "Reset";
            PriceFrom = 0;
            PriceTo = PriceLimitMax;
        }
        private bool AllSelected => Products.Count > 0 && SelectedProducts.Count == Products.Count;
        public string SelectAllText => AllSelected ? "Снять выделение" : "Выбрать все";

        [RelayCommand]
        private void ToggleSelectAll()
        {
            if (AllSelected)
            {
                SelectedProducts.Clear();
                return;
            }

            SelectedProducts.Clear();
            foreach (var p in Products)
                SelectedProducts.Add(p);
            }

        [ObservableProperty]
        private string newProductName = "";


        [ObservableProperty]
        private bool isvisible = false;

        [ObservableProperty]
        private int count = 0;

        [ObservableProperty]
        private ProductDto? selectedProduct;

        [ObservableProperty]
        private string newProductCategory = "";

        [RelayCommand]
        private void SelectProduct(ProductDto product)
        {
            SelectedProduct = product;
        }

        [ObservableProperty]
        private decimal newProductPrice;

        [ObservableProperty]
        private string? newProductStatus;

        [ObservableProperty]
        private string newProductAddress = "";
        

        [ObservableProperty]
        private string titleNewProduct = "Открыть добавление продукта";

        [RelayCommand]
        private void ShowAddProductDialog()
        {
            Isvisible = !(Isvisible);
            if (Isvisible == true)
            {
                TitleNewProduct = "Закрыть";
            }
            else
            {
                TitleNewProduct = "Открыть добавление продукта";
            }

        }

                [ObservableProperty]
        private bool isAddCategoryVisible;

        [ObservableProperty]
        private string newCategoryName = string.Empty;

        [ObservableProperty]
        private string categoryMessage = string.Empty;

        private void AddCategoryToLists(string name)
        {
            // список не очищаем, иначе ComboBox сбросит выбранное значение
            if (!Categories.Contains(name))
                Categories.Add(name);
            if (!SortCategories.Contains(name))
                SortCategories.Add(name);
        }

        [RelayCommand]
        private async Task LoadCategories()
        {
            try
            {
                foreach (var category in await _productApi.GetCategoriesAsync())
                    AddCategoryToLists(category.Name);
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine(ex.Message);
                CategoryMessage = "Не удалось загрузить категории";
            }
        }

        [RelayCommand]
        private void ShowAddCategory()
        {
            IsAddCategoryVisible = !IsAddCategoryVisible;
            CategoryMessage = string.Empty;
        }

        [RelayCommand]
        private async Task AddCategory()
        {
            var name = NewCategoryName.Trim();
            if (name.Length == 0)
            {
                CategoryMessage = "Введите название категории";
                return;
            }

            CategoryDto? category;
            try
            {
                category = await _productApi.CreateCategoryAsync(name);
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine(ex.Message);
                CategoryMessage = ex.StatusCode == System.Net.HttpStatusCode.Conflict
                    ? "Такая категория уже есть"
                    : "Не удалось сохранить категорию";
                return;
            }

            if (category == null)
                return;

            AddCategoryToLists(category.Name);
            ProductCategory = category.Name; // сразу выбираем для нового товара
            NewCategoryName = string.Empty;
            CategoryMessage = string.Empty;
            IsAddCategoryVisible = false;
        }



                [ObservableProperty]
        private string? categoryToDelete;

        [ObservableProperty]
        private string deleteCategoryMessage = string.Empty;

        [ObservableProperty]
        private string deleteCategoryError = string.Empty;

        [RelayCommand]
        private void AskDeleteCategory(string name)
        {
            var count = _allproducts.Count(p => p.Category == name);
            DeleteCategoryMessage = count == 0
                ? "В этой категории нет товаров."
                : $"Вместе с ней будут удалены товары: {count} шт. Отменить это нельзя.";
            DeleteCategoryError = string.Empty;
            CategoryToDelete = name;
        }

        [RelayCommand]
        private void CancelDeleteCategory() => CategoryToDelete = null;

        [RelayCommand]
        private async Task ConfirmDeleteCategory()
        {
            var name = CategoryToDelete;
            if (name == null)
                return;

            try
            {
                await _productApi.DeleteCategoryAsync(name);
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine(ex.Message);
                DeleteCategoryError = "Не удалось удалить категорию";
                return;
            }

            if (SelectedCategory == name)
                SelectedCategory = "All";
            if (ProductCategory == name)
                ProductCategory = string.Empty;

            Categories.Remove(name);
            SortCategories.Remove(name);
            _allproducts.RemoveAll(p => p.Category == name);
            UpdatePriceBounds(reset: false);
            ApplyFilters();

            CategoryToDelete = null;
        }

        [RelayCommand]
        private async Task AddProduct()
        {

            if (string.IsNullOrWhiteSpace(ProductName))
                return;

            var newProduct = new SaveProductDto
            {
                Name = ProductName,
                Category = ProductCategory,
                Price = ProductPrice,
                Status = ProductStatus,
                Addres = ProductAddres,
                TitleOfStatus = ProductTittleOfStatus
            };

            ProductDto? product;
            try
            {
                product = await _productApi.CreateAsync(newProduct);
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine(ex.Message);
                return;
            }

            if (product == null)
                return;

            _allproducts.Add(product);
            UpdatePriceBounds(reset: false);
            ApplyFilters();

            ProductName = string.Empty;
            ProductPrice = 0;
            ProductStatus = string.Empty;
            ProductAddres = string.Empty;
            ProductId = 1;
            ProductCategory = string.Empty;
            ProductTittleOfStatus = string.Empty;

        }

    }
}
