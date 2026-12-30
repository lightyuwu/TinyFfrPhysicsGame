using Egodystonic.TinyFFR;
using TinyFfrPhysicsGame.Base;

namespace TinyFfrPhysicsGame;

class Program
{
    public static ColorVect RandomColor()
    {
        float hue = Random.Shared.NextSingle() * 360f;

        float chroma = 1f;
        float x = chroma * (1f - MathF.Abs((hue / 60f % 2f) - 1f));

        float r, g, b;

        switch ((int)(hue / 60f))
        {
            case 0: (r, g, b) = (chroma, x, 0f); break;
            case 1: (r, g, b) = (x, chroma, 0f); break;
            case 2: (r, g, b) = (0f, chroma, x); break;
            case 3: (r, g, b) = (0f, x, chroma); break;
            case 4: (r, g, b) = (x, 0f, chroma); break;
            default: (r, g, b) = (chroma, 0f, x); break;
        }

        return new ColorVect(r, g, b);
    }
    
    static void Main()
    {
        using (var window = new GameWindow(1280, 720, "New TinyFFR Window", false))
        {
            var gameProcess = new GameProcess();
            
            window.Run(gameProcess);
        }
    }
}