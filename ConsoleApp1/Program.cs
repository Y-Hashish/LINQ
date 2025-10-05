using System.Numerics;
using System.Xml.Linq;

namespace ConsoleApp1
{
    internal class Program
    {

        static void Main(string[] args)
        {
            List<Car> cars = new List<Car>
        {
            new Car { price = 15000, number = "ABC123", speed = 180, model = 2015, color = "Red", safty = new List<string>{"airbags", "abs", "EBD" ,"traction"} },
            new Car { price = 21563, number = "yousef", speed = 180, model = 2015, color = "Red", safty = new List<string>{"airbags", "abs", "EBD" ,"traction"} },
            new Car { price = 20000, number = "XYZ456", speed = 200, model = 2018, color = "Blue", safty = new List<string>{"airbags", "abs"} },
            new Car { price = 30000, number = "JKL789", speed = 220, model = 2020, color = "Black", safty = new List<string>{"airbags", "abs", "EBD"} },
            new Car { price = 25000, number = "QWE111", speed = 190, model = 2017, color = "White", safty = new List<string>{"airbags"} },
            new Car { price = 18000, number = "RTY222", speed = 170, model = 2016, color = "Silver", safty = new List<string>{"abs"} },
            new Car { price = 22000, number = "UIO333", speed = 210, model = 2019, color = "Green", safty = new List<string>{"airbags", "traction"} },
            new Car { price = 28000, number = "PAS444", speed = 230, model = 2021, color = "Gray", safty = new List<string>{"airbags", "abs", "lane assist"} },
            new Car { price = 35000, number = "DFG555", speed = 240, model = 2022, color = "Yellow", safty = new List<string>{"airbags", "abs", "EBD", "ESP"} },
            new Car { price = 12000, number = "HJK666", speed = 160, model = 2012, color = "Blue", safty = new List<string>{"none"} },
            new Car { price = 27000, number = "LMN777", speed = 220, model = 2020, color = "Red", safty = new List<string>{"airbags", "abs", "traction"} },
            new Car { price = 19500, number = "OPQ888", speed = 185, model = 2014, color = "Black", safty = new List<string>{"airbags"} },
            new Car { price = 33000, number = "ZXC999", speed = 250, model = 2023, color = "White", safty = new List<string>{"airbags", "abs", "EBD", "lane assist"} },
            new Car { price = 14500, number = "BNM101", speed = 175, model = 2013, color = "Silver", safty = new List<string>{"abs"} },
            new Car { price = 26000, number = "VBN202", speed = 210, model = 2019, color = "Green", safty = new List<string>{"airbags", "traction"} },
            new Car { price = 31000, number = "ASD303", speed = 240, model = 2021, color = "Gray", safty = new List<string>{"airbags", "EBD"} },
            new Car { price = 28500, number = "FGH404", speed = 225, model = 2020, color = "Yellow", safty = new List<string>{"airbags", "abs", "traction"} },
            new Car { price = 16000, number = "JKL505", speed = 180, model = 2015, color = "Blue", safty = new List<string>{"airbags"} },
            new Car { price = 29500, number = "QAZ606", speed = 235, model = 2022, color = "Black", safty = new List<string>{"airbags", "abs", "EBD"} },
            new Car { price = 17500, number = "WSX707", speed = 190, model = 2016, color = "White", safty = new List<string>{"abs"} },
            new Car { price = 34000, number = "EDC808", speed = 245, model = 2023, color = "Red", safty = new List<string>{"airbags", "abs", "lane assist"} }

        };
            List<Car> cars2 = new List<Car>
        {
            new Car { price = 15000, number = "ABC123", speed = 180, model = 2015, color = "Red", safty = new List<string>{"airbags", "abs", "EBD" ,"traction"} },
            new Car { price = 20000, number = "XYZ456", speed = 200, model = 2018, color = "Blue", safty = new List<string>{"airbags", "abs"} },
            new Car { price = 30000, number = "JKL789", speed = 220, model = 2020, color = "Black", safty = new List<string>{"airbags", "abs", "EBD"} },
            new Car { price = 25000, number = "QWE111", speed = 190, model = 2017, color = "White", safty = new List<string>{"airbags"} },
            new Car { price = 18000, number = "RTY222", speed = 170, model = 2016, color = "Silver", safty = new List<string>{"abs"} },
            new Car { price = 22000, number = "UIO333", speed = 210, model = 2019, color = "Green", safty = new List<string>{"airbags", "traction"} },
            new Car { price = 28000, number = "PAS444", speed = 230, model = 2021, color = "Gray", safty = new List<string>{"airbags", "abs", "lane assist"} },
            new Car { price = 35000, number = "DFG555", speed = 240, model = 2022, color = "Yellow", safty = new List<string>{"airbags", "abs", "EBD", "ESP"} },
            new Car { price = 12000, number = "HJK666", speed = 160, model = 2012, color = "Blue", safty = new List<string>{"none"} },
            new Car { price = 27000, number = "LMN777", speed = 220, model = 2020, color = "Red", safty = new List<string>{"airbags", "abs", "traction"} },
            new Car { price = 19500, number = "OPQ888", speed = 185, model = 2014, color = "Black", safty = new List<string>{"airbags"} },
            new Car { price = 33000, number = "ZXC999", speed = 250, model = 2023, color = "White", safty = new List<string>{"airbags", "abs", "EBD", "lane assist"} },
            new Car { price = 14500, number = "BNM101", speed = 175, model = 2013, color = "Silver", safty = new List<string>{"abs"} },
            new Car { price = 26000, number = "VBN202", speed = 210, model = 2019, color = "Green", safty = new List<string>{"airbags", "traction"} },
            new Car { price = 31000, number = "ASD303", speed = 240, model = 2021, color = "Gray", safty = new List<string>{"airbags", "EBD"} },
            new Car { price = 28500, number = "FGH404", speed = 225, model = 2020, color = "Yellow", safty = new List<string>{"airbags", "abs", "traction"} },
            new Car { price = 16000, number = "JKL505", speed = 180, model = 2015, color = "Blue", safty = new List<string>{"airbags"} },
            new Car { price = 29500, number = "QAZ606", speed = 235, model = 2022, color = "Black", safty = new List<string>{"airbags", "abs", "EBD"} },
            new Car { price = 17500, number = "WSX707", speed = 190, model = 2016, color = "White", safty = new List<string>{"abs"} },
            new Car { price = 34000, number = "EDC808", speed = 245, model = 2023, color = "Red", safty = new List<string>{"airbags", "abs", "lane assist"} }

        };
            List<Car> cars3 = new List<Car>
        {
            new Car { price = 15000, number = "ABC123", speed = 180, model = 2015, color = "Red", safty = new List<string>{"airbags", "abs", "EBD" ,"traction"} },
            new Car { price = 20000, number = "XYZ456", speed = 200, model = 2018, color = "Blue", safty = new List<string>{"airbags", "abs"} },
            new Car { price = 30000, number = "JKL789", speed = 220, model = 2020, color = "Black", safty = new List<string>{"airbags", "abs", "EBD"} },
            new Car { price = 25000, number = "QWE111", speed = 190, model = 2017, color = "White", safty = new List<string>{"airbags"} },
            new Car { price = 18000, number = "RTY222", speed = 170, model = 2016, color = "Silver", safty = new List<string>{"abs"} },
            new Car { price = 22000, number = "UIO333", speed = 210, model = 2019, color = "Green", safty = new List<string>{"airbags", "traction"} },
            new Car { price = 28000, number = "PAS444", speed = 230, model = 2021, color = "Gray", safty = new List<string>{"airbags", "abs", "lane assist"} },
            new Car { price = 35000, number = "DFG555", speed = 240, model = 2022, color = "Yellow", safty = new List<string>{"airbags", "abs", "EBD", "ESP"} },
            new Car { price = 12000, number = "HJK666", speed = 160, model = 2012, color = "Blue", safty = new List<string>{"none"} },
            new Car { price = 27000, number = "LMN777", speed = 220, model = 2020, color = "Red", safty = new List<string>{"airbags", "abs", "traction"} },
            new Car { price = 19500, number = "OPQ888", speed = 185, model = 2014, color = "Black", safty = new List<string>{"airbags"} },
            new Car { price = 33000, number = "ZXC999", speed = 250, model = 2023, color = "White", safty = new List<string>{"airbags", "abs", "EBD", "lane assist"} },
            new Car { price = 14500, number = "BNM101", speed = 175, model = 2013, color = "Silver", safty = new List<string>{"abs"} },
            new Car { price = 26000, number = "VBN202", speed = 210, model = 2019, color = "Green", safty = new List<string>{"airbags", "traction"} },
            new Car { price = 31000, number = "ASD303", speed = 240, model = 2021, color = "Gray", safty = new List<string>{"airbags", "EBD"} },
            new Car { price = 28500, number = "FGH404", speed = 225, model = 2020, color = "Yellow", safty = new List<string>{"airbags", "abs", "traction"} },
            new Car { price = 16000, number = "JKL505", speed = 180, model = 2015, color = "Blue", safty = new List<string>{"airbags"} },
            new Car { price = 29500, number = "QAZ606", speed = 235, model = 2022, color = "Black", safty = new List<string>{"airbags", "abs", "EBD"} },
            new Car { price = 17500, number = "WSX707", speed = 190, model = 2016, color = "White", safty = new List<string>{"abs"} },
            new Car { price = 34000, number = "EDC808", speed = 245, model = 2023, color = "Red", safty = new List<string>{"airbags", "abs", "lane assist"} }

        };

            #region where
            //var result = cars.Where(c => c.price > 20000 && c.model > 2018);
            //foreach (var car in result)
            //{
            //    Console.WriteLine($"number : {car.number} price : {car.price} model : {car.model}");
            //}
            #endregion
            #region first & firstOrDefault 
            //// first is selecting the first element in the list or select the first elemetn that meet the condition

            //var result = cars.First();
            //Console.WriteLine($"number :{result.number}--- price :{result.price} ");

            //var result2 = cars.First(c => c.number == "yousef");
            //Console.WriteLine($"number :{result2.number}--- price :{result2.price} ");

            //// if there is no values in the list it will returns the default value or the value u want.

            //List<Car> novalue = new List<Car>();
            //var defaultValue = new Car { price = 0, number = "no number", color = "null", model = 0000, safty = new List<string>() };
            //var result3 = novalue.FirstOrDefault(defaultValue);
            //Console.WriteLine($"number :{result3.number} --- price :{result3.price} ");

            //var result4 = novalue.FirstOrDefault(c=> c.color =="red" , defaultValue);
            //Console.WriteLine($"number :{result4.number} --- price :{result4.price} ");

            #endregion
            #region last & lastOrDefault
            // last() → returns the last element in the list or last that matches condition
            // if list is empty, throws exception
            // lastOrDefault() → returns default value if not found

            //var lastCar = cars.Last();
            //Console.WriteLine($"Last Car -> number: {lastCar.number}, model: {lastCar.model}");

            //var lastRedCar = cars.Last(c => c.color == "Red");
            //Console.WriteLine($"Last Red Car -> number: {lastRedCar.number}, color: {lastRedCar.color}");

            //// Example of lastOrDefault()
            //List<Car> emptyCars = new List<Car>();
            //var defaultCar = new Car { number = "No car", price = 0 };
            //var result = emptyCars.LastOrDefault(defaultCar);
            //Console.WriteLine($"Default returned -> number: {result.number}, price: {result.price}");
            #endregion
            #region single & singleOrDefault
            // single() → expects exactly ONE matching element
            // throws error if zero or more than one match
            // singleOrDefault() → returns default if not found

            //var uniqueCar = cars.Single(c => c.number == "yousef");
            //Console.WriteLine($"Unique Car -> number: {uniqueCar.number}, price: {uniqueCar.price}");

            //// singleOrDefault() → safe version
            //var missingCar = cars.SingleOrDefault(c => c.number == "not_exist");
            //Console.WriteLine(missingCar == null ? "No car found" : missingCar.number);
            #endregion
            #region orderBy & orderByDescending
            // orderBy() → sorts ascending
            // orderByDescending() → sorts descending

            //var orderedByPrice = cars.OrderBy(c => c.price);
            //Console.WriteLine("Cars ordered by price (ascending):");
            //foreach (var c in orderedByPrice.Take(3))
            //    Console.WriteLine($"{c.number} -> {c.price}");

            //var orderedByModelDesc = cars.OrderByDescending(c => c.model);
            //Console.WriteLine("Cars ordered by model (descending):");
            //foreach (var c in orderedByModelDesc.Take(3))
            //    Console.WriteLine($"{c.number} -> {c.model}");
            #endregion
            #region thenBy & thenByDescending
            // thenBy() → used for secondary sorting (after orderBy)
            // thenByDescending() → secondary sorting descending

            //var orderedCars = cars
            //    .OrderBy(c => c.color)
            //    .ThenByDescending(c => c.price);

            //Console.WriteLine("Cars ordered by color then price descending:");
            //foreach (var c in orderedCars.Take(5))
            //    Console.WriteLine($"{c.color} -> {c.price}");
            #endregion
            #region any
            // any() → checks if any element matches a condition
            // returns true/false

            //bool hasRedCar = cars.Any(c => c.color == "Red");
            //Console.WriteLine($"Has red car? {hasRedCar}");

            //bool hasVeryFastCar = cars.Any(c => c.speed > 300);
            //Console.WriteLine($"Has car faster than 300 km/h? {hasVeryFastCar}");

            //bool hasCars = cars.Any();
            //Console.WriteLine($"List not empty? {hasCars}");
            #endregion
            #region all
            // all() → checks if *every* element matches a condition
            // returns true only if all elements meet it

            //bool allHaveAirbags = cars.All(c => c.safty.Contains("airbags"));
            //Console.WriteLine($"All cars have airbags? {allHaveAirbags}");

            //bool allAbove2010 = cars.All(c => c.model > 2010);
            //Console.WriteLine($"All cars are newer than 2010? {allAbove2010}");
            #endregion
            #region append
            // append() → adds an element at the *end* of the sequence (without changing original list)

            //var newCar = new Car { number = "NEW999", price = 25000, model = 2024, color = "Purple", safty = new List<string> { "airbags" } };
            //var carsWithNew = cars.Append(newCar);

            //Console.WriteLine("Last car after append:");
            //Console.WriteLine(carsWithNew.Last().number);  // NEW999

            //// note: original 'cars' list remains unchanged
            //Console.WriteLine($"Original list count: {cars.Count}");
            //Console.WriteLine($"New list count after append: {carsWithNew.Count()}");
            #endregion
            #region count & countBy
            // count() → returns number of elements in the list
            // can also use condition inside count()

            //int totalCars = cars.Count();
            //Console.WriteLine($"Total cars: {totalCars}");

            //int redCarsCount = cars.Count(c => c.color == "Red");
            //Console.WriteLine($"Red cars count: {redCarsCount}");


            // count how many cars per color
            // it is like a compination of group by and count

            //var countByColor = cars.CountBy(c => $"{c.model} -*- {c.color}");

            //Console.WriteLine("Count by color:");
            //foreach (var item in countByColor)
            //    Console.WriteLine($"{item.Key} -> {item.Value}");
            #endregion
            #region sum
            // sum() → adds up all numeric values from a property

            //double totalPrice = cars.Sum(c => c.price);
            //Console.WriteLine($"Total sum of all car prices: {totalPrice}");

            //int totalSpeed = cars.Sum(c => c.speed);
            //Console.WriteLine($"Total of all car speeds: {totalSpeed}");
            #endregion
            #region average
            // average() → calculates the mean value of a numeric property

            //double avgPrice = cars.Average(c => c.price);
            //Console.WriteLine($"Average car price: {avgPrice}");

            //double avgSpeed = cars.Average(c => c.speed);
            //Console.WriteLine($"Average speed: {avgSpeed}");
            #endregion
            #region max & maxBy
            // max() → returns the highest numeric value
            // maxBy() → returns the full object that has the highest value

            //int maxSpeed = cars.Max(c => c.speed);
            //Console.WriteLine($"Maximum speed: {maxSpeed}");

            //var fastestCar = cars.MaxBy(c => c.speed);
            //Console.WriteLine($"Fastest car: {fastestCar.number} -> {fastestCar.speed} km/h");
            #endregion
            #region min & minBy
            // min() → returns the smallest numeric value
            // minBy() → returns the full object with the smallest value

            //double minPrice = cars.Min(c => c.price);
            //Console.WriteLine($"Minimum price: {minPrice}");

            //var cheapestCar = cars.MinBy(c => c.price);
            //Console.WriteLine($"Cheapest car: {cheapestCar.number} -> {cheapestCar.price}");
            #endregion
            #region aggregate
            // aggregate() → performs custom accumulation logic (like reduce)
            // e.g. combine strings or calculate something manually

            //var allColors = cars
            //    .Select(c => c.color)
            //    .Distinct()
            //    .Aggregate((current, next) => current + ", " + next);
            //Console.WriteLine($"All unique colors: {allColors}");

            //double totalValue = cars
            //    .Select(c => c.price)
            //    .Aggregate(0.0,(sum, next) => sum + next);
            //Console.WriteLine($"Total price using Aggregate: {totalValue}");
            #endregion
            #region select
            // select() → projects specific properties or creates new objects

            //var carSummaries = cars.Select(c => new { c.number, c.price, c.color });
            //Console.WriteLine("Car summaries:");
            //foreach (var car in carSummaries.Take(3))
            //    Console.WriteLine($"{car.number} - {car.price} - {car.color}");

            //// select can also transform types
            //var pricesOnly = cars.Select(c => c.price);
            //Console.WriteLine($"First 3 prices: {string.Join(", ", pricesOnly.Take(3))}");
            #endregion
            #region selectMany
            // selectMany() → flattens collections inside collections
            // here we flatten all safety features from all cars into one list

            //var allSafetyFeatures = cars.SelectMany(c => c.safty).Distinct();
            //Console.WriteLine("All safety features:");
            //foreach (var s in allSafetyFeatures)
            //    Console.WriteLine(s);
            #endregion
            #region distinct & distinctBy
            // distinct() → removes duplicates from simple lists
            // distinctBy() → removes duplicates based on specific property

            //var distinctColors = cars.Select(c => c.color).Distinct();
            //Console.WriteLine("Distinct colors:");
            //foreach (var color in distinctColors)
            //    Console.WriteLine(color);

            //var distinctByModel = cars.DistinctBy(c => c.model);
            //Console.WriteLine("Distinct by model:");
            //foreach (var car in distinctByModel.Take(5))
            //    Console.WriteLine($"{car.model} - {car.number}");
            #endregion
            #region group by
            //var result  =  cars.GroupBy(c =>c.model).Select( c => new { model = c.Key, count = c.Count() , sum = c.Sum(c => c.price) , cars = c });
            //foreach (var car in result)
            //{
            //    Console.WriteLine($"model :{car.model} count : {car.count} total prices : {car.sum}");
            //    foreach (var item in car.cars)
            //    {
            //        Console.WriteLine($"    model : {item.model} price = {item.price} color : {item.color}");
            //    }
            //}
            //Console.WriteLine(result);
            //---------------------------------------------------------------
            //var result = cars.GroupBy(c => c.model, (key, cars) => new { Key = key, Value = cars.Min(c => c.speed) });
            //foreach (var item in result)
            //{   
            //    Console.WriteLine(result.Count());
            //    Console.WriteLine($"model : {item.Key} min speed : {item.Value}");
            //}
            #endregion
            #region AggregateBy 
            //var result = cars.AggregateBy(m => m.model, seed: 0.0, (total, cars) => total + cars.price);
            // foreach (var car in result)
            //{
            //    Console.WriteLine($"model :{car.model} count : {car.count} total prices : {car.sum}");
            //    foreach (var item in car.cars)
            //    {
            //        Console.WriteLine($"    model : {item.model} price = {item.price} color : {item.color}");
            //    }
            //}
            #endregion
            #region to lookup
            /*
             * the same as group by but it is faster than group by 
             * it is immidiately executed unlike group by which is lazily(refaire) executed
             * it select the data then group it locally unlike group by which group the data in the database then select it
             */
            //var result = cars.ToLookup(c => c.model, c => new { c.number, c.price });
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"model : {item.Key} count : {item.Count()}");
            //    foreach (var car in item)
            //    {
            //        Console.WriteLine($"   number : {car.number} price : {car.price}");
            //    }
            //}

