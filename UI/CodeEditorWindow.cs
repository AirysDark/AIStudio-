namespace AIStudio.UI
{
using System;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;

public class CodeEditorWindow : Form
{

    TextBox filePath = new TextBox();
    Button loadButton = new Button();
    Button saveButton = new Button();
    TextBox editor = new TextBox();

    public CodeEditorWindow()
    {

        Text = "AI Code Editor";

        Width = 900;
        Height = 600;

        filePath.Top = 10;
        filePath.Width = 600;

        loadButton.Text = "Load";
        loadButton.Top = 10;
        loadButton.Left = 620;

        saveButton.Text = "Save";
        saveButton.Top = 10;
        saveButton.Left = 700;

        editor.Multiline = true;
        editor.Top = 50;
        editor.Width = 850;
        editor.Height = 480;
        editor.ScrollBars = ScrollBars.Both;

        loadButton.Click += async (s,e)=>{

            var client = new HttpClient();

            var json = "{ \"path\": \"" + filePath.Text + "\" }";

            var content = new StringContent(json,Encoding.UTF8,"application/json");

            var result = await client.PostAsync("http://localhost:5051/read_file",content);

            var response = await result.Content.ReadAsStringAsync();

            editor.Text = response;

        };

        saveButton.Click += async (s,e)=>{

            var client = new HttpClient();

            var json = "{ \"path\": \"" + filePath.Text + "\", \"content\": \"" + editor.Text.Replace("\n","\\n") + "\" }";

            var content = new StringContent(json,Encoding.UTF8,"application/json");

            await client.PostAsync("http://localhost:5051/write_file",content);

        };

        Controls.Add(filePath);
        Controls.Add(loadButton);
        Controls.Add(saveButton);
        Controls.Add(editor);

    }

}
}