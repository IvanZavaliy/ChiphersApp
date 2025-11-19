// Завалій Іван
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace CiphersApp
{
    public static class Program
    {

        public const string EN = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        public const string UA = "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";
        public const string RU = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        public static string alphabet;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }

        static char[] RemoveAtArray(char[] array, int index)
        {
            char[] newArray = new char[array.Length - 1];
            
            for (int i = 0; i < index; i++) newArray[i] = array[i];
            for (int i = index++; i < array.Length; i++) newArray[i - 1] = array[i];

            array = newArray;
            return newArray;
        }

        static string RemoveSpace(string input)
        {
            char[] inputArray = input.ToCharArray();
            for (int i = 0; i < inputArray.Length; i++)
            {
                if (inputArray[i] == ' ')
                {
                    inputArray = RemoveAtArray(inputArray, i += 1);
                }
            }
            return new string(inputArray);
        }

        public static string CaesarCipher(string input)
        {
            input = RemoveSpace(input);

            int i, j;
            string output;

            char[] result = input.ToCharArray();

            for (i = 0; i < input.Length; i++)
            {
                for (j = 0; j < alphabet.Length; j++)
                {
                    if (input[i] == alphabet[j])
                    {
                        if (j == alphabet.Length - 1)
                        {
                            result[i] = alphabet[2];
                        }
                        else if (j == alphabet.Length - 2)
                        {
                            result[i] = alphabet[1];
                        }
                        else if (j == alphabet.Length - 3)
                        {
                            result[i] = alphabet[0];
                        }
                        else
                        {
                            result[i] = alphabet[j + 3];
                        }
                        break;
                    }
                }
            }

            output = new string(result);
            return output;
        }

        public static string ShiftCipher(string input, int h, bool direction)
        {
            input = RemoveSpace(input);

            int i, j, k;
            char[] result = input.ToCharArray();
            string output;

            for (i = 0; i < input.Length; i++)
            {
                for (j = 0; j < alphabet.Length; j++)
                {
                    if (input[i] == alphabet[j])
                    {
                        for (k = 0; k < h; k++)
                        {
                            if (direction)
                            {
                                if (alphabet[j] == alphabet[alphabet.Length - 1])
                                {
                                    j = 0;
                                }
                                result[i] = alphabet[j++];
                            }
                            else
                            {
                                if (alphabet[j] == alphabet[0])
                                {
                                    j = alphabet.Length - 1;
                                }
                                result[i] = alphabet[j--];
                            }
                        }
                        break;
                    }
                }
            }

            output = new string(result);
            return output;
        }

        public static string PalisadeCipher( string input, int height)
        {
            if (height == 1) return input;

            input = RemoveSpace(input);

            int inputLength = input.Length;
            int[] inputVector = new int[inputLength];
            int delta = 1;
            int charPosInEncStr = 0;
            string[] res = new string[height];
            string result = string.Empty;

            for (int i = 0; i < inputLength; i++)
            {
                if (charPosInEncStr > height - 2 || (charPosInEncStr <= 0 && delta < 0)) delta = -delta;
                inputVector[i] = charPosInEncStr;
                charPosInEncStr += delta;
            }

            for (int i = 0; i < inputLength; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    if (inputVector[i] == j)
                        res[j] += input[i];
                }
            }

            for (int i = res.Length - 1; i != -1; i--) result += res[i];

            return result;
        }

        static public string VigenereCipher(string input, string key)
        {
            input = RemoveSpace(input);

            char[] characters = alphabet.ToCharArray();
            string result = "";

            int keyIndex = 0;
            int cipherIndex = 0;

            foreach (char symbol in input)
            {
                if (UA.Contains(symbol))
                {
                    cipherIndex = (Array.IndexOf(characters, symbol) + Array.IndexOf(characters, key[keyIndex].ToString().ToUpper()[0])) % alphabet.Length;

                    result += characters[cipherIndex];

                    keyIndex = (keyIndex + 1) % key.Length;
                }
                else result += symbol;
            }

            return result;
        }

        static public string ModifiedVigenereCipher(string input, string key)
        {
            char[] characters = alphabet.ToCharArray();
            string interimResult = "";
            string result = "";

            int keyIndex = 0;
            int cipherIndex = 0;

            for (int i = 0; i < input.Length; i++)
            {
                for (int j = 0; j < alphabet.Length; j++)
                {
                    if (input[i] == alphabet[j])
                    {
                        if (j == 0)
                        {
                            interimResult += alphabet[0];
                            break;
                        }
                        else
                        {
                            interimResult += alphabet[alphabet.Length - j];
                            break;
                        }
                    }
                }
            }

            foreach (char symbol in interimResult)
            {
                if (UA.Contains(symbol))
                {
                    cipherIndex = (Array.IndexOf(characters, symbol) + Array.IndexOf(characters, key[keyIndex].ToString().ToUpper()[0])) % alphabet.Length;

                    result += characters[cipherIndex];

                    keyIndex = (keyIndex + 1) % key.Length;
                }
                else result += symbol;
            }

            return result;
        }

        static public string AutoKeyCipher(string input, string key)
        {
            input = RemoveSpace(input);

            char[] characters = alphabet.ToCharArray();
            string result = "";

            string extendedKey = key.ToUpper();
            int inputIndex = 0;
            int cipherIndex = 0;

            foreach (char symbol in input.ToUpper())
            {
                if (alphabet.Contains(symbol))
                {
                    inputIndex = Array.IndexOf(characters, symbol);
                    cipherIndex = (inputIndex + Array.IndexOf(characters, extendedKey[0])) % alphabet.Length;

                    result += characters[cipherIndex];

                    extendedKey += characters[inputIndex];
                    extendedKey = extendedKey.Substring(1);
                }
                else
                {
                    result += symbol;
                }
            }

            return result;
        }

        public static string MetricCipher(string input, string key)
        {
            string cleanInput = input.Replace(" ", "");
            string cleanKey = key.Replace(" ", "");

            int columns = cleanKey.Length;
            int rows = (int)Math.Ceiling((double)cleanInput.Length / columns);

            char[,] table = new char[rows, columns];
            int index = 0;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    if (index < cleanInput.Length)
                    {
                        table[r, c] = cleanInput[index];
                        index++;
                    }
                    else
                    {
                        table[r, c] = ' ';
                    }
                }
            }

            int[] order = new int[columns];
            for (int i = 0; i < columns; i++)
            {
                order[i] = i;
            }

            Array.Sort(order, (a, b) => cleanKey[a].CompareTo(cleanKey[b]));

            StringBuilder encryptedText = new StringBuilder();
            foreach (int col in order)
            {
                for (int r = 0; r < rows; r++)
                {
                    if (table[r, col] != ' ')
                    {
                        encryptedText.Append(table[r, col]);
                    }
                }
            }

            return encryptedText.ToString();
        }

    }
}