            #endregion
            #region chunk 
            //var result = cars.Chunk(5);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"new chunk count: {item.Count()}");

            //    foreach (var car in item)
            //    {
            //        Console.WriteLine($"   number : {car.number} price : {car.price}");
            //    }
            //}
            #endregion
            #region take and takewhile takelast 
            //var result = cars.Take(new Range(1,20));
            //var result2 = cars.TakeLast(5);
            //var result3 = cars.TakeWhile(c => c.price > 19000); /*if the first element didn't meet the condition there won't 
            //                                                     be any element to be shown 
            //                                                    */
            //foreach (var car in result3)
            //{
            //    Console.WriteLine($"number : {car.number} price : {car.price}");
            //}
            //---------------------------------------------------------------
            //var temperatures = new[] { 25, 27, 30, 32, 29, 28, 26, 24 };
            //var result = temperatures.TakeWhile((t, i) => i == 0 || t > temperatures[i - 1]);
            //foreach (var temp in result)
            //{
            //    Console.WriteLine(temp);
            //}
            #endregion
            #region skip and skipwhile skiplast
            /*
             the same as take but it skip the elements instead of taking them
             */
            #endregion
            #region skip and take example (pagination)
            //int pageNumber = 2;
            //int pageSize = 5;
            //var result = cars
            //    .Skip(pageSize*(pageNumber-1))
            //    .Take(pageSize);
            //foreach(var car in result)
            //{
            //    Console.WriteLine($"number : {car.number} price : {car.price}");
            //}

