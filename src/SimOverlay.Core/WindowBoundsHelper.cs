using System;
using System.Collections.Generic;
using System.Linq;

namespace SimOverlay.Core
{
    /// <summary>
    /// Multi-monitor aware placement helpers. Keeps restored windows on a visible working area.
    /// </summary>
    public static class WindowBoundsHelper
    {
        public static ScreenRect ClampToWorkingAreas(
            ScreenRect desired,
            IReadOnlyList<ScreenRect> workingAreas,
            int minWidth = 400,
            int minHeight = 300)
        {
            if (workingAreas == null || workingAreas.Count == 0)
            {
                return new ScreenRect(desired.X, desired.Y, Math.Max(desired.Width, minWidth), Math.Max(desired.Height, minHeight));
            }

            var width = Math.Max(desired.Width, minWidth);
            var height = Math.Max(desired.Height, minHeight);
            var candidate = new ScreenRect(desired.X, desired.Y, width, height);

            var bestArea = workingAreas
                .Select(area => new { Area = area, Overlap = candidate.IntersectionArea(area) })
                .OrderByDescending(item => item.Overlap)
                .First();

            var target = bestArea.Overlap > 0
                ? bestArea.Area
                : workingAreas[0];

            // If almost nothing is visible, center on the chosen working area.
            var visibleRatio = bestArea.Overlap / (double)Math.Max(width * height, 1);
            if (visibleRatio < 0.25)
            {
                var centeredX = target.X + Math.Max(0, (target.Width - width) / 2);
                var centeredY = target.Y + Math.Max(0, (target.Height - height) / 2);
                width = Math.Min(width, target.Width);
                height = Math.Min(height, target.Height);
                return new ScreenRect(centeredX, centeredY, width, height);
            }

            width = Math.Min(width, target.Width);
            height = Math.Min(height, target.Height);
            var left = candidate.X;
            var top = candidate.Y;
            if (left < target.X) left = target.X;
            if (top < target.Y) top = target.Y;
            if (left + width > target.Right) left = target.Right - width;
            if (top + height > target.Bottom) top = target.Bottom - height;
            return new ScreenRect(left, top, width, height);
        }
    }
}
