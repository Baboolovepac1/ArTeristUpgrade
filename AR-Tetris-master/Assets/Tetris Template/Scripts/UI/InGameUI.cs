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

    // How far the HUD is currently slid away from its resting place.
    public float HudOffsetY => hud != null ? hud.anchoredPosition.y : 0f;

    public void UpdateScoreUI()
    {
        score.text = Managers.Score.currentScore.ToString();
        highScore.text = Managers.Score.highScore.ToString();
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
        if (frame == null || !frame.gameObject.activeSelf)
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