            #endregion
            #region empty defaultifempty 
            //var emp = Enumerable.Empty<Car>();
            //var result = emp.DefaultIfEmpty(new Car
            //{
            //    number = "no car",
            //    price = 0,
            //    color = "no color",
            //    model = 0,
            //});
            //foreach (var car in result)
            //{
            //    Console.WriteLine($"number : {car.number} price : {car.price}");
            //}
            #endregion
            #region elementat elementatordefault 
            //var result = cars.ElementAtOrDefault(20); // it don't take a defualt value it just return the default value of the type
            //var result2 = cars.ElementAt(5);
            ///*
            // * the twe are the same but elementatordefault return the default value of the type if the index is out of range             
            // */

            #endregion
            #region zip
            //var result = cars.Zip(cars2, (car1, car2) => new
            //{
            //    car1.number,
            //    car2.price
            //});
            //foreach (var car in result)
            //{
            //    Console.WriteLine($"number : {car.number} price : {car.price}");
            //}
            #endregion
            #region toarray tolist todictionary
            //var result = cars.ToArray(); // convert to array
            //var result2 = cars.ToList(); // convert to list but if it is used with entity framework it will execute the query immidiately
            //var result3 = cars.ToDictionary(c => c.number, c => c.price); // convert to dictionary
            #endregion
            #region joins 

