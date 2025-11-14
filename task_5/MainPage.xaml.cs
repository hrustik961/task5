using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using task_5.Models;

namespace task_5 
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Товар> Items { get; set; }

        public MainPage()
        {
            InitializeComponent();

            Items = new ObservableCollection<Товар>();

            Items.Add(new Продукти(
                price: 35.50m, country: "Україна", name: "Молоко 2.5%", packingDate: new DateTime(2025, 11, 10), description: "ТМ Фермер",
                expirationDate: new DateTime(2025, 11, 25), quantity: 900, unit: "мл"));

            Items.Add(new Книги(
                price: 250.00m, country: "Україна", name: "Кобзар", packingDate: new DateTime(2025, 01, 15), description: "Збірка віршів",
                pages: 600, publisher: "Фоліо", authors: "Т. Шевченко"));

            BindingContext = this;
        }

        private void AddItemButton_Clicked(object sender, EventArgs e)
        {
            Items.Add(new Книги(
                price: 499.00m, country: "США", name: "C# Essentials", packingDate: new DateTime(2025, 05, 01), description: "Книга з програмування",
                pages: 400, publisher: "Microsoft Press", authors: "Рік Ріхтер"));

            DisplayAlert("Успіх", "Нову книгу додано", "OK");
        }

        private void RemoveItemButton_Clicked(object sender, EventArgs e)
        {
            if (Items.Count > 0)
            {
                Items.RemoveAt(Items.Count - 1);
                DisplayAlert("Успіх", "Останній товар видалено", "OK");
            }
            else
            {
                DisplayAlert("Помилка", "Список порожній.", "OK");
            }
        }
    }
}