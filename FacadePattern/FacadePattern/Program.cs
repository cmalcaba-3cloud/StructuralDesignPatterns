using FacadePattern.Facade;
using FacadePattern.Subsystems;

Console.WriteLine("== Facade Pattern: Home Theater ==\n");

// Create the subsystems
var amp = new Amplifier();
var dvd = new DVDPlayer();
var projector = new Projector();
var lights = new Lights();

// Create the facade
var homeTheater = new HomeTheaterFacade(amp, dvd, projector, lights);

// Use the simple interface
homeTheater.WatchMovie("The Matrix");

// Simulate watching the movie
Console.WriteLine("... watching the movie ...\n");

// End the movie with one simple call
homeTheater.EndMovie();

Console.WriteLine("-- Facade simplifies complex subsystem interactions! --");
