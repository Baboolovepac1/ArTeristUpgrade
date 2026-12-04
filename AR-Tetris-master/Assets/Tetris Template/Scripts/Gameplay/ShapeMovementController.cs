using UnityEngine;
using System.Collections;

public class ShapeMovementController : MonoBehaviour {

    // Shapes always turn clockwise as seen by the player. The camera looks along +Z,
    // so a negative angle around Z appears clockwise on screen (and on the AR board).
    private const float ClockwiseDegrees = -90f;

    public Transform rotationPivot;
    public float transitionInterval = 0.8f; // fall delay at score 0, see FallSpeed
    public float fastTransitionInterval ;
    private float lastFall = 0;
    private bool isDropping;

    private float CurrentInterval => isDropping
        ? fastTransitionInterval
        : GameModes.SpeedsUp
            ? FallSpeed.Interval(transitionInterval, Managers.Score.currentScore)
            : transitionInterval;

    public void ShapeUpdate()
    {
        FreeFall();
    }

    public void RotateClockwise()
    {
        transform.RotateAround(rotationPivot.position, Vector3.forward, ClockwiseDegrees);

        if (Managers.Grid.IsValidGridPosition(this.transform))
            Managers.Grid.UpdateGrid(this.transform);
        else // blocked: undo the turn
            transform.RotateAround(rotationPivot.position, Vector3.forward, -ClockwiseDegrees);
    }

    public void MoveHorizontal(Vector2 direction)
    {
        float deltaMovement = (direction.Equals(Vector2.right)) ? 1.0f : -1.0f;

        // Modify position
        transform.position += new Vector3(deltaMovement, 0, 0);

        // Check if it's valid
        if (Managers.Grid.IsValidGridPosition(this.transform))// It's valid. Update grid.
        {
            Managers.Grid.UpdateGrid(this.transform);
        }
        else // It's not valid. revert movement operation.
        {
            transform.position += new Vector3(-deltaMovement, 0, 0);
        }
    }

    public void FreeFall()
    {
        if (Time.time - lastFall >= CurrentInterval)
        {
            // Modify position
            transform.position += Vector3.down;

            Managers.Audio.PlayDropSound();

            // See if valid
            if (Managers.Grid.IsValidGridPosition(this.transform))
            {
                // It's valid. Update grid.
                Managers.Grid.UpdateGrid(this.transform);
            }
            else
            {
                // It's not valid. revert.
                transform.position += new Vector3(0, 1, 0);
                Lock();
            }

            lastFall = Time.time;
        }
    }

    // Soft drop: falls fast but can still be steered.
    public void InstantFall()
    {
        isDropping = true;
    }

    // Hard drop: lands straight away and locks in place.
    public void HardDrop()
    {
        int distance = Managers.Grid.DropDistance(transform);
        transform.position += Vector3.down * distance;
        Managers.Grid.UpdateGrid(transform);
        Managers.Audio.PlayDropSound();
        Haptics.Light();
        Lock();
    }

    private void Lock()
    {
        enabled = false;
        GetComponent<TetrisShape>().enabled = false;
        Managers.Game.currentShape = null;

        // Clear filled lines, then spawn the next shape
        Managers.Grid.PlaceShape();
    }
}
