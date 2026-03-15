using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AIStudio.UI
{
    public static class WindowRegistry
    {
        public static Dictionary<string, Func<Form>> Forms = new Dictionary<string, Func<Form>>()
        {
            { "AICodingAssistantWindow", () => new AICodingAssistantWindow() },
            { "AIPlannerWindow", () => new AIPlannerWindow() },
            { "AITaskManagerWindow", () => new AITaskManagerWindow() },
            { "AutoFixWindow", () => new AutoFixWindow() },
            { "AutomationConsoleWindow", () => new AutomationConsoleWindow() },
            { "BuildConsole", () => new BuildConsole() },
            { "ChatWindow", () => new ChatWindow() },
            { "CodeEditorWindow", () => new CodeEditorWindow() },
            { "DependencyGraphWindow", () => new DependencyGraphWindow() },
            { "DevDashboard", () => new DevDashboard() },
            { "DiffViewerWindow", () => new DiffViewerWindow() },
            { "IDEWindow", () => new IDEWindow() },
            { "MainForm", () => new MainForm() },
            { "MainWindow", () => new MainWindow() },
            { "MemoryViewerWindow", () => new MemoryViewerWindow() },
            { "ProjectVisualizerWindow", () => new ProjectVisualizerWindow() },
            { "RuntimeManagerWindow", () => new RuntimeManagerWindow() },
            { "StreamingChatWindow", () => new StreamingChatWindow() },
        };

        public static Dictionary<string, Func<UserControl>> Panels = new Dictionary<string, Func<UserControl>>()
        {
        };
    }
}