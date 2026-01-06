using Be.Windows.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Masterwork
{
    public partial class Masterwork_Hex_Editor : Form
    {
        public Masterwork_Hex_Editor()
        {
            InitializeComponent();
        }
        private void Masterwork_Hex_Editor_Load(object sender, EventArgs e)
        {
            // Example: path to your file
            string filePath = Masterwork_Main.loadedROM.Path;

            // Read file into byte array
            byte[] fileBytes = File.ReadAllBytes(filePath);

            // Wrap byte array in DynamicByteProvider
            DynamicByteProvider byteProvider = new DynamicByteProvider(fileBytes);

            // Assign to HexBox
            _hexBox.ByteProvider = byteProvider;
        }

        private void hexBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to save your changes?\n\n**ONLY DO THIS IF YOU KNOW WHAT YOU ARE DOING**","Wait!",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                if (_hexBox.ByteProvider is DynamicByteProvider provider)
                {
                    try
                    {
                        // Get all current bytes (with edits)
                        byte[] editedBytes = provider.Bytes.ToArray();

                        /*
                        // Optional backup
                        string path = Masterwork_Main.loadedROM.Path;
                        File.Copy(path, path + ".bak", true);
                        */

                        // Write bytes back to file
                        File.WriteAllBytes(Masterwork_Main.loadedROM.Path, editedBytes);

                        MessageBox.Show("File saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to save file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Masterwork_Hex_Editor_FormClosing(object sender, FormClosingEventArgs e)
        {
                DialogResult dr = MessageBox.Show("Would you like to save any changes before closing this window?\n\n**ONLY DO THIS IF YOU KNOW WHAT YOU ARE DOING**", "Wait!", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                if (_hexBox.ByteProvider is DynamicByteProvider provider)
                {
                    try
                    {
                        // Get all current bytes (with edits)
                        byte[] editedBytes = provider.Bytes.ToArray();

                        /*
                        // Optional backup
                        string path = Masterwork_Main.loadedROM.Path;
                        File.Copy(path, path + ".bak", true);
                        */

                        // Write bytes back to file
                        File.WriteAllBytes(Masterwork_Main.loadedROM.Path, editedBytes);

                        MessageBox.Show("File saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to save file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (dr == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }

        private void revertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to revert back to the file's original state?\n\n**ONLY DO THIS IF YOU KNOW WHAT YOU ARE DOING**", "Wait!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                if (_hexBox.ByteProvider is DynamicByteProvider provider)
                {
                    // Example: path to your file
                    string filePath = Masterwork_Main.loadedROM.Path;

                    // Read file into byte array
                    byte[] fileBytes = File.ReadAllBytes(filePath);

                    // Wrap byte array in DynamicByteProvider
                    DynamicByteProvider byteProvider = new DynamicByteProvider(fileBytes);

                    // Assign to HexBox
                    _hexBox.ByteProvider = byteProvider;
                }
            }
        }
    }
}