            /*
             * after .NET 10 you can do left join and right join in LINQ easily
             */
            // Students
            //var students = new List<Student>
            //{
            //    new Student { Id = 1, Name = "Ali" },
            //    new Student { Id = 2, Name = "Sara" },
            //    new Student { Id = 3, Name = "Omar" },
            //    new Student { Id = 4, Name = "Mona" } // Mona has no courses
            //};

            //// Courses
            //var courses = new List<Course>
            //{
            //    new Course { Id = 1, Title = "Math" },
            //    new Course { Id = 2, Title = "History" },
            //    new Course { Id = 3, Title = "Physics" },
            //    new Course { Id = 4, Title = "Chemistry" } // Chemistry has no students
            //};

            //// Enrollments
            //var enrollments = new List<Enrollment>
            //{
            //    new Enrollment { StudentId = 1, CourseId = 1, Grade = "A" }, // Ali - Math
            //    new Enrollment { StudentId = 1, CourseId = 2, Grade = "B" }, // Ali - History
            //    new Enrollment { StudentId = 2, CourseId = 3, Grade = "A" }, // Sara - Physics
            //    new Enrollment { StudentId = 3, CourseId = 1, Grade = "C" }  // Omar - Math
            //    // Notice: Mona has no enrollment, Chemistry has no student
            //};

