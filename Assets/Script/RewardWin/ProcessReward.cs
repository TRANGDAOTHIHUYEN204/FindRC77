using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ProcessReward : MonoBehaviour
{
    [Header("Images")]
    [SerializeField] private Image baseImage;   // Ảnh gốc, luôn hiển thị, không bị fill
    [SerializeField] private Image fillImage;   // Image riêng nằm đè lên baseImage, dùng để fill
    [SerializeField] private Image levelImage;
    [SerializeField] private RectTransform levelVisual;

    [Header("Sprites")]
    [SerializeField] private Sprite processSprite;
    [SerializeField] private Sprite greenSprite;

    [Header("Timing")]
    [SerializeField] private float delay = 0.3f;
    [SerializeField] private float fillDuration = 0.5f;
    [SerializeField] private float scaleUpDuration = 0.2f;
    [SerializeField] private float scaleDownDuration = 0.15f;

    [Header("Scale")]
    [SerializeField] private float normalScale = 1f;
    [SerializeField] private float scaleUpTarget = 1.2f;

    [Header("Effect Reward")]
    [SerializeField] private GameObject effectReward;
    [SerializeField] private float effectStartScale = 0.5f;
    [SerializeField] private float effectScaleDuration = 0.35f;
    [SerializeField] private float effectFloatDistance = 0.5f;
    [SerializeField] private float effectFloatDuration = 1.2f;

    private Sequence sequence;
    private Sequence effectSequence;
    private Sprite originalLevelSprite;

    private void Awake()
    {
        if (levelImage != null)
            originalLevelSprite = levelImage.sprite;
    }

    public void PlayAnimation(Action onDone = null)
    {
        ResetVisual();

        sequence = DOTween.Sequence();
        sequence.SetUpdate(true);
        sequence.SetLink(gameObject);

        sequence.AppendInterval(delay);

        sequence.Append(
            fillImage.DOFillAmount(1f, fillDuration)
                .SetEase(Ease.Linear)
        );
        
        sequence.Append(
            levelVisual.DOScale(normalScale * scaleUpTarget, scaleUpDuration)
                .SetEase(Ease.OutCubic)
        );

        sequence.AppendCallback(() =>
        {
            levelImage.sprite = greenSprite;
        });

        sequence.Append(
            levelVisual.DOScale(normalScale, scaleDownDuration)
                .SetEase(Ease.InOutSine)
        );

        sequence.OnComplete(() =>
        {
            sequence = null;
            onDone?.Invoke();
        });
    }

    public void PlayEffectReward()
    {
        if (effectReward == null) return;

        KillEffect();

        Transform t = effectReward.transform;
        t.localPosition = new Vector3(0f, 0f, t.localPosition.z);
        t.localScale = Vector3.one * effectStartScale;
        effectReward.SetActive(true);

        effectSequence = DOTween.Sequence()
            .SetUpdate(true)
            .SetTarget(t)
            .SetLink(effectReward);

        effectSequence.Append(
            t.DOScale(1f, effectScaleDuration).SetEase(Ease.OutBack)
        );
        effectSequence.Join(
            t.DOLocalMoveY(effectFloatDistance, effectFloatDuration).SetEase(Ease.OutSine)
        );
        effectSequence.OnComplete(() => effectSequence = null);
    }

    public void HideEffectReward()
    {
        KillEffect();

        if (effectReward == null) return;

        Transform t = effectReward.transform;
        t.localPosition = new Vector3(0f, 0f, t.localPosition.z);
        t.localScale = Vector3.one * effectStartScale;
        effectReward.SetActive(false);
    }

    public void ResetVisual()
    {
        StopAnimation();
        HideEffectReward();
        if (baseImage != null)
            baseImage.enabled = true;
        fillImage.sprite = processSprite;
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        fillImage.fillAmount = 0f;
        if (originalLevelSprite != null)
            levelImage.sprite = originalLevelSprite;

        levelVisual.localScale = Vector3.one * normalScale;
    }

    public void StopAnimation()
    {
        sequence?.Kill();
        sequence = null;
        KillEffect();
    }

    private void KillEffect()
    {
        effectSequence?.Kill();
        effectSequence = null;
    }

    private void OnDisable()
    {
        StopAnimation();
    }
}