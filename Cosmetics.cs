using System;

namespace WpfApp1КурсоваяПопытка1
{
    public enum CosmeticsCategoryEnum
    {
        SkinCare,
        HairCare,
        Dental,
        Hygiene,
        Baby,
        Other
    }

    public enum SkinTypeEnum
    {
        Normal,
        Dry,
        Oily,
        Combination,
        Sensitive,
        AllTypes
    }

    public class Cosmetics : Product
    {
        private int volumeMl;
        private CosmeticsCategoryEnum category;
        private bool isHypoallergenic;
        private string ingredients;
        private SkinTypeEnum skinType;

        public CosmeticsCategoryEnum Category
        {
            get { return category; }
            set { category = value; }
        }

        public SkinTypeEnum SkinType
        {
            get { return skinType; }
            set { skinType = value; }
        }

        public bool IsHypoallergenic
        {
            get { return isHypoallergenic; }
            set { isHypoallergenic = value; }
        }

        public int VolumeMl
        {
            get { return volumeMl; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Объём должен быть больше нуля");
                volumeMl = value;
            }
        }

        public string Ingredients
        {
            get { return ingredients; }
            set { ingredients = value; }
        }

        public Cosmetics(string name, DateTime expirationDate, decimal price, string manufacturer, string country, string description, int quantity, CosmeticsCategoryEnum category, SkinTypeEnum skinType, int volumeMl, bool isHypoallergenic, string ingredients)
            : base(name, expirationDate, price, manufacturer, country, description, quantity)
        {
            Category = category;
            SkinType = skinType;
            VolumeMl = volumeMl;
            IsHypoallergenic = isHypoallergenic;
            Ingredients = ingredients;
        }

        public Cosmetics(string name, DateTime expirationDate, decimal price, int quantity)
            : this(name, expirationDate, price, "none", "none", "none", quantity, CosmeticsCategoryEnum.Other, SkinTypeEnum.AllTypes, 100, false, "none")
        {
        }

        public Cosmetics()
            : this("none", DateTime.Today, 0, 0)
        {
        }

        public Cosmetics(Cosmetics c)
            : this(c.Name, c.ExpirationDate, c.Price, c.Manufacturer, c.Country, c.Description, c.Quantity, c.Category, c.SkinType, c.VolumeMl, c.IsHypoallergenic, c.Ingredients)
        {
        }

        public override bool RequiresPrescription()
        {
            return false;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | {Category}, {SkinType}, {VolumeMl} мл";
        }
    }
}