            // Inner Join

            //var result = students.Join(enrollments, s => s.Id, e => e.StudentId, (s, e) => new
            //{
            //    s.Name,
            //    e.CourseId,
            //    e.Grade
            //}).Join(courses, s => s.CourseId, c => c.Id, (s, c) => new
            //{
            //    s.Name,
            //    c.Title,
            //    s.Grade
            //});

            //var result2 = students.GroupJoin(enrollments, s => s.Id, e => e.StudentId, (s, e) => new
            //{
            //    s.Name,
            //    Enrollments = e 
            //});


            // left join before .NET 10


            //var leftJoinQuery2 = students
            //.GroupJoin(
            //    enrollments,
            //    s => s.Id,
            //    e => e.StudentId,
            //    (s, e) => new { Student = s, Enrollments = e }
            //).SelectMany(s => s.Enrollments.DefaultIfEmpty(),(s, e) => 
            //new{
            //    Student = s.Student.Name,
            //    e?.Grade
            //});
            ////foreach (var item in result)
            ////{
            ////    Console.WriteLine($"Name : {item.Name} Course : {item.Title} Grade : {item.Grade}");
            ////}
            //foreach (var item in leftJoinQuery2)
            //{
            //    Console.WriteLine($"Name : {item.Student} , grad :{item.Grade}");

