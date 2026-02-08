using CompositePattern.FileSystem;
using Directory = CompositePattern.FileSystem.Directory;
using File = CompositePattern.FileSystem.File;

Console.WriteLine("== Composite Pattern: File System ==\n");

// Create root directory
var root = new Directory("root");

// Create subdirectories
var documents = new Directory("documents");
var pictures = new Directory("pictures");
var music = new Directory("music");

// Create files
var resume = new File("resume.pdf", 250);
var photo1 = new File("vacation.jpg", 1200);
var photo2 = new File("family.jpg", 980);
var song = new File("favorite.mp3", 4500);

// Build the tree
documents.Add(resume);
pictures.Add(photo1);
pictures.Add(photo2);
music.Add(song);

root.Add(documents);
root.Add(pictures);
root.Add(music);
root.Add(new File("readme.txt", 5));

// Display the entire structure
Console.WriteLine("File system structure:");
root.Display();

Console.WriteLine($"\n-- Total size of root: {root.GetSize()} KB --");
Console.WriteLine($"-- Total size of pictures: {pictures.GetSize()} KB --");
