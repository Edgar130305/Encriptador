using System.Text;

namespace Encriptador.Model
{
    public class EncriptadorModel
    {
        private readonly Dictionary<char, string> _matrizValores = new Dictionary<char, string>
    {
        {'A', "101"}, {'B', "102"}, {'C', "103"}, {'D', "104"}, {'E', "105"},
        {'F', "106"}, {'G', "107"}, {'H', "108"}, {'I', "109"}, {'J', "110"},
        {'K', "111"}, {'L', "112"}, {'M', "113"}, {'N', "114"}, {'Ñ', "115"},
        {'O', "116"}, {'P', "117"}, {'Q', "118"}, {'R', "119"}, {'S', "120"},
        {'T', "121"}, {'U', "122"}, {'V', "123"}, {'W', "124"}, {'X', "125"},
        {'Y', "126"}, {'Z', "127"}, {' ', "000"}
    };

        public string Encriptar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return string.Empty;
            var resultado = texto.ToUpper().Where(c => _matrizValores.ContainsKey(c))
                                 .Select(c => _matrizValores[c]);
            return string.Join("-", resultado);
        }

        public string Desencriptar(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo)) return string.Empty;
            var matrizInversa = _matrizValores.ToDictionary(x => x.Value, x => x.Key);
            var resultado = new StringBuilder();

            foreach (var p in codigo.Split('-'))
            {
                if (matrizInversa.TryGetValue(p.Trim(), out char letra))
                    resultado.Append(letra);
            }
            return resultado.ToString();
        }

        public string ObtenerMatrizTexto() =>
            string.Join(" | ", _matrizValores.Select(x => $"{x.Key}={x.Value}"));
    }
}
