using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace SimpleEventChannels
{
    public class EventChannelScriptGenerator : ScriptableWizard
    {
        [Tooltip("Unique name of the event raised on this channel.")]
        [SerializeField] private string eventName = "EventName";

        [Tooltip("Optional arguments passed with the event.")]
        [SerializeField] private List<EventArgument> arguments = new();

        private const string DefaultNamespace = "SimpleEventChannels.Events";

        [MenuItem("Assets/Create/SimpleEventChannels/EventChannel Script", false, 80)]
        private static void Open()
        {
            DisplayWizard<EventChannelScriptGenerator>("Create EventChannel Script", "Create");
        }

        [System.Serializable]
        private class EventArgument
        {
            [field: SerializeField] public string ArgumentType = "object";
            [field: SerializeField] public string ArgumentName = "Arg1";
        }

        private void OnWizardUpdate()
        {
            helpString = "Creates a C# script containing an Event struct and matching EventChannel ScriptableObject.";
            errorString = string.IsNullOrWhiteSpace(eventName)
                ? "Type name cannot be empty."
                : GetInvalidNameError(eventName);

            isValid = string.IsNullOrWhiteSpace(errorString);
        }

        private void OnWizardCreate()
        {
            string cleanName = CleanTypeName(eventName.Trim());
            string fileName = cleanName + "EventChannel.cs";

            string folderPath = GetSelectedFolderPath();
            string fullPath = AssetDatabase.GenerateUniqueAssetPath(Path.Combine(folderPath, fileName));

            File.WriteAllText(fullPath, GenerateScript(cleanName, arguments), Encoding.UTF8);
            AssetDatabase.Refresh();

            MonoScript script = AssetDatabase.LoadAssetAtPath<MonoScript>(fullPath);
            if (script != null)
            {
                Selection.activeObject = script;
            }

            Debug.Log($"Created Event Channel script at: {fullPath}");
        }

        private static string GenerateScript(string name, List<EventArgument> arguments)
        {
            string eventName = name + "Event";
            string channelName = name + "EventChannel";
            string fileHeader = $"using UnityEngine;\n\nnamespace {DefaultNamespace}\n{{\n";

            string body = $"    public struct {eventName} : IEvent\n    {{\n";

            if (arguments.Count > 0)
            {            
                foreach (EventArgument eventArgument in arguments)
                {
                    body += $"        public {eventArgument.ArgumentType} {eventArgument.ArgumentName} {{ get; }}\n";
                }

                body += $"        public {eventName}(";
                
                for (int i = 0; i < arguments.Count; i++)
                {
                    EventArgument eventArgument = arguments[i];
                    body += $"{eventArgument.ArgumentType} {eventArgument.ArgumentName}";

                    if (i >= arguments.Count - 1) break;

                    body += ", ";
                }

                body += $")\n        {{\n";
                
                foreach (EventArgument eventArgument in arguments)
                {
                    body += $"            this.{eventArgument.ArgumentName} = {eventArgument.ArgumentName};\n";
                }

                body += $"        }}\n";
            }

            body += $"    }}\n\n\n    [CreateAssetMenu(\n        fileName = \"{name} EventChannel\",\n        menuName = \"SimpleEventChannels/EventChannels/{name} EventChannel\"\n    )]\n    public class {channelName} : EventChannel<{eventName}>\n    {{\n\n    }}\n}}\n";

            return fileHeader + body;
        }

        private static string GetSelectedFolderPath()
        {
            string path = "Assets";

            foreach (Object obj in Selection.GetFiltered(typeof(Object), SelectionMode.Assets))
            {
                path = AssetDatabase.GetAssetPath(obj);
                
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    path = Path.GetDirectoryName(path);
                }

                if (!string.IsNullOrEmpty(path) && AssetDatabase.IsValidFolder(path))
                {
                    return path.Replace("\\", "/");
                }
            }

            return path;
        }

        private static string GetInvalidNameError(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return "Type name cannot be empty.";
            }

            if (!char.IsLetter(input[0]) && input[0] != '_')
            {
                return "Type name must start with a letter or underscore.";
            }

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (!(char.IsLetterOrDigit(c) || c == '_'))
                {
                    return "Type name can contain only letters, digits, and underscores.";
                }
            }

            return string.Empty;
        }

        private static string CleanTypeName(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            var builder = new StringBuilder(input.Length);

            foreach (char c in input)
            {
                if (char.IsLetterOrDigit(c) || c == '_')
                {
                    builder.Append(c);
                }
            }

            if (builder.Length > 0 && !char.IsLetter(builder[0]) && builder[0] != '_')
            {
                builder.Insert(0, '_');
            }

            return builder.ToString();
        }
    }
}

