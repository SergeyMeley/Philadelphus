using global::Avalonia;
using global::Avalonia.Labs.Gif;
using global::Avalonia.Styling;

namespace Philadelphus.Presentation.Avalonia.Controls
{
    public sealed class ThemedGif : GifImage
    {
        private const string DefaultLightFolder = "/Assets/Animations/light";
        private const string DefaultDarkFolder = "/Assets/Animations/dark";

        public static readonly StyledProperty<string?> AnimationProperty =
            AvaloniaProperty.Register<ThemedGif, string?>(nameof(Animation));

        public static readonly StyledProperty<string> LightFolderProperty =
            AvaloniaProperty.Register<ThemedGif, string>(nameof(LightFolder), DefaultLightFolder);

        public static readonly StyledProperty<string> DarkFolderProperty =
            AvaloniaProperty.Register<ThemedGif, string>(nameof(DarkFolder), DefaultDarkFolder);

        public string? Animation
        {
            get => GetValue(AnimationProperty);
            set => SetValue(AnimationProperty, value);
        }

        public string LightFolder
        {
            get => GetValue(LightFolderProperty);
            set => SetValue(LightFolderProperty, value);
        }

        public string DarkFolder
        {
            get => GetValue(DarkFolderProperty);
            set => SetValue(DarkFolderProperty, value);
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            UpdateSource();
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == AnimationProperty
                || change.Property == LightFolderProperty
                || change.Property == DarkFolderProperty
                || change.Property.Name == nameof(ActualThemeVariant))
            {
                UpdateSource();
            }
        }

        private void UpdateSource()
        {
            if (string.IsNullOrWhiteSpace(Animation))
            {
                Source = null!;
                return;
            }

            var folder = ActualThemeVariant == ThemeVariant.Dark
                ? DarkFolder
                : LightFolder;
            var resourcePath = $"{folder.TrimEnd('/')}/{Animation}.gif";
            var assemblyName = typeof(ThemedGif).Assembly.GetName().Name;
            Source = new Uri($"avares://{assemblyName}{resourcePath}", UriKind.Absolute);
        }
    }
}
