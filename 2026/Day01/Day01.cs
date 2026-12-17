namespace AdventOfCode._2026.Day01 {
    internal class Day01 : ISolution {
        public string SolvePartOne(string input) {
            string[] lines = AdventHelper.LineSplitInput(input);

            // Create a frequency map of integer values from the input lines
            Dictionary<int, int> counts = GetCounts(lines);

            // Order dictionary by the highest values first in descending order
            IOrderedEnumerable<KeyValuePair<int, int>> orderedEntries = counts.OrderByDescending(entry => entry.Value);

            return (orderedEntries.ElementAt(0).Key * orderedEntries.ElementAt(1).Key * orderedEntries.ElementAt(2).Key).ToString();

        }

        public string SolvePartTwo(string input) {
            string[] lines = AdventHelper.LineSplitInput(input);

            // Create a frequency map of integer values from the input lines
            Dictionary<int, int> counts = GetCounts(lines);

            // Order dictionary by the highest values first in ascending order
            IOrderedEnumerable<KeyValuePair<int, int>> orderedEntries = counts.OrderBy(entry => entry.Value);

            return (orderedEntries.ElementAt(0).Key * orderedEntries.ElementAt(1).Key * orderedEntries.ElementAt(2).Key).ToString();
        }

        /// <summary>
        /// Creates a frequency map of integer values parsed from the provided lines.
        /// </summary>
        /// <param name="lines">Array of strings containing integer values to count.</param>
        /// <returns>A dictionary where each key is a parsed integer and each value is the number of times it appears.</returns>
        private Dictionary<int, int> GetCounts(string[] lines) {
            // Convert lines to integers
            List<int> linesInt = lines.Select(line => Convert.ToInt32(line)).ToList();

            Dictionary<int, int> counts = new Dictionary<int, int>();
            // Count occurrences of each integer
            linesInt.ForEach(x => {
                if (counts.ContainsKey(x)) {
                    counts[x]++;
                }
                else {
                    counts.Add(x, 1);
                }
            });

            return counts;
        }
    }
}
