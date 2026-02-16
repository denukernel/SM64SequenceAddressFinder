namespace M64AddressFinderForModdedROMS
{
    public partial class Form1 : Form
    {
        private M64Scanner.ScanResult lastScanResult;

        public Form1()
        {
            InitializeComponent();
        }

        private void button_BrowseRom_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "N64 ROM Files (*.z64;*.n64;*.v64)|*.z64;*.n64;*.v64|All Files (*.*)|*.*";
                openFileDialog.Title = "Select SM64 ROM File";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    textBox_RomPath.Text = openFileDialog.FileName;
                    button_Scan.Enabled = true;
                    richTextBox_Results.Clear();
                    button_Export.Enabled = false;
                }
            }
        }

        private async void button_Scan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox_RomPath.Text) || !File.Exists(textBox_RomPath.Text))
            {
                MessageBox.Show("Please select a valid ROM file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Disable controls during scan
            button_BrowseRom.Enabled = false;
            button_Scan.Enabled = false;
            button_Export.Enabled = false;
            progressBar_Scan.Value = 0;
            richTextBox_Results.Clear();
            richTextBox_Results.AppendText("Scanning ROM...\n");

            try
            {
                // Read ROM file
                byte[] romData = await Task.Run(() => File.ReadAllBytes(textBox_RomPath.Text));

                // Create progress reporter
                var progress = new Progress<int>(value =>
                {
                    progressBar_Scan.Value = Math.Min(value, 100);
                });

                // Scan ROM
                var scanner = new M64Scanner();
                lastScanResult = await Task.Run(() => scanner.ScanRom(romData, progress));

                // Display results
                DisplayResults(lastScanResult);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error scanning ROM: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                richTextBox_Results.AppendText($"\nError: {ex.Message}\n");
            }
            finally
            {
                // Re-enable controls
                button_BrowseRom.Enabled = true;
                button_Scan.Enabled = true;
                progressBar_Scan.Value = 0;
            }
        }

        private void DisplayResults(M64Scanner.ScanResult result)
        {
            richTextBox_Results.Clear();

            if (!result.Success)
            {
                richTextBox_Results.SelectionColor = Color.Red;
                richTextBox_Results.AppendText("Scan Failed\n");
                richTextBox_Results.SelectionColor = Color.Black;
                richTextBox_Results.AppendText($"\n{result.ErrorMessage}\n");
                return;
            }

            // Success - display addresses
            richTextBox_Results.SelectionColor = Color.Green;
            richTextBox_Results.AppendText("Scan Completed Successfully!\n\n");
            richTextBox_Results.SelectionColor = Color.Black;

            // M64 Files section
            richTextBox_Results.SelectionFont = new Font(richTextBox_Results.Font, FontStyle.Bold);
            richTextBox_Results.AppendText("M64 Music Files:\n");
            richTextBox_Results.SelectionFont = new Font(richTextBox_Results.Font, FontStyle.Regular);
            
            richTextBox_Results.AppendText($"  Start Address: 0x{result.M64StartAddress:X8}\n");
            richTextBox_Results.AppendText($"  End Address:   0x{result.M64EndAddress:X8}\n");
            richTextBox_Results.AppendText($"  Size:          {result.M64Size:N0} bytes ({result.M64Size / 1024.0:F2} KB)\n\n");

            // Instrument Set section
            richTextBox_Results.SelectionFont = new Font(richTextBox_Results.Font, FontStyle.Bold);
            richTextBox_Results.AppendText("Instrument Set:\n");
            richTextBox_Results.SelectionFont = new Font(richTextBox_Results.Font, FontStyle.Regular);
            
            richTextBox_Results.AppendText($"  Start Address: 0x{result.InstrumentSetStartAddress:X8}\n");
            richTextBox_Results.AppendText($"  End Address:   0x{result.InstrumentSetEndAddress:X8}\n");
            richTextBox_Results.AppendText($"  Size:          {result.InstrumentSetSize:N0} bytes ({result.InstrumentSetSize / 1024.0:F2} KB)\n\n");

            // Formatted for copying
            richTextBox_Results.SelectionFont = new Font(richTextBox_Results.Font, FontStyle.Bold);
            richTextBox_Results.AppendText("Formatted Output:\n");
            richTextBox_Results.SelectionFont = new Font(richTextBox_Results.Font, FontStyle.Regular);
            richTextBox_Results.SelectionColor = Color.Blue;
            richTextBox_Results.AppendText($"{result.M64StartAddress:X8}\t{result.M64EndAddress:X8}\tm64\tMusic files\n");
            richTextBox_Results.AppendText($"{result.InstrumentSetStartAddress:X8}\t{result.InstrumentSetEndAddress:X8}\tinstrset\tInstrument Set\n");
            richTextBox_Results.SelectionColor = Color.Black;

            // Enable export button
            button_Export.Enabled = true;
        }

        private void button_Export_Click(object sender, EventArgs e)
        {
            if (lastScanResult == null || !lastScanResult.Success)
            {
                MessageBox.Show("No scan results to export.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveFileDialog.Title = "Export Scan Results";
                saveFileDialog.FileName = "m64_addresses.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var output = new System.Text.StringBuilder();
                        output.AppendLine("M64 Address Finder Results");
                        output.AppendLine($"ROM File: {textBox_RomPath.Text}");
                        output.AppendLine($"Scan Date: {DateTime.Now}");
                        output.AppendLine();
                        output.AppendLine("M64 Music Files:");
                        output.AppendLine($"  Start: 0x{lastScanResult.M64StartAddress:X8}");
                        output.AppendLine($"  End:   0x{lastScanResult.M64EndAddress:X8}");
                        output.AppendLine($"  Size:  {lastScanResult.M64Size:N0} bytes");
                        output.AppendLine();
                        output.AppendLine("Instrument Set:");
                        output.AppendLine($"  Start: 0x{lastScanResult.InstrumentSetStartAddress:X8}");
                        output.AppendLine($"  End:   0x{lastScanResult.InstrumentSetEndAddress:X8}");
                        output.AppendLine($"  Size:  {lastScanResult.InstrumentSetSize:N0} bytes");
                        output.AppendLine();
                        output.AppendLine("Formatted:");
                        output.AppendLine($"{lastScanResult.M64StartAddress:X8}\t{lastScanResult.M64EndAddress:X8}\tm64\tMusic files");
                        output.AppendLine($"{lastScanResult.InstrumentSetStartAddress:X8}\t{lastScanResult.InstrumentSetEndAddress:X8}\tinstrset\tInstrument Set");

                        File.WriteAllText(saveFileDialog.FileName, output.ToString());
                        MessageBox.Show("Results exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error exporting results: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
