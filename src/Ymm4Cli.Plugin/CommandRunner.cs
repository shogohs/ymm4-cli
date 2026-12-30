using System.Globalization;
using System.Windows;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Plugin;
using YukkuriMovieMaker.Settings;
using static System.Globalization.CultureInfo;

namespace Ymm4Cli;

internal static class CommandRunner
{
    public static void Execute(Request request, IInputElement target)
    {
        if (!CommandSpec.All.TryGetValue(request.Command!, out var spec))
            throw new ArgumentException($"未知のコマンドです: {request.Command}");

        var command = Enum.Parse<CommandType>(spec.Name);
        var disabled = $"{spec.Name} は現在の状態では実行できません。";
        void Run<T>(T value)
        {
            var id = new CommandId<T>(command);
            if (!CommandRegistry.CanExecute(id, value, target))
                throw new InvalidOperationException(disabled);
            CommandRegistry.Execute(id, value, target);
        }

        var args = request.Arguments;
        foreach (var type in spec.Parameters)
        {
            if (request.Type != null && !string.Equals(request.Type, type, StringComparison.OrdinalIgnoreCase))
                continue;

            switch (type, args)
            {
                case (null, []):
                    var id = new CommandId<NoParameter>(command);
                    if (!CommandRegistry.CanExecute(id, target))
                        throw new InvalidOperationException(disabled);
                    CommandRegistry.Execute(id, target);
                    return;
                case ("int", [var n]) when int.TryParse(n, InvariantCulture, out var i):
                    Run(i);
                    return;
                case ("double", [var n]) when double.TryParse(n, NumberStyles.Float, InvariantCulture, out var d) && double.IsFinite(d):
                    Run(d);
                    return;
                case ("TimeSpan", [var t]) when t.Contains(':') && TimeSpan.TryParse(t, InvariantCulture, out var time):
                    Run(time);
                    return;
                case ("bool", [var b]):
                    Run(bool.Parse(b));
                    return;
                case ("Guid", [var guid]):
                    Run(Guid.Parse(guid));
                    return;
                case ("Point", [var x, var y]):
                    Run(new Point(Number(x), Number(y)));
                    return;
                case ("AddItemCommandParameter", [var frame, var layer]):
                    Run(new AddItemCommandParameter(int.Parse(frame, InvariantCulture), int.Parse(layer, InvariantCulture)));
                    return;
                case ("string", [var s]):
                    Run(s);
                    return;
                case ("string[]", [_, ..]):
                    Run(args);
                    return;
                case ("Uri", [var uri]):
                    Run(new Uri(uri, UriKind.Absolute));
                    return;
                case ("Collections.Generic.IEnumerable<string>", [_, ..]):
                    Run<IEnumerable<string>>(args);
                    return;
                case ("AddFileItemCommandParameter", [var f, var l, var group, _, ..]) when request.Type != null:
                    var files = args[3..].Select(path => new FileItemGroup.GroupedFile(Choice<FileGroupType>(group), path));
                    Run(new AddFileItemCommandParameter(int.Parse(f, InvariantCulture), int.Parse(l, InvariantCulture), files.ToArray()));
                    return;
                case ("FileItemGroup.GroupedFile", [var group, var path]):
                    Run(new FileItemGroup.GroupedFile(Choice<FileGroupType>(group), path));
                    return;
                case ("FileItemGroup.GroupedFile", [var path]):
                    Run(Find(FileSettings.Default.Groups.FileItems.RecentFiles, file => file.Path, path));
                    return;
                case ("RecentFile", [var path]):
                    Run(Find(FileSettings.Default.Groups.Project.RecentFiles, file => file.Path, path));
                    return;
                case ("ControlPointVisibility", [var visibility]):
                    Run(Choice<ControlPointVisibility>(visibility));
                    return;
                case ("AreaLayoutPresets", [var area]):
                    Run(Choice<AreaLayoutPresets>(area));
                    return;
                case ("ThumbnailExtension", [var ext]):
                    Run(Choice<ThumbnailExtension>(ext));
                    return;
                case ("DockingLayoutPreset", [var preset]):
                    Run(Find(YMMSettings.Default.DockingLayoutPresets, p => p.Name, preset));
                    return;
                case ("OpenToolWindowCommandArgs", [var tool]):
                    var plugin = Find(PluginLoader.ToolPlugins, p => p.Name, tool);
                    Run(new OpenToolWindowCommandArgs(plugin.ViewModelType));
                    return;
            }
        }
        throw new ArgumentException($"引数が正しくありません: {spec}");
    }

    static double Number(string text) =>
        double.TryParse(text, NumberStyles.Float, InvariantCulture, out var n) && double.IsFinite(n)
            ? n : throw new ArgumentException($"数値が正しくありません: {text}");

    static T Choice<T>(string text) where T : struct, Enum =>
        Enum.GetNames<T>().Contains(text, StringComparer.OrdinalIgnoreCase)
            ? Enum.Parse<T>(text, true)
            : throw new ArgumentException($"選択肢: {string.Join(", ", Enum.GetNames<T>())}");

    static T Find<T>(IEnumerable<T> items, Func<T, string> key, string name) where T : class =>
        items.SingleOrDefault(item => string.Equals(key(item), name, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"見つかりません: {name}");
}
