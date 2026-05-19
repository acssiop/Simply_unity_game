using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("设置面板")]
    public GameObject SettingPanel;
    [Header("淡入淡出时间")]
    public float fadeDuration = 0.3f;
    [Header("按键")]
    public KeyCode openKey = KeyCode.Escape;

    private CanvasGroup canvasGroup;

    void Update()
    {
        if (Input.GetKeyDown(openKey))
        {
            Toggle();
        }
    }

    void Awake()
    {
        if (SettingPanel != null)
        {
            canvasGroup = SettingPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = SettingPanel.AddComponent<CanvasGroup>();
        }
        SettingPanel.SetActive(false);
    }

    public void Open()
    {
        if (SettingPanel != null)
        {
            StopAllCoroutines();
            StartCoroutine(FadeIn());
        }
    }

    public void Close()
    {
        if (SettingPanel != null)
        {
            StopAllCoroutines();
            StartCoroutine(FadeOut());
        }
    }

    public void Toggle()
    {
        if (SettingPanel != null)
        {
            SettingPanel.SetActive(!SettingPanel.activeSelf);
        }
    }

    IEnumerator FadeIn()
    {
        SettingPanel.SetActive(true);
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 1;
    }

    IEnumerator FadeOut()
    {
        float t = 0;
        float startAlpha = canvasGroup.alpha;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0, t / fadeDuration);
            yield return null;
        }
        SettingPanel.SetActive(false);
    }
}