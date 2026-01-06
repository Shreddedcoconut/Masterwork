using Octokit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Masterwork.Masterwork_Main;

namespace Masterwork
{
    public partial class Masterwork_Main : Form
    {
        private static string Version = "1.0.0";
        public enum GameType
        {
            GB,
            GBA,
            NDS,
            THREE_DS
        }
        public enum GameCode
        {
            BPRE,
            BPGE
        }
        public class ROM
        {
            public string Name { get; set; }
            public byte[] Data { get; set; }
            public GameType Type { get; set; }
            public GameCode Code { get; set; }
            public string Path { get; set; }
        }
        public static ROM loadedROM = null;
        public Masterwork_Main()
        {
            InitializeComponent();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Open a GBA ROM..";
            ofd.Filter = "GameBoy Advance ROM (*.gba)|*.gba";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                ROM rom = new ROM();
                rom.Data = File.ReadAllBytes(ofd.FileName);
                switch (Path.GetExtension(ofd.FileName))
                {
                    case ".gb":
                        rom.Type = GameType.GB;
                        break;
                    case ".gba":
                        rom.Type = GameType.GBA;
                        break;
                    case ".nds":
                        rom.Type = GameType.NDS;
                        break;
                    case ".3ds":
                        rom.Type = GameType.THREE_DS;
                        break;
                }
                switch (rom.Type)
                {
                    case GameType.GB:
                        break;
                    case GameType.GBA:
                        using (BinaryReader br = new BinaryReader(File.OpenRead(ofd.FileName))) //Sets a new integer to the BinaryReader
                        {
                            br.BaseStream.Seek(0xAC, SeekOrigin.Begin); //The seek is starting from 0xAC
                            var gameCode = Encoding.UTF8.GetString(br.ReadBytes(4));
                            switch (gameCode)
                            {
                                case "BPRE":
                                    rom.Code = GameCode.BPRE;
                                    rom.Name = "Pokémon FireRed Version (USA)";
                                    break;
                                case "BPGE":
                                    rom.Code = GameCode.BPGE;
                                    rom.Name = "Pokémon LeafGreen Version (USA)";
                                    break;
                            }
                        }
                        break;
                }
                this.Text = "Masterwork - " + Path.GetFullPath(ofd.FileName);
                gameName.Text = rom.Name;
                gameName.ForeColor = Color.MediumPurple;
                switch (rom.Code)
                {
                    case GameCode.BPRE:
                        gameIdentifier.Text = "BPRE";
                        gameIdentifier.ForeColor = Color.MediumPurple;
                        break;
                    case GameCode.BPGE:
                        gameIdentifier.Text = "BPGE";
                        gameIdentifier.ForeColor = Color.MediumPurple;
                        break;
                }

                string[] sizes = { "B", "KB", "MB", "GB", "TB" };
                double len = new FileInfo(ofd.FileName).Length;
                int order = 0;
                while (len >= 1024 && order < sizes.Length - 1)
                {
                    order++;
                    len = len / 1024;
                }

                // Adjust the format string to your preferences. For example "{0:0.#}{1}" would
                // show a single decimal place, and no space.
                string result = String.Format("{0:0.##} {1}", len, sizes[order]);

                romSize.Text = result;
                romSize.ForeColor = Color.MediumPurple;

                rom.Path = Path.GetFullPath(ofd.FileName);


                saveAsToolStripMenuItem.Enabled = true;
                saveToolStripMenuItem.Enabled = true;
                editToolStripMenuItem.Enabled = true;
                optionsToolStripMenuItem.Enabled = true;

                loadedROM = rom;
            }
        }

        private void textEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Masterwork_Text_Editor mte = new Masterwork_Text_Editor();
            mte.ShowDialog();
        }

        private void hEXEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Masterwork_Hex_Editor mhe = new Masterwork_Hex_Editor();
            mhe.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private async void checkForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await CheckForUpdates();
        }
        public async Task CheckForUpdates()
        {
            var github = new GitHubClient(new ProductHeaderValue("Shreddedcoconut-Masterwork-Updater")); // Replace "YourAppName"
                                                                                  // Replace "owner" and "repo" with your GitHub username/organization and repository name
            string owner = "Shreddedcoconut";
            string repo = "Masterwork";

            try
            {
                // Get the latest release from the repository
                var latestRelease = await github.Repository.Release.GetLatest(owner, repo);
                string latestVersionTag = latestRelease.TagName;

                if (IsUpdateAvailable(latestVersionTag))
                {
                    MessageBox.Show($"An update is available! Version {latestVersionTag}. Would you like to update?", "Update Available", MessageBoxButtons.YesNo);
                    // Add logic here to download the update asset (e.g., latestRelease.Assets[0].BrowserDownloadUrl)
                }
                else
                {
                    MessageBox.Show("You're up-to-date! The latest version of Masterwork is already installed!\n\nLatest version: " + latestRelease.TagName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving latest version from GitHub: {ex.Message}");
            }
        }

        private bool IsUpdateAvailable(string latestVersionTag)
        {
            if (!string.IsNullOrEmpty(latestVersionTag))
            {
                // Remove any "v" prefix from the tag name if present (e.g., v1.0.1 -> 1.0.1)
                if (latestVersionTag.StartsWith("v"))
                {
                    latestVersionTag = latestVersionTag.Substring(1);
                }

                Version current = new Version(Version);
                Version latest = new Version(latestVersionTag);
                return latest > current;
            }
            return false;
        }
    }
}