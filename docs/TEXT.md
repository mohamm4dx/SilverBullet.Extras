# Localization, encodings and text transformations

All examples use `SilverBullet.Extras`. Only the XAML example requires a UI framework. For WPF, use modern .NET, not .NET Framework.

## Resource lookup

`LocalizedText` stores the original identity, not a cached translation. A literal never calls a resolver. The default struct is the empty literal. Register a global resolver once at startup or pass an isolated function when different views or tenants need different languages.

```csharp
using SilverBullet.Extras;

LocalizedText note = "Fixed text";
var save = LocalizedText.FromResource("Button.Save", "Save");
string fa = save.Resolve((key, fallback) => key == "Button.Save" ? "ذخیره" : fallback);
var label = LocalizedText.FromResource("Order.Count", "Orders: {0:N0}");
LocalizedText.RegisterResolver((key, fallback) => fallback);
string title = label.WithArgs(42);
string invariant = label.Format(System.Globalization.CultureInfo.InvariantCulture, 42);
```

- `Resolve()`, the explicit string cast, `WithArgs` and `Format` require a resolver for nonempty resource keys. They propagate resolver failures. Invalid composite formatting returns the original template. Use trusted templates.
- `ToString()`, `TrySafeResolve()` and string comparisons use the fallback (or the key if none) for a missing or failing resolver. A resolver returning null or whitespace means **use the fallback**, even if empty. An empty key returns the fallback without lookup. `IsEmpty` describes the key, not the rendered text.
- `LocalizedText` to `LocalizedText` compares kind, key and fallback. Hashes never depend on the language. Comparison with a `string` instead uses ordinal display text. Avoid boxed cross-type comparisons.
- Global registration replaces the previous delegate. Do not capture a window or request in a static delegate. For per-request localization, use `Resolve(resolver)` instead of swapping global state. `ResetResolver()` is intended for teardown.

## WPF and MVVM

Use `ResourceManager` with `.resx` files. For example, put `Button.Save = Save` in `Strings.resx` and `Button.Save = ذخیره` in `Strings.fa.resx`. Pass the generated `Strings.ResourceManager` to the view model, then assign it to the window's `DataContext`.

```csharp
using System.Globalization;
using System.Resources;
using SilverBullet.Extras;

public sealed class EditorViewModel
{
    private CultureInfo _language = CultureInfo.CurrentUICulture;
    public LocalizedTextBinding SaveLabel { get; }

    public EditorViewModel(ResourceManager resources)
    {
        SaveLabel = new LocalizedTextBinding(
            LocalizedText.FromResource("Button.Save", "Save"),
            (key, fallback) => resources.GetString(key, _language) ?? fallback);
    }

    public void ChangeLanguage(string name)
    {
        _language = CultureInfo.GetCultureInfo(name);
        SaveLabel.Refresh();
    }
}
```

```xml
<Button Content="{Binding SaveLabel.Value, Mode=OneWay}" />
```

Call `viewModel.ChangeLanguage("fa-IR")` on the UI thread. `Refresh()` raises `PropertyChanged` for `Value`; it does not change the thread culture or automatically observe culture changes. Refresh each affected binding. No static event holds the view model alive. A supplied resolver runs directly and can throw, for example if the base resource file is missing. Without a per-view resolver, `Value` uses the global safe path.

For a WPF `ResourceDictionary` instead, an application-level resolver can call `Application.Current.TryFindResource(key) as string ?? fallback` on the dispatcher thread. Do not use that resolver from background logging; prefer a per-view resolver when lookup requires UI access.

## Encoding choices

```csharp
using System.Text;
using SilverBullet.Extras;

EncodingCatalog.Register("strict", new UTF8Encoding(false, true), "UTF-8 (strict)");
EncodingCatalog.RegisterGroup("export", "utf-8", "utf-8-bom", "strict");
var options = EncodingCatalog.GetGroup("export")
    .Where(key => EncodingCatalog.TryGet(key, out _))
    .Select(key => new { Key = key, Label = EncodingCatalog.GetDisplayName(key) })
    .ToArray();
if (EncodingCatalog.TryNormalizeKey("UTF8", out var canonical))
    Console.WriteLine(canonical); // utf-8
```

Bind `options` as `ItemsSource`, with `DisplayMemberPath="Label"` and `SelectedValuePath="Key"`. Store the key, not the translated label or the code page. To enforce restrictions, check membership in the selected group after normalization. A missing group yields no keys. **Do not substitute `Filter(null, ...)` for an empty group:** null means all keys.

- Built-in groups: `unicode`, `western`, `legacy-arabic`, `default` and dynamic `all`. Built-ins cannot be replaced. Custom keys and groups are process-wide. Registration order is preserved; missing group members appear on registration. `Changed` runs on the mutating thread after the write. Dispatch refreshes to the UI and unsubscribe when disposed. Treat shared encodings as immutable.
- `Get(null)` and the fallback from a failed `TryGet` use UTF-8 without a BOM. `Get("utf-8-bom")` exposes a preamble; `GetBytes()` does not prepend it. `FindKey` compares only code pages, so both UTF-8 variants map to `utf-8`. Use `TryNormalizeKey` on the stored key to preserve explicit BOM choices.
- `Contains` checks registration, not runtime support. `TryGet` checks availability. `IsValidName` checks resolver names, not catalog membership. Numeric code pages such as `1256`, `CP1256` and aliases are supported subject to provider availability.
- On `net11.0`, first use of the catalog registers `CodePagesEncodingProvider` process-wide. With the `netstandard2.1` asset, the **host** must register it for legacy pages if not already available: `Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);` (reference `System.Text.Encoding.CodePages` if needed). This also applies when using `EncodingResolver` alone before accessing the catalog. Failed loads can be retried after registration.

## Ordered transformations

```csharp
using SilverBullet.Extras;

string output = " ab ۰١ ".TransformString(
    StringTransformation.Trim,
    StringTransformation.Uppercase,
    StringTransformation.AsciiDigits,
    StringTransformation.UrlEncode); // AB%2001
```

The single-step and ordered array overloads preserve null and empty input. Unknown enum values are no-ops. Repetition is intentional: encoding twice escapes percent signs again. Use `UrlEncode` on a single component, not a complete URL; `UrlDecode` leaves `+` intact. HTML decoding is not sanitization. `NormalizeUnicode` applies NFC and can throw for invalid UTF-16. Case changes are invariant. Each enum member has a `DescriptionAttribute` for display.
