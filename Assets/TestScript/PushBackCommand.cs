using System.Collections.Generic;
using DesignPatterns.Command;
using UnityEditor.Rendering;
using UnityEngine;

public class PushBackCommand : ICommand
{
    private List<int> intList;
    private int valueToadd;
    public PushBackCommand(List<int> intList, int add)
    {
        this.intList = intList;
        this.valueToadd = add;
    }
    public void Execute()
    {
        intList.Add(valueToadd);
    }

    public void Undo()
    {
        if (intList.Count > 0)        {
            intList.RemoveAt(intList.Count - 1);
        }
    }
}

