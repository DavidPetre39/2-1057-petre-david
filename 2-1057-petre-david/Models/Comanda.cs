using System;

namespace _2_1057_PETRE_DAVID.Models
{
    public class Comanda
    {
        public Guid Id { get; set; }
        public Guid IdFurnizor { get; set; }
        public DateTime DataComanda { get; set; }
        private string _status;
        public string Status
        {
            get
            {
                return _status;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Statusul nu poate fi gol!");
                _status = value;
            }
        }

        private decimal _valoareTotala;
        public decimal ValoareTotala
        {
            get
            {
                return _valoareTotala;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Valoarea totala nu poate fi negativa!");
                _valoareTotala = value;
            }
        }
    }
}
