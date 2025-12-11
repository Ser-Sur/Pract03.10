using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Pract03._10
{
    abstract class Goods
    {
        public abstract bool ChangeName(string name);

        public abstract bool ChangePrice(double price);

        public abstract bool ChangeQuantity(int quantity);

    }

    class GroceryItems : Goods
    {
        string name;
        double price;
        int quantity;

        string Name { get; set; }
        double Price
        {
            get { return price; }
            set
            {
                if (value > 0.0) price = value;
                else MessageBox.Show("Цена должны быть больше нуля!!!");
            }
        }
        int QuantityInStore
        {
            get { return quantity; }
            set
            {
                if (value >= 0) quantity= value;
                else MessageBox.Show("Количество не может быть меньше нуля!!!");
            }
        }

        /// <summary>
        /// Конструктор с заданием свойств
        /// </summary>
        /// <param name="n">Название</param>
        /// <param name="pr">Цена</param>
        /// <param name="q">Количество в магазине</param>
        public GroceryItems(string n, double pr, int q)
        {
            name = n;
            price = pr;
            quantity= q;
        }
        /// <summary>
        /// Базовый конструктор
        /// </summary>
        public GroceryItems()
        {
            name = " ";
            price = 1.0;
            quantity = 0;
        }

        /// <summary>
        /// Попытка изменения названия
        /// </summary>
        /// <param name="n">На какое имя меняем</param>
        /// <returns>Успешность изменения</returns>
        public override bool ChangeName(string n)
        {
            this.name = n;
            return true;
        }
        /// <summary>
        /// Попытка изменения цены
        /// </summary>
        /// <param name="pr">На какую цену меняем</param>
        /// <returns>Успешность изменения</returns>
        public override bool ChangePrice(double pr)
        {
            if (pr> 0)
            {
                price = pr;
                return true;
            }
            else return false;
        }
        /// <summary>
        /// Попытка изменения количства товара в магазине
        /// </summary>
        /// <param name="q">На какое количество меняем</param>
        /// <returns>Успешность изменения</returns>
        public override bool ChangeQuantity(int q)
        {
            if (q>= 0)
            {
                quantity= q;
                return true;
            }
            else return false;
        }

        /// <summary>
        /// Получение информации о товаре
        /// </summary>
        /// <returns>Информация в строковом формате</returns>
        public override string ToString()
        {
            return $"Продукт '{name}' стоит {price} руб. В магазине в наличии {quantity} шт.";
        }
    }

    class HouseholdChemicals : Goods
    {
        string name;
        double price;
        int quantity;

        string Name { get; set; }
        double Price
        {
            get { return price; }
            set
            {
                if (value > 0.0) price = value;
                else MessageBox.Show("Цена должны быть больше нуля!!!");
            }
        }
        int QuantityInStore
        {
            get { return quantity; }
            set
            {
                if (value >= 0) quantity = value;
                else MessageBox.Show("Количество не может быть меньше нуля!!!");
            }
        }

        /// <summary>
        /// Конструктор с заданием свойств
        /// </summary>
        /// <param name="n">Название</param>
        /// <param name="pr">Цена</param>
        /// <param name="q">Количество в магазине</param>
        public HouseholdChemicals(string n, double pr, int q)
        {
            name = n;
            price = pr;
            quantity = q;
        }
        /// <summary>
        /// Базовый конструктор
        /// </summary>
        public HouseholdChemicals()
        {
            name = " ";
            price = 1.0;
            quantity = 0;
        }

        /// <summary>
        /// Попытка изменения названия
        /// </summary>
        /// <param name="n">На какое имя меняем</param>
        /// <returns>Успешность изменения</returns>
        public override bool ChangeName(string n)
        {
            this.name = n;
            return true;
        }
        /// <summary>
        /// Попытка изменения цены
        /// </summary>
        /// <param name="pr">На какую цену меняем</param>
        /// <returns>Успешность изменения</returns>
        public override bool ChangePrice(double pr)
        {
            if (pr > 0)
            {
                price = pr;
                return true;
            }
            else return false;
        }
        /// <summary>
        /// Попытка изменения количства товара в магазине
        /// </summary>
        /// <param name="q">На какое количество меняем</param>
        /// <returns>Успешность изменения</returns>
        public override bool ChangeQuantity(int q)
        {
            if (q >= 0)
            {
                quantity = q;
                return true;
            }
            else return false;
        }

        /// <summary>
        /// Получение информации о товаре
        /// </summary>
        /// <returns>Информация в строковом формате</returns>
        public override string ToString()
        {
            return $"Бытовая химия '{name}' стоит {price} руб. В магазине в наличии {quantity} шт.";
        }
    }

    class Drinks : Goods
    {
        string name;
        double price;
        int quantity;

        string Name { get; set; }
        double Price
        {
            get { return price; }
            set
            {
                if (value > 0.0) price = value;
                else MessageBox.Show("Цена должны быть больше нуля!!!");
            }
        }
        int QuantityInStore
        {
            get { return quantity; }
            set
            {
                if (value >= 0) quantity = value;
                else MessageBox.Show("Количество не может быть меньше нуля!!!");
            }
        }

        /// <summary>
        /// Конструктор с заданием свойств
        /// </summary>
        /// <param name="n">Название</param>
        /// <param name="pr">Цена</param>
        /// <param name="q">Количество в магазине</param>
        public Drinks(string n, double pr, int q)
        {
            name = n;
            price = pr;
            quantity = q;
        }
        /// <summary>
        /// Базовый конструктор
        /// </summary>
        public Drinks()
        {
            name = " ";
            price = 1.0;
            quantity = 0;
        }

        /// <summary>
        /// Попытка изменения названия
        /// </summary>
        /// <param name="n">На какое имя меняем</param>
        /// <returns>Успешность изменения</returns>
        public override bool ChangeName(string n)
        {
            this.name = n;
            return true;
        }
        /// <summary>
        /// Попытка изменения цены
        /// </summary>
        /// <param name="pr">На какую цену меняем</param>
        /// <returns>Успешность изменения</returns>
        public override bool ChangePrice(double pr)
        {
            if (pr > 0)
            {
                price = pr;
                return true;
            }
            else return false;
        }
        /// <summary>
        /// Попытка изменения количства товара в магазине
        /// </summary>
        /// <param name="q">На какое количество меняем</param>
        /// <returns>Успешность изменения</returns>
        public override bool ChangeQuantity(int q)
        {
            if (q >= 0)
            {
                quantity = q;
                return true;
            }
            else return false;
        }

        /// <summary>
        /// Получение информации о товаре
        /// </summary>
        /// <returns>Информация в строковом формате</returns>
        public override string ToString()
        {
            return $"Напиток '{name}' стоит {price} руб. В магазине в наличии {quantity} шт.";
        }
    }
}
