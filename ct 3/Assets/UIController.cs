using UnityEngine;

public class UIController : MonoBehaviour
{
    public GameController Game;

    public void OnLeft() => Game.ChooseLeft();
    public void OnRight() => Game.ChooseRight();
    public void OnUndo() => Game.Undo();
}
