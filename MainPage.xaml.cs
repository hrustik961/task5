using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using task_5.Models; // <<<< Переконайтеся, що тут правильний простір імен для ваших класів

namespace task_5
{
	public partial class MainPage : ContentPage
	{
		// 5.1. Створюємо ObservableCollection для відображення у Grid/CollectionView
		// ObservableCollection автоматично оновлює UI, коли елементи додаються/видаляються
		public ObservableCollection<Товар> Items { get; set; }

		public MainPage()
		{
			InitializeComponent();

			Items = new ObservableCollection<Товар>();

			// 6. Заповнення деякою кількістю товарів (Демонстрація поліморфізму)
			Items.Add(new Продукти(
					price: 35.50m, country: "Україна", name: "Молоко 2.5%", packingDate: new DateTime(2025, 11, 10), description: "ТМ Фермер",
					expirationDate: new DateTime(2025, 11, 25), quantity: 900, unit: "мл"));

			Items.Add(new Книги(
					price: 250.00m, country: "Україна", name: "Кобзар", packingDate: new DateTime(2025, 01, 15), description: "Збірка віршів",
					pages: 600, publisher: "Фоліо", authors: "Т. Шевченко"));

			Items.Add(new Продукти(
					price: 15.00m, country: "Польща", name: "Хліб 'Цільнозерновий'", packingDate: new DateTime(2025, 11, 12), description: "Для здорового харчування",
					expirationDate: new DateTime(2025, 11, 19), quantity: 500, unit: "г"));

			// Прив'язка колекції до контексту сторінки
			BindingContext = this;
		}

		// 5.2. Обробник для кнопки "Додати"
		private void AddItemButton_Clicked(object sender, EventArgs e)
		{
			// Додаємо новий елемент для демонстрації функціоналу
			// Використовуємо інший тип, щоб показати поліморфізм
			Items.Add(new Книги(
					price: 499.00m, country: "США", name: "C# Essentials", packingDate: new DateTime(2025, 05, 01), description: "Основи програмування",
					pages: 400, publisher: "Microsoft Press", authors: "Рік Ріхтер"));

			DisplayAlert("Успіх", "Нову книгу додано до списку!", "OK");
		}

		// 5.2. Обробник для кнопки "Видалити"
		private void RemoveItemButton_Clicked(object sender, EventArgs e)
		{
			// Логіка видалення: видаляємо останній елемент для простоти
			if (Items.Count > 0)
			{
				Items.RemoveAt(Items.Count - 1);
				DisplayAlert("Успіх", "Останній товар видалено зі списку!", "OK");
			}
			else
			{
				DisplayAlert("Помилка", "Список товарів порожній.", "OK");
			}
		}
	}
}