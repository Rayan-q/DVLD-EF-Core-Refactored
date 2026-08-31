using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.People_Manage;
using PersonBusinessL;
using System.Threading;
using DVLD.Global_Classes;
using System.Threading.Tasks;
using System.IO;

namespace DVLD
{
    public partial class frmPPLManage : Form
    {
        public frmPPLManage()
        {
            InitializeComponent();
        }
        private CancellationTokenSource _cts;// Used for cancelling the export
        private bool _isExporting = false;

        private static DataTable _dtAllPeople = new DataTable();

        //only select the columns that you want to show in the grid
        private DataTable _dtPeople = new DataTable();

        private async Task RefreshPeopleListAsync()
        {
            // Simulate a delay
            //await Task.Delay(5000);

            _dtAllPeople = await clsPerson.GetAllPeople();
            _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                         "FirstName", "SecondName", "ThirdName", "LastName",
                                                         "GendorCaption", "DateOfBirth", "CountryName",
                                                         "Phone", "Email");

            dgvPeople.DataSource = _dtPeople;

            DataGridViewColumn columnToSortBy = dgvPeople.Columns["PersonID"];
            dgvPeople.Sort(columnToSortBy, ListSortDirection.Ascending);

            lbNumOfRecrods.Text = dgvPeople.Rows.Count.ToString();

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;

                case "First Name":
                    FilterColumn = "FirstName";
                    break;

                case "Second Name":
                    FilterColumn = "SecondName";
                    break;

                case "Third Name":
                    FilterColumn = "ThirdName";
                    break;

                case "Last Name":
                    FilterColumn = "LastName";
                    break;

                case "Nationality":
                    FilterColumn = "CountryName";
                    break;

                case "Gendor":
                    FilterColumn = "GendorCaption";
                    break;

                case "Phone":
                    FilterColumn = "Phone";
                    break;

                case "Email":
                    FilterColumn = "Email";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtPeople.DefaultView.RowFilter = "";
                lbNumOfRecrods.Text = dgvPeople.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "PersonID")
                //in this case we deal with integer not string.

                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lbNumOfRecrods.Text = dgvPeople.Rows.Count.ToString();


        }

        

        private async void PeopleManage_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;

            lbLoadingStatus.Text = "Loading...";

            await RefreshPeopleListAsync();

            lbLoadingStatus.Text = "Ready";
        }

        private async void _AddPerson(object sender, EventArgs e)
        {
            frmAddEditPerson addPerson = new frmAddEditPerson(-1);
            addPerson.ShowDialog();
            await RefreshPeopleListAsync();
        }

        private async void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsPerson.isPersonExist((int)dgvPeople.CurrentRow.Cells[0].Value))
                return;
            frmShowDetails frmDetails = new frmShowDetails((int)dgvPeople.CurrentRow.Cells[0].Value);
            frmDetails.ShowDialog();
            await RefreshPeopleListAsync();
        }

        private async void AddToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddEditPerson addPerson = new frmAddEditPerson(-1);
            addPerson.ShowDialog();
           await RefreshPeopleListAsync();
        }

        private async void editToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddEditPerson addPerson = new frmAddEditPerson((int)dgvPeople.CurrentRow.Cells[0].Value);
            addPerson.ShowDialog();
            await RefreshPeopleListAsync();
        }

        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete Person [" + dgvPeople.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (await clsPerson.DeletePerson((int)dgvPeople.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Person Deleted Successfully.");
                    await RefreshPeopleListAsync();
                }

                else
                    MessageBox.Show("Person is not deleted.");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmPPLManage_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isExporting)
            {
                MessageBox.Show("Export is still processing...");
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if(_isExporting && _cts != null)
            {
                //MessageBox.Show("An export operation is already running!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _CancelExport();
                return;
            }

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string folderPath = Path.Combine(desktopPath, "DVLD_Exports");

            string fullPath = Path.Combine(folderPath, "People_Reports.csv");

            if(!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Initialize the cancellation token
            _cts = new CancellationTokenSource();

            // Update UI to Show Exporting Status
            _isExporting = true;
            lbStatus.Text = "Exporting data in the background... Please wait.";
            progressBar1.Style = ProgressBarStyle.Marquee;
            btnExport.Text = "Cancel Export";

            ExecuteExportTask(new ExportDetails { Data = _dtPeople, FilePath = fullPath });

            //Thread BackgroundExportThred = new Thread(() => ExecuteExportTask(new ExportDetails { Data = _dtPeople, FilePath = fullPath }));
            // Mark it as a background thread so it closes if the application closes
            //BackgroundExportThred.IsBackground = true;
            //BackgroundExportThred.Start();

        }

        private async void ExecuteExportTask(object obj)
        {
            ExportDetails details = (ExportDetails)obj;

            //Thread.Sleep(5000);// Simulate a 5 second delay


            try
            {
                // Execute the export

                await Task.Factory.StartNew(async () =>
                {
                    await Task.Delay(5000, _cts.Token);

                    await clsGlobal.ExportToCSVAsync(details.Data, details.FilePath, _cts.Token);
                }
                , _cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default).Unwrap();// Task factory configurations

                OnExportComplete(true, "Export completed successfully!");

                //this.Invoke((MethodInvoker)delegate
                //{
                //    OnExportComplete(true, "Export completed successfully!");
                //});
            }
            catch (OperationCanceledException)
            {
                OnExportComplete(false, "Export was cancelled");
            }
            catch(Exception ex)
            {
                OnExportComplete(false, $"Export Failed: {ex.Message}");

                //this.Invoke((MethodInvoker)delegate
                //{
                //    OnExportComplete(false, $"Export Failed: {ex.Message}");
                //});
            }
            finally
            {
                // Clean up the token source
                _cts.Dispose();
                _cts = null;
                btnExport.Text = "Export to Excel";
            }
        }

        // This helper method cleans up the UI once the background work is finished
        private void OnExportComplete(bool success, string message)
        {
            _isExporting = false;
            btnExport.Enabled = true;
            progressBar1.Style = ProgressBarStyle.Blocks;
            lbStatus.Text = "";

            if (success)
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(message, "Not Complete", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void _CancelExport()
        {
            if (_cts != null)
            {
                lbStatus.Text = "Cancelling Export";
                _cts.Cancel(); // This sends the signal to the background task to stop immediately
            }
        }
    }
    internal class ExportDetails
    {
       public DataTable Data { get; set; }
       public string FilePath { get; set; }
    }
}
