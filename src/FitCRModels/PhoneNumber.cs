namespace FitCRModels
{
    /// <summary>Representa un número de teléfono con su código de país.</summary>
    public class PhoneNumber
    {
        private const int DefaultCode = 506;

        /// <summary>Crea el número a partir de un texto. Acepta solo los dígitos o el formato +código dígitos. Si no trae código usa el de Costa Rica (506).</summary>
        /// <param name="number">Texto con el número.</param>
        public PhoneNumber(string number)
        {
            this.Code = DefaultCode;

            if (string.IsNullOrWhiteSpace(number))
            {
                return;
            }

            if (number.StartsWith('+'))
            {
                var parts = number.Split(' ');
                this.Code = int.Parse(parts[0].Substring(1));
                this.Digits = int.Parse(parts[1]);
            }
            else
            {
                this.Digits = int.Parse(number);
            }
        }

        /// <summary>Código de país, por ejemplo 506.</summary>
        public int Code { get; set; }

        /// <summary>Dígitos del número sin el código de país.</summary>
        public int Digits { get; set; }

        /// <summary>Devuelve el número en el formato +código dígitos.</summary>
        /// <returns>El texto del número.</returns>
        public override string ToString()
        {
            return $"+{this.Code} {this.Digits}";
        }
    }
}