            //}
            //var result2 = from s in students
            //              join e in enrollments on s.Id equals e.StudentId
            //              into se
            //              select new
            //              {
            //                  s.Name,
            //                  enrollments = se
            //              };

            // right join in DOTNET 10 
            // and the left join in dotnet 10 is the same as the right join just you have to change the place of the collections

            //var rightJoinQuery = enrollments.RightJoin(
            //    students,
            //    e => e.StudentId,
            //    s => s.Id,
            //    (e, s) => new { grade = e?.Grade, student = s.Name }
            //);
            //foreach(var item in rightJoinQuery)
            //{
            //    Console.WriteLine($"Name : {item.student} , grad :{item.grade}");
            //}

            #endregion
            #region contains 
            //var isExist = cars.Contains(new Car { price = 15000, number = "ABC123", speed = 180, model = 2015, color = "Red", safty = new List<string> { "airbags", "abs", "EBD", "traction" } });
            //Console.WriteLine(isExist);
            #endregion
            #region intersect intersectby 

            // intersect return the common elements between two collections
            //var intersectResult = cars.Intersect(cars2);
            ///* 
            // * car class must implement IEquatable and override GetHashCode and Equals methods
            // */
            //foreach (var car in intersectResult)    
            //{
            //    Console.WriteLine($"number : {car.number} price : {car.price}");
            //}
            //---------------------------------------------------------------

