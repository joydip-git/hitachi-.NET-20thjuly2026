namespace WordCountFinderApp.Logic
{
    public class WordCountFinder
    {
        public SortedDictionary<string, int> CountWordFrequency(string sentence)
        {
            if (!string.IsNullOrEmpty(sentence))
            {
                //1. find out all the separators in the sentence
                var separators = FindSeparators(sentence);

                //2. split the sentence using those separators
                string[] words = sentence.Split(separators, StringSplitOptions.RemoveEmptyEntries);

                //3. actual logic
                var result = new SortedDictionary<string, int>();

                foreach (var item in words)
                {
                    if (result.ContainsKey(item.ToLower()))
                    {
                        var count = result[item.ToLower()];
                        result[item.ToLower()] = count++;
                    }
                    else
                        result.Add(item.ToLower(), 1);
                }
                return result;
            }
            else
                throw new ArgumentException($"the input is either null or empty");
        }
        private char[]? FindSeparators(string sentence)
        {
            var separators = new HashSet<char>();
            foreach (char item in sentence)
            {
                if (!char.IsLetterOrDigit(item))
                {
                    separators.Add(item);
                }
            }
            //return separators.ToArray<char>();
            return [.. separators];
        }
    }
}
