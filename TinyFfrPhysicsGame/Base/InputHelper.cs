using System.Numerics;
using Egodystonic.TinyFFR;
using Egodystonic.TinyFFR.Environment;
using Egodystonic.TinyFFR.Environment.Input;

namespace TinyFfrPhysicsGame.Base;

public class InputHelper : IDisposable
{
    private bool _disposed = false;
    private ApplicationLoop _appLoop;
    public ILatestInputRetriever InputRetriever { get; }
    internal InputHelper(ApplicationLoop appLoop)
    {
        InputRetriever = appLoop.Input;
        _appLoop = appLoop;
    }

    public int GetAxis(KeyboardOrMouseKey positive, KeyboardOrMouseKey negative)
    {
        var negativePressed = IsKeyDown(negative) ? 1 : 0;
        var positivePressed = IsKeyDown(positive) ? 1 : 0;
        
        // key(d) - key(a) makes d return 1, and a return -1.
        return positivePressed - negativePressed;
    }

    public bool IsKeyDown(KeyboardOrMouseKey key)
    {
        if(_disposed)
            throw new ApplicationException("The input helper has been disposed.");
        
        return _appLoop.Input.KeyboardAndMouse.KeyIsCurrentlyDown(key);
    }
    
    public bool WasKeyReleased(KeyboardOrMouseKey key)
    {
        if(_disposed)
            throw new ApplicationException("The input helper has been disposed.");
        
        return _appLoop.Input.KeyboardAndMouse.KeyWasReleasedThisIteration(key);
    }
    
    public bool WasKeyPressed(KeyboardOrMouseKey key)
    {
        if(_disposed)
            throw new ApplicationException("The input helper has been disposed.");
        
        return _appLoop.Input.KeyboardAndMouse.KeyWasPressedThisIteration(key);
    }

    public XYPair<int> GetMousePosition()
    {
        if (_disposed)
            throw new ApplicationException("The input helper has been disposed.");

        return _appLoop.Input.KeyboardAndMouse.MouseCursorPosition;
    }
    
    public XYPair<int> GetMouseDelta()
    {
        if(_disposed)
            throw new ApplicationException("The input helper has been disposed.");

        return _appLoop.Input.KeyboardAndMouse.MouseCursorDelta;
    }

    public void Dispose()
    {
        _disposed = true;
    }
}