using Godot;
using System;

public static class UnwrapExtension
{
    public static T Unwrap<T>(this GodotObject node)
    {
        if (node is not T target)
        {
            throw new Exception();
        }
        return target;
    }
}
