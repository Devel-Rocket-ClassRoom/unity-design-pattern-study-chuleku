using System.Collections.Generic;
using DesignPatterns.Command;
using UnityEngine;

public class PopBackCommand : ICommand
{
    private List<int> intList;
    private int valueToRemove;
    private int lastValue;
    public PopBackCommand(List<int> intList, int valueToRemove)
    {
        this.intList = intList;
        this.valueToRemove = valueToRemove;
    }
    public void Execute()
    {
        if (intList.Count > 0)
        {
            lastValue = intList[intList.Count - 1];
            intList.RemoveAt(intList.Count - 1);
        }
    }

    public void Undo()
    {
        intList.Add(lastValue);
    }
}

