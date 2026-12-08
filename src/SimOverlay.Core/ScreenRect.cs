namespace SimOverlay.Core
{
    public struct ScreenRect
    {
        public ScreenRect(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public int X { get; }
        public int Y { get; }
        public int Width { get; }
        public int Height { get; }

        public int Right
        {
            get { return X + Width; }
        }

        public int Bottom
        {
            get { return Y + Height; }
        }

        public bool Intersects(ScreenRect other)
        {
            return X < other.Right && Right > other.X && Y < other.Bottom && Bottom > other.Y;
        }

        public int IntersectionArea(ScreenRect other)
        {
            var left = X > other.X ? X : other.X;
            var top = Y > other.Y ? Y : other.Y;
            var right = Right < other.Right ? Right : other.Right;
            var bottom = Bottom < other.Bottom ? Bottom : other.Bottom;
            if (right <= left || bottom <= top)
            {
                return 0;
            }

            return (right - left) * (bottom - top);
        }

        public override string ToString()
        {
            return string.Format("({0},{1} {2}x{3})", X, Y, Width, Height);
        }
    }
}
