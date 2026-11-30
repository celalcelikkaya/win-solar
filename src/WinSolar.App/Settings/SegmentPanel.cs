using System.Windows;
using System.Windows.Controls;

namespace WinSolar.App.SettingsUi;

/// <summary>
/// One row of segments sized by their text: each gets what its label needs and the spare width is shared evenly, so
/// a long label ("Sunrise and sunset") is not cut off next to short ones. When the row is too narrow anyway, the
/// short segments keep their width and the longest one wraps onto a second line.
/// </summary>
public sealed class SegmentPanel : Panel
{
    private double[] widths = [];

    protected override Size MeasureOverride(Size available)
    {
        var count = InternalChildren.Count;
        if (count == 0) return default;
        var need = new double[count];
        for (var i = 0; i < count; i++)
        {
            InternalChildren[i].Measure(new Size(double.PositiveInfinity, available.Height));
            need[i] = InternalChildren[i].DesiredSize.Width;
        }

        var total = need.Sum();
        var room = double.IsInfinity(available.Width) ? total : available.Width;
        widths = new double[count];
        if (total <= room)
        {
            var extra = (room - total) / count;
            for (var i = 0; i < count; i++) widths[i] = need[i] + extra;
        }
        else
        {
            var widest = Array.IndexOf(need, need.Max());
            for (var i = 0; i < count; i++) widths[i] = need[i];
            widths[widest] = Math.Max(0, room - (total - need[widest]));
        }

        double height = 0;
        for (var i = 0; i < count; i++)
        {
            InternalChildren[i].Measure(new Size(widths[i], available.Height));
            height = Math.Max(height, InternalChildren[i].DesiredSize.Height);
        }

        return new Size(widths.Sum(), height);
    }

    protected override Size ArrangeOverride(Size final)
    {
        double x = 0;
        var scale = widths.Sum() is > 0 and var sum ? final.Width / sum : 1;
        for (var i = 0; i < InternalChildren.Count && i < widths.Length; i++)
        {
            var w = widths[i] * scale;
            InternalChildren[i].Arrange(new Rect(x, 0, w, final.Height));
            x += w;
        }

        return final;
    }
}
