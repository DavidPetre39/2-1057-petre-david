using System;

namespace _2_1057_PETRE_DAVID.Models
{
    public class Contract
    {
        public Guid Id { get; set; }
        public Guid IdFurnizor { get; set; }
        public DateTime DataSemnare { get; set; }
        private DateTime _dataExpirare;
        public DateTime DataExpirare
        {
            get
            {
                return _dataExpirare;
            }
            set
            {
                if (value <= DataSemnare)
                    throw new ArgumentException("Data expirarii trebuie sa fie dupa data semnarii!");               
                _dataExpirare = value;
            }
        }
        private decimal _valoare;
        public decimal Valoare
        {
            get
            {
                return _valoare;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Valoarea contractului trebuie sa fie mai mare decat 0!");
                _valoare = value;
            }
        }
    }
}
