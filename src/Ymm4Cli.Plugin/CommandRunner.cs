using System.Globalization;
using System.Windows;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Plugin;
using YukkuriMovieMaker.Settings;
using static System.Globalization.CultureInfo;

namespace Ymm4Cli;

internal static class CommandRunner
{
    public static Action Prepare(Request request, IInputElement target)
    {
        if (!CommandSpec.All.TryGetValue(request.Command!, out var spec))
            throw new ArgumentException($"未知のコマンドです: {request.Command}");

        var command = Enum.Parse<CommandType>(spec.Name);
        var disabled = $"{spec.Name} は現在の状態では実行できません。";
        Action Bind<T>(T value)
        {
            var id = new CommandId<T>(command);
            if (!CommandRegistry.CanExecute(id, value, target))
                throw new InvalidOperationException(disabled);
            return () => CommandRegistry.Execute(id, value, target);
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
                    return () => CommandRegistry.Execute(id, target);
                case ("int", [var n]) when int.TryParse(n, InvariantCulture, out var i):
                    return Bind(i);
                case ("double", [var n]) when double.TryParse(n, NumberStyles.Float, InvariantCulture, out var d) && double.IsFinite(d):
                    return Bind(d);
                case ("TimeSpan", [var t]) when t.Contains(':') && TimeSpan.TryParse(t, InvariantCulture, out var time):
                    return Bind(time);
                case ("bool", [var b]):
                    return Bind(bool.Parse(b));
                case ("Guid", [var guid]):
                    return Bind(Guid.Parse(guid));
                case ("Point", [var x, var y]):
                    return Bind(new Point(Number(x), Number(y)));
                case ("AddItemCommandParameter", [var frame, var layer]):
                    return Bind(new AddItemCommandParameter(int.Parse(frame, InvariantCulture), int.Parse(layer, InvariantCulture)));
                case ("string", [var s]):
                    return Bind(s);
                case ("string[]", [_, ..]):
                    return Bind(args);
                case ("Uri", [var uri]):
                    return Bind(new Uri(uri, UriKind.Absolute));
                case ("Collections.Generic.IEnumerable<string>", [_, ..]):
                    return Bind<IEnumerable<string>>(args);
                case ("AddFileItemCommandParameter", [var f, var l, var group, _, ..]) when request.Type != null:
                    var files = args[3..].Select(path => new FileItemGroup.GroupedFile(Choice<FileGroupType>(group), path));
                    return Bind(new AddFileItemCommandParameter(int.Parse(f, InvariantCulture), int.Parse(l, InvariantCulture), files.ToArray()));
                case ("FileItemGroup.GroupedFile", [var group, var path]):
                    return Bind(new FileItemGroup.GroupedFile(Choice<FileGroupType>(group), path));
                case ("FileItemGroup.GroupedFile", [var path]):
                    return Bind(Find(FileSettings.Default.Groups.FileItems.RecentFiles, file => file.Path, path));
                case ("RecentFile", [var path]):
                    return Bind(Find(FileSettings.Default.Groups.Project.RecentFiles, file => file.Path, path));
                case ("ControlPointVisibility", [var visibility]):
                    return Bind(Choice<ControlPointVisibility>(visibility));
                case ("AreaLayoutPresets", [var area]):
                    return Bind(Choice<AreaLayoutPresets>(area));
                case ("ThumbnailExtension", [var ext]):
                    return Bind(Choice<ThumbnailExtension>(ext));
                case ("DockingLayoutPreset", [var preset]):
                    return Bind(Find(YMMSettings.Default.DockingLayoutPresets, p => p.Name, preset));
                case ("OpenToolWindowCommandArgs", [var tool]):
                    var plugin = Find(PluginLoader.ToolPlugins, p => p.Name, tool);
                    return Bind(new OpenToolWindowCommandArgs(plugin.ViewModelType));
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
