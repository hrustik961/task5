namespace task_5
{
    // === 1. БАЗОВИЙ КЛАС ТОВАР ===
    public class Товари
    {
        public decimal Price { get; set; }
        public string Country { get; set; }
        public string Name { get; set; }
        public DateTime PackingDate { get; set; } 
        public string Description { get; set; }
        public Товари(decimal price, string country, string name, DateTime packingDate, string description)
        {
            Price = price;
            Country = country;
            Name = name;
            PackingDate = packingDate;
            Description = description;
        }

        public virtual string GetInfo()
        {
            return $"Назва: {Name}, Ціна: {Price:C2}, Країна: {Country}, Дата пакування: {PackingDate:d}";
        }
    }

    // === 2. КЛАС ПРОДУКТИ (Нащадок) ===
    public class Продукти : Товари
    {
        public DateTime ExpirationDate { get; set; }
        public int Quantity { get; set; }
        public string Unit { get; set; }

        public Продукти(decimal price, string country, string name, DateTime packingDate, string description,
                        DateTime expirationDate, int quantity, string unit)
            : base(price, country, name, packingDate, description)
        {
            ExpirationDate = expirationDate;
            Quantity = quantity;
            Unit = unit;
        }

        public override string GetInfo()
        {
            return base.GetInfo() +
                   $". | Термін: {ExpirationDate:d}, Кcть: {Quantity} {Unit}";
        }
    }

    // === 3. КЛАС КНИГИ (Нащадок) ===
    public class Книги : Товари
    {
        public int Pages { get; set; }
        public string Publisher { get; set; }
        public string Authors { get; set; }

        public Книги(decimal price, string country, string name, DateTime packingDate, string description,
                     int pages, string publisher, string authors)
            : base(price, country, name, packingDate, description)
        {
            Pages = pages;
            Publisher = publisher;
            Authors = authors;
        }

        public override string GetInfo()
        {
            return base.GetInfo() +
                   $". | Сторінок: {Pages}, Вид-во: {Publisher}, Автори: {Authors}";
        }
    }
}