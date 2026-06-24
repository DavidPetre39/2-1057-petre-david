using System;

namespace _2_1057_PETRE_DAVID.Models
{
    public class DetaliiComanda
    {
        public Guid Id { get; set; }
        public Guid IdComanda { get; set; }
        public Guid IdMaterial { get; set; }
        private int _cantitate;
        public int Cantitate
        {
            get
            {
                return _cantitate;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Cantitatea trebuie sa fie mai mare decat 0!");
                _cantitate = value;
            }
        }
        private decimal _pretUnitate;
        public decimal PretUnitate
        {
            get
            {
                return _pretUnitate;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Pretul pe unitate trebuie sa fie mai mare decat 0!");
                    _pretUnitate = value;
            }
        }
    }
}
