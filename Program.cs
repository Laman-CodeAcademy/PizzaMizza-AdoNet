using Microsoft.Data.SqlClient;
using System.Data;

namespace AdoNetProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SqlConnection connection = new SqlConnection(
                "Server=DESKTOP-6RSN6F9;Database=PizzaMizzaDB;Trusted_Connection=True; TrustServerCertificate=True;"
            );

            connection.Open();

            Console.WriteLine("WELCOME TO PIZZAMIZZA!");
        start:
            Console.Clear();
            Console.WriteLine("1.Show All Pizzas");
            Console.WriteLine("2.Add Pizza");
            Console.WriteLine("3.Delete Pizza");
            Console.WriteLine("4.Update Pizza");
            Console.WriteLine("5.Exit");
            Console.Write("Select an option: ");
            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Console.Clear();
                    GetAllPizzas(connection);
                    Console.WriteLine();
                    Console.WriteLine("Press any key to return to main menu...");
                    Console.ReadKey();
                    goto start;

                case "2":
                    Console.Clear();
                    AddPizza(connection);
                    Console.WriteLine();
                    Console.WriteLine("Press any key to return to main menu...");
                    Console.ReadKey();
                    goto start;

                case "3":
                    Console.Clear();
                    GetAllPizzas(connection);
                    Console.WriteLine();
                    DeletePizza(connection);
                    Console.WriteLine();
                    Console.WriteLine("Press any key to return to main menu...");
                    Console.ReadKey();
                    goto start;

                case "4":
                    Console.Clear();
                    GetAllPizzas(connection);
                    Console.WriteLine();
                    UpdatePizza(connection);
                    Console.WriteLine();
                    Console.WriteLine("Press any key to return to main menu...");
                    Console.ReadKey();
                    goto start;

                case "5":
                    Console.WriteLine("Exiting the application. Goodbye!");
                    return;

                default:
                    goto start;
            }
        }

        private static void UpdatePizza(SqlConnection connection)
        {
        update_id:
            Console.Write("Enter the pizza id you want to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
            {
                Console.WriteLine("Please enter a positive Id.");
                goto update_id;
            }

        update_name:
            Console.Write("Enter the new name: ");
            string newName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newName))
            {
                Console.WriteLine("Pizza name cannot be empty.");
                goto update_name;
            }

        update_price:
            Console.Write("Enter the new price: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal newPrice) || newPrice <= 0)
            {
                Console.WriteLine("Please enter a positive price.");
                goto update_price;
            }

        update_ingridients:
            Console.Write("Enter new number of ingridients: ");
            if (!int.TryParse(Console.ReadLine(), out int newIngridients) || newIngridients <= 0)
            {
                Console.WriteLine("Please enter a positive number.");
                goto update_ingridients;
            }

            SqlCommand updateCommand = new SqlCommand(
                "UPDATE Pizzas SET Name = @name, Price = @price, ingridients = @ingridients WHERE Id = @id",
                connection
            );

            updateCommand.Parameters.AddWithValue("@name", newName);
            updateCommand.Parameters.AddWithValue("@price", newPrice);
            updateCommand.Parameters.AddWithValue("@ingridients", newIngridients);
            updateCommand.Parameters.AddWithValue("@id", id);

            int affected = updateCommand.ExecuteNonQuery();
            Console.WriteLine(affected == 0 ? "Pizza not found." : "Pizza updated successfully!");
        }

        private static void DeletePizza(SqlConnection connection)
        {
        delete:
            Console.Write("Enter the Id you want to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
            {
                Console.WriteLine("Please enter a valid positive Id.");
                goto delete;
            }

            SqlCommand deleteCommand = new SqlCommand(
                "DELETE FROM Pizzas WHERE Id = @id",
                connection
            );

            deleteCommand.Parameters.AddWithValue("@id", id);
            int affected = deleteCommand.ExecuteNonQuery();

            Console.WriteLine(
                affected == 0 ? "Pizza not found." : "Pizza deleted successfully!"
            );
        }

        private static void AddPizza(SqlConnection connection)
        {
        name:
            Console.Write("Enter the name of pizza: ");
            var name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Pizza name cannot be empty.");
                goto name;
            }

        price:
            Console.Write("Enter the price of pizza: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
            {
                Console.WriteLine("Please enter a positive price.");
                goto price;
            }

        ingridients:
            Console.Write("Enter the number of ingridients: ");
            if (!int.TryParse(Console.ReadLine(), out int ingridients) || ingridients <= 0)
            {
                Console.WriteLine("Please enter a positive number.");
                goto ingridients;
            }

            SqlCommand insertCommand = new SqlCommand(
                "INSERT INTO Pizzas (Name, Price, ingridients) VALUES (@name, @price, @ingridients)",
                connection
            );

            insertCommand.Parameters.AddWithValue("@name", name);
            insertCommand.Parameters.AddWithValue("@price", price);
            insertCommand.Parameters.AddWithValue("@ingridients", ingridients);

            insertCommand.ExecuteNonQuery();
            Console.WriteLine("Pizza added successfully!");
        }

        private static void GetAllPizzas(SqlConnection connection)
        {
            SqlCommand GetAllCommand = new SqlCommand("SELECT * FROM Pizzas", connection);
            SqlDataAdapter GetAllAdapter = new SqlDataAdapter(GetAllCommand);
            DataSet GetAllDataSet = new();

            GetAllAdapter.Fill(GetAllDataSet);

            if (GetAllDataSet.Tables[0].Rows.Count == 0)
            {
                Console.WriteLine("No pizzas found.");
                return;
            }

            foreach (DataRow row in GetAllDataSet.Tables[0].Rows)
            {
                Console.WriteLine(
                    $"{row["Id"]}. {row["Name"]}    Price:{row["Price"]}$    Ingridients: {row["ingridients"]}"
                );
            }
        }
    }
}
