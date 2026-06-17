namespace MovieTracker
{
    class Movie
    {
        public string Title { get; set; }
        public string Director { get; set; }
        public string Genre { get; set; }
        public bool IsWatched { get; set; }
        public int? Rating { get; set; }

        public string ToCsvLine()
        {
            return $"{Title}, {Director}, {Genre}, {IsWatched}, {Rating}";
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Movie> movies = new List<Movie>();

            //Loading
            if (File.Exists("MovieTracker.csv"))
            {
                string[] lines = File.ReadAllLines("MovieTracker.csv");
                for (int i = 1; i < lines.Length; i++)  // start at 1, not 0
                {
                    string[] parts = lines[i].Split(',');
                    Movie movie = new Movie();
                    movie.Title = parts[0].Trim();
                    movie.Director = parts[1].Trim();
                    movie.Genre = parts[2].Trim();
                    movie.IsWatched = parts[3].Trim() == "True";
                    movie.Rating = int.TryParse(parts[4].Trim(), out int parsedRating) ? parsedRating : null;
                    movies.Add(movie);
                }
                Console.WriteLine($"Loaded {movies.Count} Movies From Your Collection.");   
            }

            bool running = true;
            while(running)
            {
                //Menu Text
                Console.WriteLine("Welcome to the Movie Tracker!");
                Console.WriteLine("1. Add a new movie");
                Console.WriteLine("2. View movie library");
                Console.WriteLine("3. Search for a movie");
                Console.WriteLine("4. Delete a movie");
                Console.WriteLine("5. Exit");
                Console.WriteLine("6. Sort Library"); 
                Console.WriteLine("7. Highest Rated Movies");
                Console.WriteLine("Enter a Number");
                string choice = Console.ReadLine();

                //Menu Operations
                switch (choice)
                {
                    //Add a new movie
                    case "1":
                        //Data Entry
                        bool addMore = true;
                        while (addMore)
                        {
                            int? rating = null;

                            //User Inputs
                            Console.Write("Enter Movie Title: ");
                            string title = Console.ReadLine();

                            Console.Write("Enter Full Director Name: ");
                            string director = Console.ReadLine();

                            Console.Write("Enter Movie Genre: ");
                            string genre = Console.ReadLine();

                            Console.Write("Have You Seen This Movie?(Y/N): ");
                            string input = Console.ReadLine();
                            bool seenMovie = input.ToUpper() == "Y";
            
                            if(seenMovie)
                            {
                                int parsedRating;
                                Console.Write("What Would You Rate It?(1-10): ");
                                while(!int.TryParse(Console.ReadLine(), out parsedRating) || parsedRating < 1 || parsedRating > 10)
                                {
                                    Console.Write("Invalid input. Enter Again(1-10): ");
                                }
                                rating = parsedRating;
                            }
                            
                            Movie newMovie = new Movie();
                            newMovie.Title = title;
                            newMovie.Director = director;
                            newMovie.Genre = genre;
                            newMovie.IsWatched = seenMovie;
                            newMovie.Rating = rating;
                            movies.Add(newMovie);
                            Console.WriteLine("Movie Added!");

                            Console.Write("Add Another Movie?(Y/N): ");
                            string another = Console.ReadLine();
                            addMore = another.ToUpper() == "Y";
                        }
                            break;

                    //View Library
                    case "2":
                        Console.WriteLine("{###}-|.MOVIE-COLLECTION.|-{###}");

                        foreach(Movie movie in movies)
                        {
                            Console.WriteLine("<^>.<^>.<^>.<^>.<^>.<^>.<^>.<^>");
                            Console.WriteLine($"{movie.Title} - {movie.Genre}");
                            Console.WriteLine($"Director: {movie.Director}");
                            if (movie.IsWatched)
                            {
                                Console.WriteLine($"Watched! Rating: {movie.Rating}/10");
                            }
                            else
                            {
                                Console.WriteLine("Not Watched Yet");
                            }
                            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                        }
                        break;

                    //Search
                    case "3":
                        Console.WriteLine("Enter a Title or Director to Search: ");
                        string searchTerm = Console.ReadLine();

                        foreach(Movie movie in movies)
                        {
                            if (movie.Title.ToLower().Contains(searchTerm.ToLower()) || movie.Director.ToLower().Contains(searchTerm.ToLower()))
                            {
                                Console.WriteLine("<^>.<^>.<^>.<^>.<^>.<^>.<^>.<^>");
                            Console.WriteLine($"{movie.Title} - {movie.Genre}");
                            Console.WriteLine($"Director: {movie.Director}");
                            if (movie.IsWatched)
                            {
                                Console.WriteLine($"Watched! Rating: {movie.Rating}/10");
                            }
                            else
                            {
                                Console.WriteLine("Not Watched Yet");
                            }
                            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                            }
                        }
                        break;

                    //Delete a Movie
                    case "4":
                        Console.WriteLine("{###}-|.MOVIE-COLLECTION.|-{###}");
                        for(int i = 0; i < movies.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {movies[i].Title}");
                        }

                        Console.WriteLine("Enter the Number of the Movie to Delete: ");
                        int deleteIndex;
                        while(!int.TryParse(Console.ReadLine(), out deleteIndex) || deleteIndex < 1 || deleteIndex > movies.Count)
                        {
                            Console.Write("Invalid input. Enter a valid number: ");
                        }
                        movies.RemoveAt(deleteIndex - 1);
                        Console.WriteLine("Movie Deleted!");

                        break;

                    //Exit
                    case "5":
                        running = false;
                        break;

                    //Sorting Library
                    case "6":
                        Console.WriteLine("Sort by:");
                        Console.WriteLine("1. Title (A-Z)");
                        Console.WriteLine("2. Rating (High to Low)");
                        Console.WriteLine("3. Genre (A-Z)");
                        Console.WriteLine("Enter a Number");
                        string sortNum = Console.ReadLine();

                        switch(sortNum)
                        {
                            case "1":
                                movies = movies.OrderBy(m => m.Title).ToList();
                                break;
                            case "2":
                                movies = movies.OrderByDescending(m => m.Rating).ToList();
                                break;
                            case "3":
                                movies = movies.OrderBy(m => m.Genre).ToList();
                                break;
                            default:
                                Console.WriteLine("Invalid Option.");
                                break;
                        }
                        break;

                    //View Top Ranked
                    case "7":
                        Console.WriteLine("{###}-|.TOP-RATED-MOVIES.|-{###}");
                        movies = movies.OrderByDescending(m => m.Rating).ToList();
                        var topRated = movies.Where(m => m.Rating >= 8).ToList();

                        foreach (Movie movie in topRated)
                        {
                            Console.WriteLine($"{movie.Title} - {movie.Genre}");
                            Console.WriteLine($"Rating: {movie.Rating}/10");
                            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid Option.");
                        break;

                }
            }

            //Saving
            List<string> outputLines = new List<string> { "Title, Director, Genre, Watched, Rating" };
            outputLines.AddRange(movies.Select(m => m.ToCsvLine()));
            File.WriteAllLines("MovieTracker.csv", outputLines);
            Console.WriteLine("Movies Saved!");
        }
    }
}