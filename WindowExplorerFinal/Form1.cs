using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace WindowExplorerFinal
{
    public partial class Form1 : Form
    {
        string copiedPath = "";

        public Form1()
        {
            InitializeComponent();
        }

        // Load drives
        private void Form1_Load(object sender, EventArgs e)
        {
            listView1.View = View.Details;

            listView1.SmallImageList = imageList1;
            listView1.LargeImageList = imageList1;

            treeView1.ImageList = imageList1;

            listView1.Columns.Add("Name", 250);
            listView1.Columns.Add("Date", 150);
            listView1.Columns.Add("Type", 100);
            listView1.Columns.Add("Size", 100);

            DriveInfo[] drives = DriveInfo.GetDrives();

            foreach (DriveInfo drive in drives)
            {
                comboDrives.Items.Add(drive.Name);
            }

            comboDrives.SelectedIndexChanged += comboDrives_SelectedIndexChanged;
            treeView1.BeforeExpand += treeView1_BeforeExpand;
            listView1.MouseDoubleClick += listView1_MouseDoubleClick;
        }

        // Load selected drive into TreeView
        private void comboDrives_SelectedIndexChanged(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();

            string drivePath = comboDrives.Text;

            TreeNode rootNode = new TreeNode(drivePath);

            rootNode.ImageIndex = 0;
            rootNode.SelectedImageIndex = 0;
            rootNode.Tag = drivePath;

            // for lazy loading
            rootNode.Nodes.Add("Loading...");

            treeView1.Nodes.Add(rootNode);
        }

        // Lazy loading folders
        private void treeView1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            e.Node.Nodes.Clear();

            try
            {
                string path = e.Node.Tag.ToString();

                string[] directories = Directory.GetDirectories(path);

                foreach (string dir in directories)
                {
                    DirectoryInfo info = new DirectoryInfo(dir);

                    TreeNode node = new TreeNode(info.Name);

                    node.ImageIndex = 0;
                    node.SelectedImageIndex = 0;
                    node.Tag = dir;

                    // loading
                    node.Nodes.Add("Loading...");

                    e.Node.Nodes.Add(node);
                }
            }
            catch
            {
            }
        }

        // selecting folder from TreeView
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string path = e.Node.Tag.ToString();

            LoadFolderAndFile(path);
        }

        // Load files and folders into ListView
        private void LoadFolderAndFile(string path)
        {
            listView1.Items.Clear();

            try
            {
                // Load folders
                string[] folders = Directory.GetDirectories(path);

                foreach (string folder in folders)
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(folder);

                    ListViewItem item = new ListViewItem(dirInfo.Name);

                    item.SubItems.Add(dirInfo.CreationTime.ToString());
                    item.SubItems.Add("Folder");
                    item.SubItems.Add("");

                    item.Tag = folder;

                    item.ImageIndex = 0;

                    listView1.Items.Add(item);
                }

                // Load files
                string[] files = Directory.GetFiles(path);

                foreach (string file in files)
                {
                    FileInfo fileInfo = new FileInfo(file);

                    ListViewItem item = new ListViewItem(fileInfo.Name);

                    item.SubItems.Add(fileInfo.CreationTime.ToString());
                    item.SubItems.Add(fileInfo.Extension);
                    item.SubItems.Add(fileInfo.Length.ToString() + " bytes");

                    item.Tag = file;

                    // image files
                    if (fileInfo.Extension.ToLower() == ".jpg" ||
                        fileInfo.Extension.ToLower() == ".png" ||
                        fileInfo.Extension.ToLower() == ".jpeg" ||
                        fileInfo.Extension.ToLower() == ".gif")
                    {
                        item.ImageIndex = 2;
                    }
                    else
                    {
                        item.ImageIndex = 1;
                    }

                    listView1.Items.Add(item);
                }
            }
            catch
            {
                MessageBox.Show("Cannot access this folder.");
            }
        }

        // Double click to open file/folder
        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                string path = listView1.SelectedItems[0].Tag.ToString();

                // Open file
                if (File.Exists(path))
                {
                    Process.Start(new ProcessStartInfo(path)
                    {
                        UseShellExecute = true
                    });
                }
                else if (Directory.Exists(path))
                {
                    // Open folder
                    LoadFolderAndFile(path);
                }
            }
        }

        // Copy - file/folder
        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                copiedPath = listView1.SelectedItems[0].Tag.ToString();

                MessageBox.Show("Copied!");
            }
        }

        // Paste
        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (copiedPath != "")
                {
                    string currentFolder = treeView1.SelectedNode.Tag.ToString();

                    string fileName = Path.GetFileName(copiedPath);

                    string destination = Path.Combine(currentFolder, fileName);

                    File.Copy(copiedPath, destination, true);

                    LoadFolderAndFile(currentFolder);

                    MessageBox.Show("Pasted!");
                }
            }
            catch
            {
                MessageBox.Show("Paste failed.");
            }
        }

        // delete - file/folder
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedItems.Count > 0)
                {
                    string path = listView1.SelectedItems[0].Tag.ToString();

                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                    else if (Directory.Exists(path))
                    {
                        Directory.Delete(path, true);
                    }

                    string currentFolder = treeView1.SelectedNode.Tag.ToString();

                    LoadFolderAndFile(currentFolder);

                    MessageBox.Show("Deleted!");
                }
            }
            catch
            {
                MessageBox.Show("Delete failed.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}