            // intersectby return the common elements between two collections based on a key selector
            //var intersectByResult = cars.IntersectBy(cars2.Select(c=> c.number), c=>c.number);

            //Console.WriteLine(intersectByResult.Count());
            ///*
            // * intersectBy doesn't require the class to implement IEquatable or override GetHashCode and Equals methods
            // */
            //foreach (var item in intersectByResult)
            //{
            //    Console.WriteLine($" number :{item.number} ** price :{item.price} ** color :{item.color} ");
            //}
            #endregion
            #region sequenceequal

            ///*
            //    sequenceequal compare two collections and return true if they are equal and false if they are not
            //    the two collections must have the same number of elements and the elements must be in the same order
            //    car class must implement IEquatable and override GetHashCode and Equals methods
            //*/
            //var isEqual = cars.SequenceEqual(cars2);
            //Console.WriteLine(isEqual);
            #endregion
            #region except exceptby
            //var exceptResult = cars.Except(cars2);
            ///*
            // * except return the elements that are in the first collection but not in the second collection
            // * car class must implement IEquatable and override GetHashCode and Equals methods
            // */
            //foreach (var car in exceptResult)
            //{
            //    Console.WriteLine($"number : {car.number} price : {car.price}");
            //}

            ////---------------------------------------------------------------

