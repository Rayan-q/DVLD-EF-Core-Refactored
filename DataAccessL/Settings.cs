using DataAccessL.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLSettings
{
    public class Settings
    {
        public class DescribeAttribute : Attribute
        {
            public string Description { get; set; }
            public DescribeAttribute(string description)
            {
                this.Description = description;
            }
        }


        public static string ConnectionString = "Server=.;Database=DVLD;User Id=sa;TrustServerCertificate=True;Password=SQL&Course.2288";

        // Maps sqlReader to the passed object
        public static T ModelMapper<T>(SqlDataReader reader, T obj)
        {
            Type modelTyp = typeof(T);

            for (int i = 0; i < reader.FieldCount; i++)
            {
                string columnName = reader.GetName(i);
                PropertyInfo property = modelTyp.GetProperty(columnName);

                if (property != null && !reader.IsDBNull(i))
                {
                    property.SetValue(obj, reader[i]);
                }
            }

            return obj;
        }


        public static DataTable ToDataTable<T>(List<T> items)
        {
            // Create a dataTable that will contain objects of the Type that the List contains
            DataTable dataTable = new DataTable(typeof(T).Name);

            // Store all properties of a certain class (entity) in an array
            PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach( PropertyInfo property in properties)
            {
                // Fill the columns(headers)
                Type propType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                dataTable.Columns.Add(property.Name, propType);
            }

            // Fill rows
            foreach (T item in items)
            {
                var values = new object[properties.Length];
                for (int i = 0; i < properties.Length; i++)
                {
                    // Fill each row,s cells
                    values[i] = properties[i].GetValue(item, null) ?? DBNull.Value;
                }
                // Add cells (row) into the table
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        // Ef Core DbContext options initialization
        private static IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())// Specify the current folder to get the content from
                .AddJsonFile("appSettings.json", optional: false, reloadOnChange: true)
                .Build();// Load appSettings.json file

        private static string? connectionString = configuration.GetConnectionString("DefaultConnection");



        public static DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .LogTo(message => Debug.WriteLine(message), LogLevel.Information)// Log to output screen
                .Options;
    }
}
