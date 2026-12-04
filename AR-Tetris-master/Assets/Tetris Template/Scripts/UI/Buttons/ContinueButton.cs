using UnityEngine;

public class ContinueButton : MonoBehaviour
{
    public ARController AR;

    public void OnClickPlayButton()
    {
        Managers.Audio.PlayUIClick();

        // No active game yet: let the player pick a difficulty first.
        if (Managers.Game.blockHolder.childCount == 0)
            Managers.UI.popUps.ActivateDifficultyPopUp();
        else
            Managers.Game.SetState(typeof(GamePlayState));
    }

    public void OnClickContinueButton()
    {
        StartWithDifficulty(0, GameMode.Classic);
    }

    public void OnClickContinueHardButton()
    {
        StartWithDifficulty(1, GameMode.Classic);
    }

    public void OnClickSprintButton()
    {
        StartWithDifficulty(0, GameMode.Sprint);
    }

    public void OnClickZenButton()
    {
        StartWithDifficulty(0, GameMode.Zen);
    }

    // AR: the first press places the board, the next one picks a mode (or resumes a paused game).
    public void AROnClickContinueButton()
    {
        if (AR.ARObject == null)
        {
            AR.OnClick_PlaceObject();
            return;
        }

        if (Managers.Game.blockHolder.childCount == 0 && Managers.UI.popUps.difficultyPopUp != null)
        {
            Managers.Audio.PlayUIClick();
            Managers.UI.popUps.ActivateDifficultyPopUp();
        }
        else
        {
            Managers.Audio.PlayUIClick();
            Managers.Game.SetState(typeof(GamePlayState));
        }
    }

    private void StartWithDifficulty(int difficulty, GameMode mode)
    {
        Managers.UI.popUps.DeactivateDifficultyPopUp();
        Managers.Audio.PlayUIClick();
        GameManager.difficulty = difficulty;
        GameModes.Current = mode;
        Managers.Game.SetState(typeof(GamePlayState));

        // On a fresh game the preview is created only after the camera zoom finishes.
        SpawnManager.SetPreviewsVisible(true);
    }
}
