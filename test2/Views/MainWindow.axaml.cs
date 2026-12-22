using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using test2.ViewModels;

namespace test2.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // закрываем всплывашку после выбора категории
        private void OnCategoryTapped(object? sender, TappedEventArgs e)
        {
            if (sender is ListBox { SelectedItem: not null })
                CategoryButton.Flyout?.Hide();
        }
        private void OnDeleteCategoryClick(object? sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: string name } && DataContext is MainWindowViewModel vm)
            {
                CategoryButton.Flyout?.Hide();
                vm.AskDeleteCategoryCommand.Execute(name);
                e.Handled = true;
            }
        }
    }
}