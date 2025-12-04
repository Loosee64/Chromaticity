using UnityEngine;

 static public class GameState
{
    public enum State
    {
        Break,
        Place,
        Random
    }

    static public State state;

    static void SetState(State newState)
    {
        state = newState;
    }
}
