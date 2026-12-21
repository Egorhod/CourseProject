using System;
using System.Collections.Generic;

namespace WpfApp1КурсоваяПопытка1
{
    public class ProductNameComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return string.Compare(x.Name, y.Name, StringComparison.CurrentCultureIgnoreCase);
        }
    }

    public class ProductPriceComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return x.Price.CompareTo(y.Price);
        }
    }

    public class ProductPriceDescendingComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return 1;
            if (y == null) return -1;
            return y.Price.CompareTo(x.Price);
        }
    }

    public class ProductExpirationComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return x.ExpirationDate.CompareTo(y.ExpirationDate);
        }
    }

    public class ProductQuantityComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return x.Quantity.CompareTo(y.Quantity);
        }
    }

    public class ProductQuantityDescendingComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return 1;
            if (y == null) return -1;
            return y.Quantity.CompareTo(x.Quantity);
        }
    }

    public class ProductManufacturerComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return string.Compare(x.Manufacturer, y.Manufacturer, StringComparison.CurrentCultureIgnoreCase);
        }
    }

    public class ProductCountryComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return string.Compare(x.Country, y.Country, StringComparison.CurrentCultureIgnoreCase);
        }
    }

    public class ProductTypeComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return string.Compare(x.TypeName, y.TypeName, StringComparison.Ordinal);
        }
    }

    public class ProductTotalValueComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return (x.Price * x.Quantity).CompareTo(y.Price * y.Quantity);
        }
    }
}