using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json;

using MovieManager;

// Starts the program: creates the layers and connects them.
string filePath = Path.Combine(AppContext.BaseDirectory, "movies.json");

var repository = new MovieRepository(filePath);
var service = new MovieService(repository);
var ui = new ConsoleUI(service);

ui.Run();