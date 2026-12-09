
using UnityEngine;


public abstract class GameStateBase
{
    // Stores a reference to the main GameCon controller
    protected GameCon controller;

    public GameObject ItemUI;

    public void Initialize(GameCon controller, GameObject ui)
    {
        this.controller = controller;
        this.ItemUI = ui;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();
}

public class GAMEPLAY : GameStateBase
{
    public override void Enter()
    {
        //game speed
        Time.timeScale = 1.0f;

        // // Hides the inventory UI during gameplay.
        ItemUI.SetActive(false);
    }

    public override void Update()
    {
        //changes game state to pause when the enter is pressed
        if (Input.GetKeyDown(KeyCode.Return))
        {
            controller.ChangeState(controller.PAUSE);
        }
    }

    public override void Exit()
    {
    }
}

public class PAUSE : GameStateBase
{
    public override void Enter()
    {
        //pauses game 
        Time.timeScale = 0.0f;

        //shows UI
        ItemUI.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public override void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            controller.ChangeState(controller.GAMEPLAY);
        }
    }

    public override void Exit()
    {
    }
}

public class GameCon : MonoBehaviour
{
    public GAMEPLAY GAMEPLAY { get; private set; }
    public PAUSE PAUSE { get; private set; }

    public GameStateBase currentState { get; private set; }

    [SerializeField] private GameObject ItvMen;

    void Start()
    {
        // Check if the UI has been assigned
        //if (ItvMen == null)
       // {
       //     Debug.LogError("Hello");
       //     return;
       // }

        GAMEPLAY = new GAMEPLAY();
        PAUSE = new PAUSE();

        GAMEPLAY.Initialize(this, ItvMen);
        PAUSE.Initialize(this, ItvMen);

        // Starts the game in the gameplay state.
        ChangeState(GAMEPLAY);
    }

    void Update()
    {
        // Updates the current state if one exists.
        currentState?.Update();
    }

    public void ChangeState(GameStateBase newState)
    {
        // Stops if the new state is invalid or already active.
        if (newState == null || newState == currentState) return;

        currentState?.Exit();

        // Changes the current state.
        currentState = newState;


        currentState.Enter();
    }
}
