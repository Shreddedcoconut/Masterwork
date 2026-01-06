using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Masterwork.Masterwork_Main;
using System.Globalization;

namespace Masterwork
{
    public partial class Masterwork_Text_Editor : Form
    {
        private Dictionary<byte, string> _textTable = new Dictionary<byte, string>();
        private string currentOffset = "";
        private bool _suppressReloadOffset = false;
        private bool _prevReloadOffset;

        const int MAX_PER_LINE = 32;
        const int MAX_TOTAL = 64;


        private void LoadTextTable()
        {
            var assembly = Assembly.GetExecutingAssembly();
            Stream stream = assembly.GetManifestResourceStream("Masterwork.JSON.Table.json");
            StreamReader reader = new StreamReader(stream);

            string json = reader.ReadToEnd();

            JsonDocument doc = JsonDocument.Parse(json);
            JsonElement tableElement = doc.RootElement.GetProperty("Table");

            foreach (var prop in tableElement.EnumerateObject())
            {
                // Try parse key as hex byte
                if (byte.TryParse(prop.Name, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte key))
                {
                    _textTable[key] = prop.Value.GetString();
                }
                // Multi-byte keys (e.g. FD06) or special entries like "END" are ignored here
            }
        }
        public Masterwork_Text_Editor()
        {
            InitializeComponent();
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void Masterwork_Text_Editor_Load(object sender, EventArgs e)
        {
            LoadTextTable();

            treeView1.Nodes.Clear();

            // Read embedded JSON
            var assembly = Assembly.GetExecutingAssembly();
            Stream stream = assembly.GetManifestResourceStream("Masterwork.JSON.BPRE.json");
            StreamReader reader = new StreamReader(stream);
            string json = reader.ReadToEnd();

            JsonDocument doc = JsonDocument.Parse(json);

            // Local recursive function
            void AddNode(TreeNode parent, JsonElement element)
            {
                switch (element.ValueKind)
                {
                    case JsonValueKind.Object:
                        foreach (var prop in element.EnumerateObject())
                        {
                            TreeNode node = parent.Nodes.Add(prop.Name);
                            AddNode(node, prop.Value);
                        }
                        break;

                    case JsonValueKind.Array:
                        int i = 0;
                        foreach (var item in element.EnumerateArray())
                        {
                            TreeNode node = parent.Nodes.Add($"[{i}]");
                            AddNode(node, item);
                            i++;
                        }
                        break;

                    default:
                        parent.Nodes.Add("0x"+element.ToString());
                        break;
                }
            }

            // Root-level handling (no artificial parent)
            if (doc.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    TreeNode node = treeView1.Nodes.Add(prop.Name);
                    AddNode(node, prop.Value);
                }
            }
            else if (doc.RootElement.ValueKind == JsonValueKind.Array)
            {
                int i = 0;
                foreach (var item in doc.RootElement.EnumerateArray())
                {
                    TreeNode node = treeView1.Nodes.Add($"[{i}]");
                    AddNode(node, item);
                    i++;
                }
            }
            else
            {
                treeView1.Nodes.Add(doc.RootElement.ToString());
            }
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {

        }

        private string ParseByte(byte value)
        {
            if (_textTable != null && _textTable.TryGetValue(value, out string text))
                return text;

            return $"<0x{value:X2}>"; // fallback for unknown bytes
        }


        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Text.StartsWith("0x"))
            {
                string result = "";

                using (BinaryReader br = new BinaryReader(File.OpenRead(Masterwork_Main.loadedROM.Path)))
                {
                    long offset = long.Parse(e.Node.Text.Replace("0x", ""), NumberStyles.HexNumber);
                    currentOffset = e.Node.Text.Replace("0x", "");
                    br.BaseStream.Seek(offset, SeekOrigin.Begin);

                    byte? prevByte = null;

                    while (br.BaseStream.Position < br.BaseStream.Length)
                    {
                        byte b = br.ReadByte();

                        // If this is FF and preceded by 00 → stop WITHOUT parsing FF
                        if (b == 0xFF && prevByte == 0x00)
                            break;

                        // Otherwise, parse normally
                        result += ParseByte(b).Replace("\\p", "[NEXT_WINDOW]");

                        // If this is FF (not preceded by 00), parse it and stop
                        if (b == 0xFF)
                            break;

                        prevByte = b;
                    }
                }

                textBox1.Text = result;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressReloadOffset)
            {
                return;
            }

