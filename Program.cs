using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solid1
{
    class Item
    {
        // Можна додати властивості, наприклад, Price, Quantity
    }

    // Керування бізнес-логікою замовлення (Order Management)
    class Order
    {
        private List<Item> itemList = new List<Item>();

        public void AddItem(Item item) {/* ... Додавання товару ... */}
        public void DeleteItem(Item item) {/* ... Видалення товару ... */}

        public double CalculateTotalSum()
        {
            return 0.0;
        }

        public List<Item> GetItems()
        {
            return itemList;
        }

        public int GetItemCount()
        {
            return itemList.Count;
        }
    }

    // Керування постійністю даних (Data Persistence)
    class OrderRepository
    {
        public void Load(Order order) {/* ... Завантаження замовлення з бази/файлу ... */}
        public void Save(Order order) {/* ... Збереження замовлення ... */}
        public void Update(Order order) {/* ... Оновлення замовлення ... */}
        public void Delete(Order order) {/* ... Видалення замовлення ... */}
    }

    // Візуалізація та представлення (Presentation/Reporting)
    class OrderViewer
    {
        public void PrintOrder(Order order)
        {
            Console.WriteLine("--- Print Order ---");
        }

        public void ShowOrder(Order order)
        {
            Console.WriteLine("--- Display Order on Screen ---");
        }
    }

    class Program
    {
        static void Main()
        {
            Order myOrder = new Order();
            // myOrder.AddItem(new Item());
            // myOrder.CalculateTotalSum();

            OrderRepository repo = new OrderRepository();
            repo.Save(myOrder);

            OrderViewer viewer = new OrderViewer();
            viewer.PrintOrder(myOrder);
        }
    }
}