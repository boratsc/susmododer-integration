using System;

namespace SUSModder.Integration.Models
{
    /// <summary>
    /// Konwerter między GameId (int) a kodem lobby (string 4-6 znaków A-Z).
    /// 
    /// Algorytm z PoC lookup_lobby.py, portowany do C#.
    /// Among Us używa własnego kodowania: gameId → 6-znakowy kod z liter A-Z.
    /// </summary>
    public static class GameCodeConverter
    {
        private const string Alphabet = "QWXRTYLPESDFGHUJKZOCVBINMA";
        private const int AlphabetLength = 26;

        /// <summary>
        /// Konwertuje gameId (int) na kod lobby (string).
        /// Przykład: 123456 → "ABCDEF"
        /// </summary>
        /// <param name="gameId">ID gry jako integer.</param>
        /// <returns>Kod lobby jako string.</returns>
        public static string IntToGameName(int gameId)
        {
            // Kod ujemny? Among Us używa ujemnych gameId dla prywatnych lobby.
            // Konwertujemy na dodatni dla spójności.
            if (gameId < 0)
                gameId = -gameId;

            // Algorytm z Among Us: gameId → 6 liter z alfabetu
            var chars = new char[6];
            var v2 = gameId;

            for (var i = 5; i >= 0; i--)
            {
                var index = v2 % AlphabetLength;
                v2 /= AlphabetLength;
                chars[i] = Alphabet[index];
            }

            // Trim leading 'Q' (puste znaki w kodowaniu AU)
            var result = new string(chars).TrimStart('Q');
            return result.Length >= 4 ? result : result.PadLeft(4, 'Q');
        }

        /// <summary>
        /// Konwertuje kod lobby (string) na gameId (int).
        /// Przykład: "ABCDEF" → 123456
        /// </summary>
        /// <param name="code">Kod lobby jako string (4-6 znaków).</param>
        /// <returns>GameId jako integer.</returns>
        public static int GameNameToInt(string code)
        {
            if (string.IsNullOrEmpty(code))
                return 0;

            code = code.ToUpperInvariant().Trim();

            // Wypełnij do 6 znaków (prefix 'Q')
            if (code.Length < 6)
                code = code.PadLeft(6, 'Q');

            var result = 0;
            for (var i = 0; i < 6; i++)
            {
                var c = code[i];
                var index = Alphabet.IndexOf(c);
                if (index < 0)
                    return 0; // Nieprawidłowy znak

                result = result * AlphabetLength + index;
            }

            return result;
        }

        /// <summary>
        /// Sprawdza czy kod lobby ma prawidłowy format.
        /// </summary>
        public static bool IsValidCode(string code)
        {
            if (string.IsNullOrEmpty(code))
                return false;

            code = code.ToUpperInvariant().Trim();
            if (code.Length < 4 || code.Length > 6)
                return false;

            foreach (var c in code)
            {
                if (Alphabet.IndexOf(c) < 0)
                    return false;
            }

            return true;
        }
    }
}
