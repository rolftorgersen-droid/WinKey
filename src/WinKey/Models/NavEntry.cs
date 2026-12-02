using System.ComponentModel;

namespace WinKey.Models;

/// <summary>Ett val i sidomenyn.</summary>
public sealed class NavEntry(string key, string title, string glyph) : INotifyPropertyChanged
{
    public const string FavoritesKey = "fav";
    public const string RecentKey = "recent";
    public const string AllKey = "all";
    public const string AboutKey = "about";

    public string Key { get; } = key;
    public string Title { get; } = title;
    public string Glyph { get; } = glyph;

    private int _count;
    public int Count
    {
        get => _count;
        set
        {
            if (_count == value) return;
            _count = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CountText)));
        }
    }

    public string CountText => Count > 0 ? Count.ToString() : "";

    public event PropertyChangedEventHandler? PropertyChanged;
}