            DialogResult dr = MessageBox.Show(
    "The text will be re-loaded from the offset (0x"+currentOffset+").\n\nAre you sure you want to continue?", // message
    "Wait!",                     // title
    MessageBoxButtons.YesNo,              // buttons
    MessageBoxIcon.Warning               // icon
);
            if (dr == DialogResult.Yes)
            {

                _prevReloadOffset = checkBox1.Checked;
                if (checkBox1.Checked == true)
                {
                    string result = "";
                    using (BinaryReader br = new BinaryReader(File.OpenRead(Masterwork_Main.loadedROM.Path)))
                    {
                        string offsetString = currentOffset;
                        long offset = long.Parse(offsetString, NumberStyles.HexNumber);

                        br.BaseStream.Seek(offset, SeekOrigin.Begin);

                        byte b;
                        while ((b = br.ReadByte()) != 0xFF)
                        {
                            result += ParseByte(b);
                        }
                        br.BaseStream.Dispose();
                        br.BaseStream.Close();
                    }
                    textBox1.Text = result;
                }
                else
                {
                    string result = "";
                    using (BinaryReader br = new BinaryReader(File.OpenRead(Masterwork_Main.loadedROM.Path)))
                    {
                        string offsetString = currentOffset;
                        long offset = long.Parse(offsetString, NumberStyles.HexNumber);

                        br.BaseStream.Seek(offset, SeekOrigin.Begin);

                        byte b;
                        while ((b = br.ReadByte()) != 0xFF)
                        {
                            result += ParseByte(b).Replace("\\n", Environment.NewLine).Replace("\\p", "[NEXT_WINDOW]");
                        }
                        br.BaseStream.Dispose();
                        br.BaseStream.Close();
                    }
                    textBox1.Text = result;
                }
            }
            else
            {
                _suppressReloadOffset = true;
                checkBox1.Checked = _prevReloadOffset;
                _suppressReloadOffset = false;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            /*
            TextBox tb = (TextBox)sender;

            // Enforce total length
            if (tb.TextLength > MAX_TOTAL)
            {
                tb.Text = tb.Text.Substring(0, MAX_TOTAL);
                tb.SelectionStart = tb.TextLength;
            }

            // Enforce per-line length
            var lines = tb.Lines;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Length > MAX_PER_LINE)
                {
                    lines[i] = lines[i].Substring(0, MAX_PER_LINE);
                }
            }

            tb.Lines = lines;
            */
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
    "The text will be reverted back to it's original state from the offset (0x" + currentOffset + ").\n\nAre you sure you want to continue?", // message
    "Wait!",                     // title
    MessageBoxButtons.YesNo,              // buttons
    MessageBoxIcon.Warning               // icon
);
            if (dr == DialogResult.Yes)
            {

                if (checkBox1.Checked == true)
                {
                    string result = "";
                    using (BinaryReader br = new BinaryReader(File.OpenRead(Masterwork_Main.loadedROM.Path)))
                    {
                        string offsetString = currentOffset;
                        long offset = long.Parse(offsetString, NumberStyles.HexNumber);

                        br.BaseStream.Seek(offset, SeekOrigin.Begin);

                        byte b;
                        while ((b = br.ReadByte()) != 0xFF)
                        {
                            result += ParseByte(b);
                        }
                        br.BaseStream.Dispose();
                        br.BaseStream.Close();
                    }
                    textBox1.Text = result;
                }
                else
                {
                    string result = "";
                    using (BinaryReader br = new BinaryReader(File.OpenRead(Masterwork_Main.loadedROM.Path)))
                    {
                        string offsetString = currentOffset;
                        long offset = long.Parse(offsetString, NumberStyles.HexNumber);

                        br.BaseStream.Seek(offset, SeekOrigin.Begin);

                        byte b;
                        while ((b = br.ReadByte()) != 0xFF)
                        {
                            result += ParseByte(b).Replace("\\n", Environment.NewLine);
                        }
                        br.BaseStream.Dispose();
                        br.BaseStream.Close();
                    }
                    textBox1.Text = result;
                }
            }
        }
    }
}