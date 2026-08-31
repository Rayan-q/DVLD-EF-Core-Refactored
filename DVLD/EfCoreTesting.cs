using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using DataAccessL.Data;

namespace DVLD
{
    public partial class EfCoreTesting : Form
    {
        public EfCoreTesting()
        {
            InitializeComponent();
        }

        private void EfCoreTesting_Load(object sender, EventArgs e)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())// Specify the current folder to get the content from
                .AddJsonFile("appSettings.json", optional: false, reloadOnChange: true)
                .Build();// Load appSettings.json file

            string? connectionString = configuration.GetConnectionString("DefaultConnection");

            // Check that connection string was found successfully
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                Console.WriteLine("Connection string 'DefaultConnection' was not found.");
                return;
            }

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            using var context = new AppDbContext(options);

            dgvPeople.DataSource =  context.People.ToList();
        }
    }
}
