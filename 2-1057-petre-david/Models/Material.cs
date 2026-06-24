using System;

namespace _2_1057_PETRE_DAVID.Models
{
    public class Material
    {
        public Guid Id { get; set; }
        private string _denumire;
        public string Denumire
        {
            get
            {
                return _denumire;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 2)
                    throw new ArgumentException("Denumirea trebuie sa aiba minim 2 caractere!");
                _denumire = value;
            }
        }
        private decimal _pret;
        public decimal Pret
        {
            get
            {
                return _pret;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Pretul trebuie sa fie mai mare decat 0!");
                _pret = value;
            }
        }
        private int _stoc;
        public int Stoc
        {
            get
            {
                return _stoc;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Stocul nu poate fi negativ!");
                _stoc = value;
            }
        }
        public string UnitateDeMasura { get; set; }
        public Material()
        {
            Id = Guid.NewGuid();
        }
    }
}
