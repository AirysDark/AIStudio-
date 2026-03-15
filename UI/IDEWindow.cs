using System;
using System.IO;
using System.Windows.Forms;
using AIStudio.UI.Panels;

namespace AIStudio.UI
{
    public class IDEWindow : Form
    {
        SplitContainer mainSplit;
        SplitContainer rightSplit;

        TreeView projectTree;

        TabControl editorTabs;
        TabControl toolTabs;

        AIChatPanel chat;
        DebugConsole debug;
        ModelSelector models;

        string projectRoot;

        public IDEWindow()
        {
            Text = "AIStudio IDE";
            Width = 1600;
            Height = 900;

            DetectProjectRoot();

            BuildLayout();
            LoadWorkspace();
            CreateWelcomeTab();
            LoadPanels();
        }

        void DetectProjectRoot()
        {
            try
            {
                projectRoot = Directory
                    .GetParent(Application.StartupPath)
                    .Parent
                    .Parent
                    .FullName;
            }
            catch
            {
                projectRoot = Environment.CurrentDirectory;
            }
        }

        void BuildLayout()
        {
            mainSplit = new SplitContainer();
            mainSplit.Dock = DockStyle.Fill;
            mainSplit.SplitterDistance = 250;

            rightSplit = new SplitContainer();
            rightSplit.Dock = DockStyle.Fill;
            rightSplit.Orientation = Orientation.Horizontal;
            rightSplit.SplitterDistance = 600;

            projectTree = new TreeView();
            projectTree.Dock = DockStyle.Fill;
            projectTree.AfterSelect += ProjectTree_Select;

            editorTabs = new TabControl();
            editorTabs.Dock = DockStyle.Fill;

            toolTabs = new TabControl();
            toolTabs.Dock = DockStyle.Fill;

            debug = new DebugConsole();
            debug.Dock = DockStyle.Fill;

            chat = new AIChatPanel();
            chat.Dock = DockStyle.Bottom;
            chat.Height = 200;

            models = new ModelSelector();
            models.Dock = DockStyle.Top;
            models.Height = 40;

            rightSplit.Panel1.Controls.Add(editorTabs);
            rightSplit.Panel2.Controls.Add(toolTabs);

            mainSplit.Panel1.Controls.Add(projectTree);
            mainSplit.Panel2.Controls.Add(rightSplit);

            Controls.Add(mainSplit);
            Controls.Add(chat);
            Controls.Add(models);

            var consoleTab = new TabPage("Console");
            consoleTab.Controls.Add(debug);
            toolTabs.TabPages.Add(consoleTab);
        }

        void LoadWorkspace()
        {
            projectTree.Nodes.Clear();

            var root = new TreeNode(Path.GetFileName(projectRoot));
            root.Tag = projectRoot;

            projectTree.Nodes.Add(root);

            BuildTree(projectRoot, root);

            projectTree.ExpandAll();   // FIXED HERE
        }

        void BuildTree(string path, TreeNode node)
        {
            try
            {
                foreach (var dir in Directory.GetDirectories(path))
                {
                    string name = Path.GetFileName(dir);

                    if (name == "bin" || name == "obj" || name == ".git")
                        continue;

                    var dirNode = new TreeNode(name);
                    dirNode.Tag = dir;

                    node.Nodes.Add(dirNode);

                    BuildTree(dir, dirNode);
                }

                foreach (var file in Directory.GetFiles(path))
                {
                    if (!IsSourceFile(file))
                        continue;

                    var fileNode = new TreeNode(Path.GetFileName(file));
                    fileNode.Tag = file;

                    node.Nodes.Add(fileNode);
                }
            }
            catch
            {
            }
        }

        bool IsSourceFile(string file)
        {
            return file.EndsWith(".cs") ||
                   file.EndsWith(".json") ||
                   file.EndsWith(".xml") ||
                   file.EndsWith(".config");
        }

        void CreateWelcomeTab()
        {
            var welcomeTab = new TabPage("Welcome");

            var box = new TextBox();
            box.Multiline = true;
            box.Dock = DockStyle.Fill;

            box.Text =
@"Welcome to AIStudio IDE

Features:
? AI code assistant
? Project explorer
? Debug console
? Model selector
? AI chat integration";

            welcomeTab.Controls.Add(box);

            editorTabs.TabPages.Add(welcomeTab);

            Log("AIStudio started.");
        }

        void LoadPanels()
        {
            try
            {
                foreach (var panel in WindowRegistry.Panels)
                {
                    try
                    {
                        var control = panel.Value();
                        control.Dock = DockStyle.Fill;

                        RoutePanel(panel.Key, control);

                        Log("Loaded panel: " + panel.Key);
                    }
                    catch (Exception ex)
                    {
                        Log("Panel failed: " + panel.Key + " -> " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                Log("Panel registry error: " + ex.Message);
            }
        }

        void RoutePanel(string name, Control control)
        {
            if (name.Contains("Debug") ||
                name.Contains("Task") ||
                name.Contains("Build"))
            {
                AddToolTab(name, control);
                return;
            }

            if (name.Contains("Model") ||
                name.Contains("Architecture") ||
                name.Contains("Agent"))
            {
                AddToolTab(name, control);
                return;
            }

            AddEditorTab(name, control);
        }

        void AddToolTab(string name, Control control)
        {
            foreach (TabPage tab in toolTabs.TabPages)
                if (tab.Text == name)
                    return;

            var newTab = new TabPage(name);
            newTab.Controls.Add(control);

            toolTabs.TabPages.Add(newTab);
        }

        void AddEditorTab(string name, Control control)
        {
            foreach (TabPage tab in editorTabs.TabPages)
                if (tab.Text == name)
                    return;

            var newTab = new TabPage(name);
            newTab.Controls.Add(control);

            editorTabs.TabPages.Add(newTab);
        }

        void ProjectTree_Select(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag == null)
                return;

            var path = e.Node.Tag.ToString();

            if (File.Exists(path))
                OpenFile(path);
        }

        void OpenFile(string path)
        {
            var fileName = Path.GetFileName(path);

            foreach (TabPage tab in editorTabs.TabPages)
            {
                if (tab.Text == fileName)
                {
                    editorTabs.SelectedTab = tab;
                    return;
                }
            }

            var tabPage = new TabPage(fileName);

            var editor = new TextBox();
            editor.Multiline = true;
            editor.Dock = DockStyle.Fill;
            editor.ScrollBars = ScrollBars.Both;
            editor.Font = new System.Drawing.Font("Consolas", 10);

            try
            {
                editor.Text = File.ReadAllText(path);
            }
            catch
            {
                editor.Text = "// Could not load file";
            }

            tabPage.Controls.Add(editor);

            editorTabs.TabPages.Add(tabPage);
            editorTabs.SelectedTab = tabPage;

            Log("Opened file: " + path);
        }

        void Log(string msg)
        {
            try
            {
                debug.Log(msg);
            }
            catch
            {
            }
        }
    }
}