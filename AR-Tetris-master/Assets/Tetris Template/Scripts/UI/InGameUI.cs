using UnityEngine;
using TMPro;

public class InGameUI : MonoBehaviour
{
    private const float HiddenOffsetY = 450f; // HUD slides up off screen while in the menu

    public TMP_Text score;
    public TMP_Text highScore;
    public TMP_Text scoreLabel;
    public TMP_Text highScoreLabel;
    public TMP_Text nextLabel;

    [Tooltip("Top bar holding the score cards; the board is framed below it.")]
    public RectTransform hud;
    [Tooltip("Frame the next-shape preview is centred in.")]
    public RectTransform nextFrame;
    [Tooltip("Frame the held shape is centred in.")]
    public RectTransform holdFrame;

    public GameObject gameOverPopUp;

    private static readonly Vector3[] Corners = new Vector3[4];
    private GameMode? shownMode;

    // How far the HUD is currently slid away from its resting place.
    public float HudOffsetY => hud != null ? hud.anchoredPosition.y : 0f;

    public void UpdateScoreUI()
    {
        if (GameModes.Current == GameMode.Sprint)
            return; // Update shows lines and time instead
        score.text = Managers.Score.currentScore.ToString();
        highScore.text = Managers.Score.highScore.ToString();
    }

    // Sprint shows lines left and the running time in the two score cards.
    void Update()
    {
        GameMode mode = GameModes.Current;
        if (shownMode != mode)
        {
            shownMode = mode;
            bool sprint = mode == GameMode.Sprint;
            SetLabel(scoreLabel, sprint ? "hud.lines" : "hud.score");
            SetLabel(highScoreLabel, sprint ? "hud.time" : "hud.best");
            if (!sprint && Managers.Score != null)
                UpdateScoreUI();
        }

        if (mode == GameMode.Sprint)
        {
            score.text = Mathf.Min(Managers.Game.linesCleared, GameModes.SprintLines) + "/" + GameModes.SprintLines;
            highScore.text = GameModes.FormatTime(Managers.Game.runTime);
        }
    }

    private static void SetLabel(TMP_Text label, string key)
    {
        if (label != null && label.TryGetComponent(out LocalizedText localized))
            localized.SetKey(key);
    }

    public void InGameUIStartAnimation()
    {
        MoveHud(0f, 0.6f);
    }

    public void InGameUIEndAnimation()
    {
        MoveHud(HiddenOffsetY, 0.3f);
    }

    private void MoveHud(float offsetY, float duration)
    {
        if (hud != null)
            SimpleTween.AnchorPosY(hud, offsetY, duration, true);
    }

    // Viewport rect (0..1) of a preview frame at the HUD's resting place.
    public Rect? FrameViewportRect(RectTransform frame)
    {
        if (frame == null)
            return null;
        // A hidden card (e.g. in AR) means the preview floats in the world instead.
        for (Transform t = frame; t != null && t != hud; t = t.parent)
            if (!t.gameObject.activeSelf)
                return null;

        Canvas canvas = frame.GetComponentInParent<Canvas>(true);
        if (canvas == null)
            return null;

        var canvasRect = (RectTransform)canvas.rootCanvas.transform;
        Rect area = canvasRect.rect;
        frame.GetWorldCorners(Corners);
        Vector3 min = canvasRect.InverseTransformPoint(Corners[0]);
        Vector3 max = canvasRect.InverseTransformPoint(Corners[2]);

        return Rect.MinMaxRect(
            (min.x - area.xMin) / area.width, (min.y - HudOffsetY - area.yMin) / area.height,
            (max.x - area.xMin) / area.width, (max.y - HudOffsetY - area.yMin) / area.height);
    }
}
