using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum AppState { Exploring, ViewingInfo, Paused }
    public AppState CurrentState { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;

        CurrentState = AppState.Exploring; // Start the game in exploring mode
    }

    public void ChangeState(AppState newState)
    {
        CurrentState = newState;
    }
}