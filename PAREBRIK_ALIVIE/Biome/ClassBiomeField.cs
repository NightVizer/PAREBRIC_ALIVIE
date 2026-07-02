using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PAREBRIK_ALIVIE.Interfaces;

namespace PAREBRIK_ALIVIE.Biome
{
    public class ClassBiomeField : IGeneralParametersOfTheItems
    {
        public double Id { get; set; } = 0.0;
        public string Description { get; set; } = "";
        public int restoringHealth = 0;
        public int sellPrice = 0;
        public int buyPrice = 0;
        public bool Stackable { get; set; } =  false;
        public string NotFullDescription { get; set; } = "";
        public ClassBiomeField(double Id)
        {
            this.Id = Id;

        }
        public ClassBiomeField(double Id, string Description, int restoringHealth, int sellPrice, int buyPrice, bool Stackable)
        {
            this.Id = Id;
            this.Description = Description;
            this.restoringHealth = restoringHealth;
            this.sellPrice = sellPrice;
            this.buyPrice = buyPrice;
            this.Stackable = Stackable;

            NotFullDescription = WrapText(this.Description, 38);
            this.Description = NotFullDescription;
            this.Description = AddAdvancedDescription(this.Description);
        }
        public string AddAdvancedDescription(string inputText)
        {
            inputText += $"\n\nЦена продажи: {sellPrice}; Цена покупки: {buyPrice} \nВосстановление здоровья: {restoringHealth}";

            return inputText;
        }
        public string WrapText(string inputText, int maxCharsPerLine)
        {
            if (string.IsNullOrEmpty(inputText))
            {
                return string.Empty;
            }

            if (maxCharsPerLine <= 0)
            {
                // Можно выбросить исключение или вернуть исходную строку,
                // в зависимости от требований. Вернем исходную для простоты,
                // или лучше выбросить ArgumentOutOfRangeException
                throw new ArgumentOutOfRangeException(nameof(maxCharsPerLine), "Максимальная длина строки должна быть положительным числом.");
            }

            // Разбиваем строку на слова. RemoveEmptyEntries убирает пустые строки,
            // которые могут появиться, если подряд идет несколько пробелов.
            string[] words = inputText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length == 0) // Если строка состояла только из пробелов или была пустой
            {
                return string.Empty;
            }

            StringBuilder resultBuilder = new StringBuilder();
            StringBuilder currentLineBuilder = new StringBuilder();

            foreach (string word in words)
            {
                // Если слово само по себе длиннее максимальной длины строки,
                // оно будет на своей собственной строке (мы не разбиваем слова).
                // Если бы нужно было разбивать, логика была бы сложнее.
                if (word.Length > maxCharsPerLine)
                {
                    // Если в текущей строке что-то есть, завершаем ее
                    if (currentLineBuilder.Length > 0)
                    {
                        resultBuilder.Append(currentLineBuilder.ToString());
                        resultBuilder.Append('\n');
                        currentLineBuilder.Clear();
                    }
                    // Добавляем длинное слово на отдельную строку
                    resultBuilder.Append(word);
                    resultBuilder.Append('\n'); // И сразу перенос после него
                    continue; // Переходим к следующему слову
                }

                // Проверяем, поместится ли слово в текущую строку
                // (учитываем пробел, если строка не пустая)
                if (currentLineBuilder.Length == 0) // Первая слово в строке
                {
                    currentLineBuilder.Append(word);
                }
                // Длина текущей строки + пробел + длина слова
                else if (currentLineBuilder.Length + 1 + word.Length <= maxCharsPerLine)
                {
                    currentLineBuilder.Append(' ');
                    currentLineBuilder.Append(word);
                }
                else // Слово не помещается, начинаем новую строку
                {
                    resultBuilder.Append(currentLineBuilder.ToString());
                    resultBuilder.Append('\n');
                    currentLineBuilder.Clear();
                    currentLineBuilder.Append(word);
                }
            }

            // Добавляем остаток из currentLineBuilder, если он есть
            if (currentLineBuilder.Length > 0)
            {
                resultBuilder.Append(currentLineBuilder.ToString());
            }

            // Если результат заканчивается на \n (например, после очень длинного слова),
            // а это было последнее слово, то \n может быть лишним.
            // Однако, по логике, \n ставится ПЕРЕД началом новой строки,
            // или сразу ПОСЛЕ очень длинного слова.
            // Последняя собранная строка добавляется без \n в конце.
            // Если результат пуст (например, все слова были длиннее maxCharsPerLine и последним было такое),
            // и он состоит только из \n, то его можно убрать, но это редкий кейс.
            // Обычно, если последняя строка была сформирована длинным словом, то \n в конце уместен.
            // Если же после этого нет других слов, то можно его удалить.
            // Текущая логика не должна оставлять лишний \n в самом конце, если после него нет текста.

            // Если результат заканчивается на \n, и это был единственный символ (например, от длинного слова)
            // или если не было других слов после переноса от длинного слова.
            if (resultBuilder.Length > 0 && resultBuilder[resultBuilder.Length - 1] == '\n')
            {
                // Это может произойти, если последнее слово было очень длинным
                // и после него не было других слов. В таком случае, этот \n может быть лишним.
                // Однако, если представить, что текст продолжается, то \n оправдан.
                // Для консистентности, если после \n нет ничего, можно его убрать.
                // Но это зависит от точных требований. Оставим как есть, так как это
                // означает, что длинное слово "завершило" свою строку.
            }


            return resultBuilder.ToString();
        }
    }
}
