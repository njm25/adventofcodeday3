public class Program
{
    public static void Main()
    {
        string path = "testinput.txt";

        List<string> banks = File.ReadAllText(path)
            .Split("\r\n")
            .ToList();

        int totalJoltageOutput = GetTotalJoltageOutput(banks);

        Console.WriteLine($"Total Joltage Output: {totalJoltageOutput}");
    }

    private static int GetTotalJoltageOutput(List<string> banks)
    {
        int totalJoltageOutput = -1;

        int totalSum = 0;

        foreach(string bank in banks)
            totalSum += FindMaxBankJolts(bank);

        totalJoltageOutput = totalSum;

        return totalJoltageOutput;
    }

    private static int FindMaxBankJolts(string bank)
    {
        int maxBankJolts = -1;

        List<(int value, int index)> joltageRatings = bank
                .ToCharArray()
                .Select((v, i) => (int.Parse(v.ToString()), i))
                .ToList();

        int firstNumber = 0;
        int secondNumber = 0;

        (int value, int index) highestRating = joltageRatings
            .OrderByDescending(x => x.value)
            .First();

        (int value, int index) secondHighestRating = joltageRatings
            .OrderByDescending(x => x.value)
            .Skip(1)
            .First();

        if (highestRating.index == joltageRatings.Count() - 1)
        {
            secondNumber = highestRating.value;
            firstNumber = secondHighestRating.value;
        } 
        else
        {
            (int value, int index) nextRating = joltageRatings
                .Where(x => x.index > highestRating.index)
                .OrderByDescending(x => x.value)
                .First();

            firstNumber = highestRating.value;
            secondNumber = nextRating.value;
        }

        maxBankJolts = int.Parse($"{firstNumber}{secondNumber}");

        return maxBankJolts;
    }


}