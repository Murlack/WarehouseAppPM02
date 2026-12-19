namespace WarehouseLib
{
    public class SparePart // запчасти
    {
        private int _id;
        public int Id {
            get { 
                return _id;
            }
            set {
                if (value >= 0)
                {
                    _id = value;
                }
                else {
                    throw new ArgumentException(value.ToString());
                }
            }
        }
        private string _name;
        public string Name {
            get {
                return _name;
            }
            set {
                if (value.Length >= 4)
                {
                    _name = value;
                }
                else
                {
                    throw new ArgumentException(value);
                }
            }
        }
        private int _quantityInStock;
        public int QuantityInStock {
            get {
                return _quantityInStock;
            }
            set {
                if (value >= 10)
                {
                    _quantityInStock = value;
                }
                else {
                    throw new ArgumentException(value.ToString());
                }
            }
        }
        private decimal _price;
        public decimal Price {
            get {
                return _price;
            }
            set {
                if (value >= 0)
                {
                    _price = value;
                }
                else {
                    throw new ArgumentException(value.ToString());
                }
            }
        }

        public SparePart(int id,string name, int quantityInStock, decimal price)
        {
            Id = id;
            Name = name;
            QuantityInStock = quantityInStock;
            Price = price;
        }
    }
}
