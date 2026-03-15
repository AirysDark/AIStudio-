namespace AIStudio.Core
{

using System;
using System.IO;
using System.Windows.Forms;

public class ProjectExplorer : Form
{

    TreeView tree = new TreeView();

    public ProjectExplorer()
    {
        Text = "Project Explorer";
        Width = 300;
        Height = 600;

        tree.Dock = DockStyle.Fill;

        LoadProject();

        Controls.Add(tree);
    }

    void LoadProject()
    {
        string root = Directory.GetCurrentDirectory();

        var rootNode = new TreeNode(root);

        BuildTree(rootNode, root);

        tree.Nodes.Add(rootNode);
    }

    void BuildTree(TreeNode node, string path)
    {
        foreach (var dir in Directory.GetDirectories(path))
        {
            var n = new TreeNode(Path.GetFileName(dir));
            BuildTree(n, dir);
            node.Nodes.Add(n);
        }

        foreach (var file in Directory.GetFiles(path))
        {
            node.Nodes.Add(new TreeNode(Path.GetFileName(file)));
        }
    }
}

}