            //var exceptByResult = cars.ExceptBy(cars2.Select(c => new {c.number , c.price}), c => new
            //{
            //    c.number,
            //    c.price
            //});
            ///*
            // * exceptBy return the elements that are in the first collection but not in the second collection based on a key selector
            // * exceptBy doesn't require the class to implement IEquatable or override GetHashCode and Equals methods
            // */
            //foreach (var item in exceptByResult)
            //{
            //                   Console.WriteLine($" number :{item.number} ** price :{item.price} ** color :{item.color} ");
            //}
            #endregion
            #region range , repeat

            //var range = Enumerable.Range(1, 10); // generate a sequence of integers from 1 to 10
            //foreach (var number in range)
            //{
            //    Console.WriteLine(number);
            //}

            ////---------------------------------------------------------------

            //var repeat = Enumerable.Repeat("Hello", 5); // generate a sequence of 5 "Hello" strings
            //var repeat2 = Enumerable.Repeat(new Car { number = "ABC123", price = 15000 }, 3); // generate a sequence of 3 Car objects

            //foreach (var str in repeat)
            //{
            //    Console.WriteLine(str);
            //}

            //foreach (var car in repeat2)
            //    Console.WriteLine($"{car.number} --- {car.price}");
            #endregion
            #region reverse , shuffle
            //var reverse = cars.Reverse<Car>(); // reverse the order of the elements in the collection
            //foreach (var car in reverse)
            //    Console.WriteLine($"{car.number} --- {car.price}");

            //int[] numbers = { 1, 2, 3, 4, 5 };
            //var result = numbers.Reverse(); // reverse the order of the elements in the collection
            //foreach (var number in result)
            //    Console.WriteLine(number);
            ////---------------------------------------------------------------

            //in DOTNET 10
            //var shuffle = cars.Shuffle(); // shuffle the elements in the collection randomly
            //foreach (var car in shuffle)
            //    Console.WriteLine($"{car.number} --- {car.price}");

            // before DOTNET 10
            //var shuffle2 = cars.OrderBy(c => Guid.NewGuid()); // shuffle the elements in the collection randomly

            #endregion




        }

    }
}