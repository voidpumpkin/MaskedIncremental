using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

public static class FindTypeExtension
{

    public static T FindFirstType<[MustBeVariant] T>(this Node node)
    {
        Array<Node> nodes = node.FindChildren("*", typeof(T).Name, true, false);

        if (nodes[0] is T ty)
        {
            return ty;
        }

        return default(T);
    }

    public static List<T> FindManyType<[MustBeVariant] T>(this Node node)
    {
        Array<Node> nodes = node.FindChildren("*", typeof(T).Name, true, false);
        List<T> tyArray = [];

        foreach (Node t_node in nodes)
        {
            if (t_node is T ty)
            {
                tyArray.Add(ty);
            }
        }

        return tyArray;
    }
}
