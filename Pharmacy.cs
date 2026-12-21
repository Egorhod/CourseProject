using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace WpfApp1КурсоваяПопытка1
{
    public class Pharmacy : IEnumerable<Product>
    {
        private List<Product> products = new List<Product>();

        public int Count
        {
            get { return products.Count; }
        }

        public Product this[int index]
        {
            get { return products[index]; }
        }

        public void Add(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));
            if (FindById(product.ProductId) != null)
                throw new ArgumentException("Товар с таким Id уже есть в каталоге");
            products.Add(product);
        }

        public bool Remove(int productId)
        {
            Product product = FindById(productId);
            if (product == null)
                return false;
            products.Remove(product);
            return true;
        }

        public Product FindById(int productId)
        {
            foreach (Product p in products)
            {
                if (p.ProductId == productId)
                    return p;
            }
            return null;
        }

        public List<Product> Search(string text)
        {
            List<Product> result = new List<Product>();
            bool all = string.IsNullOrWhiteSpace(text);
            if (!all)
                text = text.Trim();

            foreach (Product p in products)
            {
                if (all || Contains(p.Name, text) || Contains(p.Manufacturer, text) || Contains(p.Description, text))
                    result.Add(p);
            }
            return result;
        }

        public List<Product> GetExpiringSoon(int days)
        {
            List<Product> result = new List<Product>();
            foreach (Product p in products)
            {
                if (p.IsExpiringSoon(days))
                    result.Add(p);
            }
            return result;
        }

        public List<Product> GetExpired()
        {
            List<Product> result = new List<Product>();
            foreach (Product p in products)
            {
                if (p.IsExpired)
                    result.Add(p);
            }
            return result;
        }

        public List<Product> GetPrescriptionProducts()
        {
            List<Product> result = new List<Product>();
            foreach (Product p in products)
            {
                if (p.RequiresPrescription())
                    result.Add(p);
            }
            return result;
        }

        public List<Product> GetByPrice(decimal min, decimal max)
        {
            List<Product> result = new List<Product>();
            foreach (Product p in products)
            {
                if (p.Price >= min && p.Price <= max)
                    result.Add(p);
            }
            return result;
        }

        public List<Product> GetLowStock(int limit)
        {
            List<Product> result = new List<Product>();
            foreach (Product p in products)
            {
                if (p.Quantity < limit)
                    result.Add(p);
            }
            return result;
        }

        public void SortByName()
        {
            products.Sort();
        }

        public void SortByPrice()
        {
            products.Sort(new ProductPriceComparer());
        }

        public void SortByPriceDescending()
        {
            products.Sort(new ProductPriceDescendingComparer());
        }

        public void SortByExpiration()
        {
            products.Sort(new ProductExpirationComparer());
        }

        public void SortByQuantity()
        {
            products.Sort(new ProductQuantityComparer());
        }

        public void SortByQuantityDescending()
        {
            products.Sort(new ProductQuantityDescendingComparer());
        }

        public void SortByManufacturer()
        {
            products.Sort(new ProductManufacturerComparer());
        }

        public void SortByCountry()
        {
            products.Sort(new ProductCountryComparer());
        }

        public void SortByType()
        {
            products.Sort(new ProductTypeComparer());
        }

        public void SortByTotalValue()
        {
            products.Sort(new ProductTotalValueComparer());
        }

        public void SortBy(IComparer<Product> comparer)
        {
            products.Sort(comparer);
        }

        public bool Sell(Customer customer, int productId, int packages, out string message)
        {
            if (customer == null)
            {
                message = "Покупатель не указан";
                return false;
            }
            Product product = FindById(productId);
            if (product == null)
            {
                message = "Товар не найден";
                return false;
            }

            Medicine medicine = product as Medicine;
            if (medicine != null)
            {
                if (!medicine.CanBeSoldTo(customer, packages, out message))
                    return false;
            }
            else if (!product.CanBeSold(packages, out message))
            {
                return false;
            }

            PrescriptionMedicine prescriptionMedicine = product as PrescriptionMedicine;
            if (prescriptionMedicine != null && prescriptionMedicine.KeepsPrescription)
            {
                Prescription prescription = customer.FindPrescription(prescriptionMedicine.ProductId);
                if (prescription != null)
                    prescription.MarkUsed();
            }

            product.Quantity -= packages;
            customer.AddPurchase(product.Price * packages);
            message = "Продано: " + product.Name + " x" + packages;
            return true;
        }

        public bool Sell(Employee seller, Customer customer, int productId, int packages, out string message)
        {
            if (seller == null || !seller.CanSell())
            {
                message = "У пользователя нет права продавать";
                return false;
            }
            if (!Sell(customer, productId, packages, out message))
                return false;
            seller.RegisterSale();
            return true;
        }

        public decimal GetTotalStockValue()
        {
            decimal total = 0;
            foreach (Product p in products)
            {
                total += p.Price * p.Quantity;
            }
            return total;
        }

        public string GetReport()
        {
            return "Позиций в каталоге: " + Count
                + "\nСтоимость товара на складе: " + GetTotalStockValue() + " руб."
                + "\nПросроченных позиций: " + GetExpired().Count
                + "\nРецептурных позиций: " + GetPrescriptionProducts().Count;
        }

        public IEnumerator<Product> GetEnumerator()
        {
            return new PharmacyEnumerator(products);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Save(string path)
        {
            string json = JsonConvert.SerializeObject(products, CreateSettings());
            File.WriteAllText(path, json, Encoding.UTF8);
        }

        public void Load(string path)
        {
            products.Clear();
            if (!File.Exists(path))
                return;

            string json = File.ReadAllText(path, Encoding.UTF8);
            List<Product> loaded = JsonConvert.DeserializeObject<List<Product>>(json, CreateSettings());
            if (loaded == null)
                return;

            foreach (Product p in loaded)
            {
                products.Add(p);
                if (p.ProductId > Product.increment)
                    Product.increment = p.ProductId;
            }
        }

        private static bool Contains(string source, string text)
        {
            return source != null && source.IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private static JsonSerializerSettings CreateSettings()
        {
            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Auto;
            settings.Formatting = Formatting.Indented;
            settings.Converters.Add(new StringEnumConverter());
            return settings;
        }

        private class PharmacyEnumerator : IEnumerator<Product>
        {
            private List<Product> list;
            private int position = -1;

            public PharmacyEnumerator(List<Product> list)
            {
                this.list = list;
            }

            public Product Current
            {
                get
                {
                    if (position < 0 || position >= list.Count)
                        throw new InvalidOperationException();
                    return list[position];
                }
            }

            object IEnumerator.Current
            {
                get { return Current; }
            }

            public bool MoveNext()
            {
                position++;
                return position < list.Count;
            }

            public void Reset()
            {
                position = -1;
            }

            public void Dispose()
            {
            }
        }
    }
}