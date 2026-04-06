// Required namespaces for Razor Pages, HTML helpers, SQLite data access, and collections
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;

/// <summary>
/// Page model for the Ugliest Dogs Razor Page.
/// Handles loading the dog dropdown list and displaying details for a selected dog.
/// </summary>
public class UgliestDogsModel : PageModel
{
    // List of dogs formatted as SelectListItems to populate the dropdown on the page
    public List<SelectListItem> DogList { get; set; }

    // Holds the full dog record when the user selects one from the dropdown
    public Dog SelectedDog { get; set; }

    /// <summary>
    /// GET handler — called when the page first loads.
    /// Populates the dropdown list with all dogs from the database.
    /// </summary>
    public void OnGet()
    {
        LoadDogList();
    }

    /// <summary>
    /// POST handler — called when the form is submitted (a dog is selected).
    /// Reloads the dropdown and retrieves the selected dog's full details.
    /// </summary>
    /// <param name="selectedDog">The Id of the dog chosen from the dropdown, passed as a string.</param>
    public void OnPost(string selectedDog)
    {
        // Reload the dropdown so it persists after the form post
        LoadDogList();

        // Only fetch dog details if a valid selection was made (not the placeholder option)
        if (!string.IsNullOrEmpty(selectedDog))
        {
            // Parse the string Id to an integer and retrieve the matching dog record
            SelectedDog = GetDogById(int.Parse(selectedDog));
        }
    }

    /// <summary>
    /// Queries the database for all dog Ids and Names,
    /// then builds the SelectListItem collection for the dropdown.
    /// </summary>
    private void LoadDogList()
    {
        // Initialize an empty list to hold the dropdown items
        DogList = new List<SelectListItem>();

        // Open a connection to the SQLite database file
        using (var connection = new SqliteConnection("Data Source=UgliestDogs.db"))
        {
            connection.Open();

            // Create a command to select only the Id and Name columns (all we need for the dropdown)
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name FROM Dogs";

            // Execute the query and iterate through each row in the result set
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    // Map each row to a SelectListItem where Value is the Id and Text is the Name
                    DogList.Add(new SelectListItem
                    {
                        Value = reader.GetInt32(0).ToString(), // Column 0: Id (converted to string for the form value)
                        Text = reader.GetString(1)             // Column 1: Name (displayed in the dropdown)
                    });
                }
            }
        } // Connection is automatically closed and disposed here by the using block
    }

    /// <summary>
    /// Retrieves a single dog record from the database by its primary key.
    /// </summary>
    /// <param name="id">The primary key Id of the dog to look up.</param>
    /// <returns>A Dog object with all properties populated, or null if not found.</returns>
    private Dog GetDogById(int id)
    {
        // Open a new connection for this query
        using (var connection = new SqliteConnection("Data Source=UgliestDogs.db"))
        {
            connection.Open();

            // Build a parameterized query to prevent SQL injection
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Dogs WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", id); // Bind the id value safely to the @Id parameter

            // Execute and read the single matching row
            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    // Map all columns from the row to a new Dog object
                    return new Dog
                    {
                        Id = reader.GetInt32(0),            // Column 0: Primary key
                        Name = reader.GetString(1),         // Column 1: Dog's name
                        Breed = reader.GetString(2),        // Column 2: Dog's breed
                        Year = reader.GetInt32(3),          // Column 3: Contest winning year
                        ImageFileName = reader.GetString(4) // Column 4: Filename for the dog's photo
                    };
                }
            }
        }

        // Return null if no dog matched the given Id
        return null;
    }
}

/// <summary>
/// Data model representing a single dog entry from the Dogs database table.
/// Each property maps to a column in the table.
/// </summary>
public class Dog
{
    public int Id { get; set; }              // Primary key identifier
    public string Name { get; set; }         // Dog's name
    public string Breed { get; set; }        // Dog's breed
    public int Year { get; set; }            // Year the dog won the contest
    public string ImageFileName { get; set; } // Filename of the dog's image stored in the images folder
}