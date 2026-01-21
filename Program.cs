//Task1
// var numbers = new List<int>() { 1, 2, 3, 2, 5, 2 };
// int n=numbers.LastIndexOf(2);
// Console.WriteLine(n);

//Task2
// var numbersA = new List<int>() { 1, 2, 3, 4, 5 };
// var numbersB = new List<int>() { 2, 3, 5 };
// bool n=numbersB.All(x=>numbersA.Contains(x));
// Console.WriteLine(n);


// Task3
// var letters = new List<string>() { "A", "B", "C", "D" };
// letters.Reverse();
// foreach (var item in letters)
// {
//     System.Console.WriteLine(item);
// }

//Task4
// var values = new List<int>() { 10, 20, 30, 40, 50 };
// bool choli=values.Count==0;
// Console.WriteLine(choli);
// values.Clear();
// bool chol=values.Count==0;
// Console.WriteLine(chol);

//Task5
// var values = new List<int>() { 10, 20, 30, 40, 50 };
// var n=values.GetRange(1,3);
// foreach (var item in n)
// {
//     Console.Write(item+" ");
// }

//Task6
// var mixedNumbers = new List<int>() { 5, 1, 4, 2, 3 };
// mixedNumbers.Sort();
// foreach (var item in mixedNumbers)
// {
//     Console.Write(item+", ");
// }
// System.Console.WriteLine();
// mixedNumbers.Reverse();
// foreach (var item in mixedNumbers)
// {
//     Console.Write(item+", ");
// }

//Task7
// var clearList = new List<int>() { 1, 2, 3 };
// int n=clearList.Count();
// Console.WriteLine(n);
// clearList.Clear();
// int chol=clearList.Count();
// Console.WriteLine(chol);


//Task8
// var minMaxList = new List<int>() { 12, 3, 45, 7, 19 };
// int min=minMaxList.Min();
// int max=minMaxList.Max();
// Console.WriteLine($"Minimum: {min} /n Maxsimum: {max}");

// Task9
// var conditionList = new List<int>() { 1, 2, 3, 4, 5, 6 };
// conditionList.RemoveAll(n => n % 2 == 0);
// foreach (var item in conditionList)
// {
//     System.Console.WriteLine(item);
// }

//Task10
// var shuffleList = new List<int>() { 1, 2, 3, 4, 5 };
// var n=shuffleList.Shuffle();
// foreach (var item in n)
// {
//     Console.Write(item+", ");
// }