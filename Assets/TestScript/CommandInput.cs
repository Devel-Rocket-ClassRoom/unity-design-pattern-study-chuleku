using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
namespace DesignPatterns.Command
{
    
public class CommandInput : MonoBehaviour
{
    private InputAction addAction;
    private InputAction deleteAction;
    private InputAction listAction;
    private InputAction undoAction;
    private InputAction redoAction;
    [Header("테스트 설정")]
    [SerializeField] private int numberToAdd = 10;

    private List<int> intList = new List<int>();
    private CommandInvokers invoker = new CommandInvokers();

    private void Awake()
    {
        addAction = InputSystem.actions.FindAction("Player/Add");
        deleteAction = InputSystem.actions.FindAction("Player/Delete");
        listAction = InputSystem.actions.FindAction("Player/List");
        undoAction = InputSystem.actions.FindAction("Player/Undo");
        redoAction = InputSystem.actions.FindAction("Player/Redo");
    }
    private void Start()
    {
        Debug.Log("=== 커맨드 패턴 Undo/Redo 연습 시작 ===");
        PrintList();
    }
    void Update()
    {
        OnInput();
    }
    private void OnEnable()
    {
        addAction?.Enable();
        deleteAction?.Enable();
        listAction?.Enable();
        undoAction?.Enable();
        redoAction?.Enable();
    }
    public void OnInput()
    {
        if(addAction.WasPressedThisFrame())
        {
            ExecutePushBack();
        }
        if(deleteAction.WasPressedThisFrame())
        {
            ExecutePopBack();
        }
        if(listAction.WasPressedThisFrame())
        {
            PrintList();
        }
        if(undoAction.WasPressedThisFrame())
        {
            ExecuteUndo();
        }
        if(redoAction.WasPressedThisFrame())
        {
            ExecuteRedo();
        }
    }

    private void PrintList()
    {
        Debug.Log($"현재 리스트: [{string.Join(", ", intList)}] (개수: {intList.Count})");
    }
     private void ExecutePushBack()
    {
        var command = new PushBackCommand(intList, numberToAdd);
        invoker.ExecuteCommand(command);
    }

    private void ExecutePopBack()
    {
        if (intList.Count > 0)
        {
            var command = new PopBackCommand(intList, intList[intList.Count - 1]);
            invoker.ExecuteCommand(command);
        }
    }

    private void ExecuteUndo()
    {
        if (invoker.CanUndo())
        {
            invoker.Undo();
            Debug.Log("<color=magenta>Undo</color>");
            PrintList();
        }
        else
        {
            Debug.LogWarning("Undo할 명령이 없습니다!");
        }
    }

    private void ExecuteRedo()
    {
        if (invoker.CanRedo())
        {
            invoker.Redo();
            Debug.Log("<color=magenta>Redo</color>");
            PrintList();
        }
        else
        {
            Debug.LogWarning("Redo할 명령이 없습니다!");
        }
    }
}
}
