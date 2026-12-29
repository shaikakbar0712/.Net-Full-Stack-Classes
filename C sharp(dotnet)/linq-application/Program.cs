using System.Text;
using System.Collections.Generic;
using System.Linq; // Unlocks System.Linq.Enumerable methods

// async Task DownloadFile()
// {
//     Console.WriteLine("Downloading Stated");
//     for(int i = 0;i <= 20; i++)
//     {
//         await Task.Delay(5000);

//         Console.WriteLine(i);
//         }
//         Console.WriteLine("Downloading Completed");
// }

// Task task = DownloadFile();
// Console.WriteLine("Performing other operations");
// await task;
// Console.WriteLine(task);
// // 1. Array (int[]) -> implements IEnumerable<int>

// int[] scores = { 45, 82, 91, 60, 99 };
// var highScores = scores.Where(s => s > 80).OrderByDescending(s => s);
// Console.WriteLine("Array: " + string.Join(", ", highScores)); // 99, 91, 82

// // 2. List<T> -> implements IEnumerable<string>
// List<string> cities = new() { "Hyderabad", "Chennai", "Bengaluru", "Mumbai" };
// var filteredCities = cities.Where(c => c.Length > 7).Select(c => c.ToUpper());
// Console.WriteLine("List: " + string.Join(", ", filteredCities)); // HYDERABAD, BENGALURU

// // 3. Dictionary<TKey, TValue> -> implements IEnumerable<KeyValuePair<string, double>>
// Dictionary<string, double> movieRatings = new()
// {
//     { "AOT", 10.0 },
//     { "King", 7.5 },
//     { "RRR", 8.5 }
// };

// var topMovies = movieRatings
//     .Where(kvp => kvp.Value > 8.0)
//     .Select(kvp => $"{kvp.Key} ({kvp.Value})");

// Console.WriteLine("Dictionary: " + string.Join(", ", topMovies)); // AOT (10), RRR (8.5)

// //Deferred Execution(Lazy)
// List<int> numbers = new() { 5, 12, 20 };

// // 1. Query is DEFINED here, NOT executed yet!
// var res = numbers.Where(n => n > 10);

// // 2. Add a new number AFTER defining the query
// numbers.Add(30);

// // 3. Query EXECUTES now during string.Join (includes 30!)
// Console.WriteLine("First run: " + string.Join(", ", res)); // Output: 12, 20, 30

// // 4. Modify the list again
// numbers.Add(40);

// // 5. Query RE-EXECUTES again (includes 40!)
// Console.WriteLine("Second run: " + string.Join(", ", res)); // Output: 12, 20, 30, 40


// int[] arr = { 10, 20, 30, 40, 50, 60 };
// var result = from n in arr
//              where n > 15
//              select n;
// foreach (var item in result)
// {
//     Console.Write($"{item} ");
// }

// Console.WriteLine("\n -------Method Syntax----------\n");
// int[] arr1 = { 1, 2, 3, 4, 5, 50, 213, 54, 3, 233 };
// var result1 = arr1.Where(n => n > 15);

// foreach (var item in result1)
// {
//     Console.Write($"{item} ");
// }

// Console.Write("\n");
// List<int> ls = new() { 10, 20, 40, 50, 80 };
// List<int> res1 = ls.Where(n => n >= 20 && n <= 50).ToList();

// Console.WriteLine(string.Join(",", res1));


// var res2 = arr.Where(x => x >= 20 && x <= 10000).Select(n => n * n);
// Console.WriteLine(string.Join(",", res2));

//Aggregation
// int[] numbers = { 10, 20, 03, 40, 50 };
// Console.WriteLine(numbers.Sum());
// Console.WriteLine(numbers.Count());
// Console.WriteLine(numbers.Average());
// Console.WriteLine(numbers.Min());
// Console.WriteLine(numbers.Max());


