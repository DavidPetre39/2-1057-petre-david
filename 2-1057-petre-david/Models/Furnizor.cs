using System;
using System.Linq;

namespace _2_1057_PETRE_DAVID.Models
{
    public class Furnizor
    {
        public Guid Id {get;set;}
        private string _nume;
        public string Nume
        {
            get
            {
                return _nume;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 2)
                    throw new ArgumentException("Denumirea trebuie sa aiba minim 2 caractere!");
                _nume = value;
            }
        }
        private string _telefon;
        public string Telefon
        {
            get
            {
                return _telefon;
            }
            set
            {
                if (value.Length != 10 || !value.All(char.IsDigit))
                    throw new ApplicationException("Numarul de telefon trebuie sa aiba 10 cifre!");
                _telefon = value;
            }
        }
        private string _email;
        public string Email
        {
            get
            {
                return _email;
            }
            set
            {
                if (!(value.Contains("@") && value.Contains(".")))
                    throw new ApplicationException("Email-ul nu are formatul corect!");
                _email = value;
            }
        }

        private string _adresa;
        public string Adresa
        {
            get
            {
                return _adresa;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ApplicationException("Adresa nu poate fi goala!");
                if (value.Length < 5 || value.Length > 100)
                    throw new ApplicationException("Adresa trebuie sa aiba intre 5 si 100 caractere!");
                _adresa = value;
            }
        }
        public Furnizor() 
        {
            Id = Guid.NewGuid();
        }
    }
}