List<Movie> movies = new List<Movie>()
{
    new Movie{ActorsDetails=new Actors{ActorName="A",CoActorName="B"},Title="Reality", Rating=9.5, Genre="Drama"},
    new Movie{ActorsDetails=new Actors{ActorName="B",CoActorName="C"},Title="RRR", Rating=8.5, Genre="Action"},
    new Movie{ActorsDetails=new Actors{ActorName="A",CoActorName="B"},Title="bahubali", Rating=9.9, Genre="Action"},
    new Movie{ActorsDetails=new Actors{ActorName="A",CoActorName="B"},Title="King", Rating=7.5, Genre="Action"},
    new Movie{ActorsDetails=new Actors{ActorName="A",CoActorName="B"},Title="AOT", Rating=10, Genre="Drama"},
    new Movie{ActorsDetails=new Actors{ActorName="A",CoActorName="B"},Title="Bass", Rating=5.5, Genre="Comedy"},
};

// var res4 = movies.Where(m => m.Rating > 8).OrderByDescending(m => m.Rating).Select(m => $"{m.Title} - {m.ActorsDetails.ActorName} - {m.ActorsDetails.CoActorName}");

var res6 = movies
    .GroupBy(movie => movie.Genre)
    .Select(g => new
    {
        Genre = g.Key,
        TotalMovies = g.Count(),
        MaxRatings=g.Max(x=>x.Rating),
        MinRatings=g.Min(x=>x.Rating)
    });
    foreach(var item in res6){
Console.WriteLine(string.Join("\n",res6));

}


int[] arr2 = { 10, 20, 30, 45, 65, 30, 45, 67, 86 };

var res7 = arr2
    .GroupBy(m => m)
    .Select(x => new { TotalCount = x.Count(), No = x.Key })
    .ToList();

foreach (var item in res7)
{
    Console.WriteLine($"{item.No}-{item.TotalCount}");
}


// var movieRating=movies.First(x=>x.Rating>8);
// Console.WriteLine($"{movieRating.Rating}-{movieRating.Title}");

var movieRating = movies.FirstOrDefault(x => x.Rating > 10);
Console.WriteLine($"{movieRating?.Rating}-{movieRating?.Title ?? "Movie Not Found!!!!!!"}");

//Any() & All()
bool res8=movies.Any(m=>m.Rating>0);
Console.WriteLine(res8);
bool res9=movies.All(m=>m.Rating>5);
Console.WriteLine(res9);

int[] arr={10,23,4,3,33,4,56,76,43,33,76,3,10};

var uniqueElements=arr.Distinct();
Console.WriteLine(string.Join(",",uniqueElements));
var uniqueElementsOnCondition = arr.DistinctBy(m => m > 10);
Console.WriteLine(string.Join(",", uniqueElementsOnCondition));

int pageNo=2;
int pageSize=2;
int[] arr3={1,2,3,4,5,6,7,8,9,10};

var paginationElements = arr3.Skip((pageNo-1)*pageSize).Take(pageSize).ToList();
Console.WriteLine(string.Join(",",paginationElements));

// // file handing
// Console.WriteLine(Directory.Exists(@"D:\.NetFullStack\C sharp(dotnet)\linq-application\CSS"));

// Directory.CreateDirectory(@"D:\.NetFullStack\C sharp(dotnet)\linq-application\dotnetCreateFolder");

// using FileStream stream = new FileStream(@"D:\.NetFullStack\C sharp(dotnet)\linq-application\dotnetCreateFolder\sample.txt", FileMode.Create, FileAccess.Write);
// using FileStream streamPdf = new FileStream(@"D:\.NetFullStack\C sharp(dotnet)\linq-application\dotnetCreateFolder\sample.pdf", FileMode.Create, FileAccess.Write);

// byte[] data = Encoding.UTF8.GetBytes("Welcome to C#");
// await streamPdf.WriteAsync(data);


string folderPath = @"D:\.NetFullStack\C sharp(dotnet)\linq-application\dotnetCreateFolder";
string txtPath = Path.Combine(folderPath, "sample.txt");
string pdfPath = Path.Combine(folderPath, "sample.pdf");

// 1. Write to sample.pdf
using (FileStream streamPdf = new(pdfPath, FileMode.Create, FileAccess.Write))
{
    byte[] data = Encoding.UTF8.GetBytes("Welcome to .net");
    await streamPdf.WriteAsync(data);
}

// 2. Read from sample.txt (passing the open FileStream into StreamReader)
using FileStream stream = new(txtPath, FileMode.Open, FileAccess.Read);
using StreamReader reader = new(stream);
Console.WriteLine(reader.ReadToEnd());
