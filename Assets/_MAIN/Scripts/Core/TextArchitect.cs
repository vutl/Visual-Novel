using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class TextArchitect
{
    private TextMeshProUGUI tmpro_ui;
    private TextMeshPro tmpro_world;
    public TMP_Text tmpro => tmpro_ui != null ? tmpro_ui : tmpro_world;
    private readonly Vector4 baseMargin;
    private Vector4 runtimeMarginOffset = new Vector4(0f, 0f, 220f, 0f);

    public string currentText => tmpro.text;
    public string targetText { get; private set; } = "";
    public string preText { get; private set; } = "";
    private int preTextLength = 0;

    public string fullTargetText => preText + targetText;

    public enum BuildMethod { instant, typewriter, fade }
    public BuildMethod buildMethod = BuildMethod.typewriter;

    public Color textColor { get { return tmpro.color; } set { tmpro.color = value; } }

    public float speed { get { return baseSpeed * speedMultiplier; } set { speedMultiplier = value; } }
    private const float baseSpeed = 1;
    private float speedMultiplier = 1;

    public int charactersPerCycle { get { return speed <= 2f ? characterMultiplier : speed <= 2.5f ? characterMultiplier * 2 : characterMultiplier * 3; } }
    private int characterMultiplier = 1;
    public bool hurryUp = false;

    public TextArchitect(TextMeshProUGUI tmpro_ui)
    {
        this.tmpro_ui = tmpro_ui;
        baseMargin = tmpro.margin;
    }
    public TextArchitect(TextMeshPro tmpro_world)
    {
        this.tmpro_world = tmpro_world;
        baseMargin = tmpro.margin;
    }

    /// <summary>
    /// Starts building the text in the TextMeshPro component.
    /// If the text is empty, it will not change the current text.
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    public Coroutine Build(string text)
    {
        ApplyConfiguredMargin();
        preText = "";
        targetText = text;

        Stop();

        buildProcess = tmpro.StartCoroutine(Building());
        return buildProcess;
    }

    /// <summary>
    /// Appends text to the current text in the TextMeshPro component.
    /// If the text is empty, it will not change the current text.
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    public Coroutine Append(string text)
    {
        ApplyConfiguredMargin();
        preText = tmpro.text;
        targetText = text;

        Stop();

        buildProcess = tmpro.StartCoroutine(Building());
        return buildProcess;
    }

    private Coroutine buildProcess = null;
    public bool isBuilding => buildProcess != null;

    public void Stop()
    {
        if (!isBuilding)
            return;
        tmpro.StopCoroutine(buildProcess);
        buildProcess = null;
    }

    IEnumerator Building()
    {
        Prepare();

        switch (buildMethod)
        {
            case BuildMethod.typewriter:
                yield return Build_Typewriter();
                break;
            case BuildMethod.fade:
                yield return Build_Fade();
                break;
        }

        OnComplete();

    }
    private void OnComplete()
    {
        buildProcess = null;
        hurryUp = false;
    }

    public void ForceComplete()
    {
        switch (buildMethod)
        {
            case BuildMethod.typewriter:
                tmpro.maxVisibleCharacters = tmpro.textInfo.characterCount;
                break;
            case BuildMethod.fade:
                tmpro.ForceMeshUpdate();
                break;
        }
        Stop();
        OnComplete();
    }

    public List<string> Paginate(string text, bool append = false)
    {
        string safeText = text ?? "";
        string prefix = append ? currentText : "";
        if (safeText.Length == 0)
            return new List<string> { prefix };

        string originalText = tmpro.text;
        int originalMaxVisibleCharacters = tmpro.maxVisibleCharacters;
        TextOverflowModes originalOverflowMode = tmpro.overflowMode;
        int originalPageToDisplay = tmpro.pageToDisplay;
        Vector4 originalMargin = tmpro.margin;

        List<string> pages = new List<string>();
        string remainingText = safeText;
        bool firstPage = true;

        ApplyConfiguredMargin();
        tmpro.overflowMode = TextOverflowModes.Page;
        tmpro.pageToDisplay = 1;
        tmpro.maxVisibleCharacters = int.MaxValue;

        while (remainingText.Length > 0)
        {
            string pagePrefix = firstPage ? prefix : "";
            int fitCount = FindLargestFittingCharacterCount(pagePrefix, remainingText);

            if (fitCount <= 0)
            {
                fitCount = Mathf.Min(remainingText.Length, 1);
            }

            int splitIndex = FindNaturalBreakIndex(remainingText, fitCount);
            if (splitIndex <= 0)
                splitIndex = fitCount;

            string pageChunk = remainingText.Substring(0, splitIndex).TrimEnd();
            if (pageChunk.Length == 0)
            {
                splitIndex = fitCount;
                pageChunk = remainingText.Substring(0, splitIndex);
            }

            pages.Add(pagePrefix + pageChunk);
            remainingText = remainingText.Substring(splitIndex).TrimStart();
            firstPage = false;
        }

        tmpro.text = originalText;
        tmpro.maxVisibleCharacters = originalMaxVisibleCharacters;
        tmpro.overflowMode = originalOverflowMode;
        tmpro.pageToDisplay = originalPageToDisplay;
        tmpro.margin = originalMargin;
        tmpro.ForceMeshUpdate();

        return pages;
    }

    private void ApplyConfiguredMargin()
    {
        tmpro.margin = baseMargin + runtimeMarginOffset;
    }

    private int FindLargestFittingCharacterCount(string prefix, string remainingText)
    {
        int low = 1;
        int high = remainingText.Length;
        int bestFit = 0;

        while (low <= high)
        {
            int mid = (low + high) / 2;
            string candidate = prefix + remainingText.Substring(0, mid);

            if (FitsInSinglePage(candidate))
            {
                bestFit = mid;
                low = mid + 1;
            }
            else
            {
                high = mid - 1;
            }
        }

        return bestFit;
    }

    private bool FitsInSinglePage(string candidate)
    {
        tmpro.text = candidate;
        tmpro.ForceMeshUpdate();

        return tmpro.textInfo.pageCount <= 1;
    }

    private int FindNaturalBreakIndex(string text, int maxLength)
    {
        if (maxLength >= text.Length)
            return text.Length;

        int lowerBound = Mathf.Max(1, maxLength - Mathf.Min(80, maxLength / 3));

        for (int i = maxLength; i >= lowerBound; i--)
        {
            if (IsPreferredBreakChar(text[i - 1]))
                return i;
        }

        for (int i = maxLength; i >= lowerBound; i--)
        {
            if (char.IsWhiteSpace(text[i - 1]))
                return i;
        }

        return maxLength;
    }

    private bool IsPreferredBreakChar(char c)
    {
        return c == '.' || c == '!' || c == '?' || c == ',' || c == ';' || c == ':' || c == '…';
    }

    private void Prepare()
    {
        switch (buildMethod)
        {
            case BuildMethod.instant:
                Prepare_Instant();
                break;
            case BuildMethod.typewriter:
                Prepare_Typewriter();
                break;
            case BuildMethod.fade:
                Prepare_Fade();
                break;
        }
    }

    private void Prepare_Instant()
    {
        tmpro.color = tmpro.color;
        tmpro.text = fullTargetText;
        tmpro.ForceMeshUpdate();
        tmpro.maxVisibleCharacters = tmpro.textInfo.characterCount;
    }

    private void Prepare_Typewriter()
    {
        tmpro.color = tmpro.color;
        tmpro.maxVisibleCharacters = 0;
        tmpro.text = preText;
        if (preText != "")
        {
            tmpro.ForceMeshUpdate();
            tmpro.maxVisibleCharacters = tmpro.textInfo.characterCount;
        }

        tmpro.text += targetText;
        tmpro.ForceMeshUpdate();
    }

    private void Prepare_Fade()
    {
        tmpro.text = preText;
        if (preText != "")
        {
            tmpro.ForceMeshUpdate();
            preTextLength = tmpro.textInfo.characterCount;
        }
        else
            preTextLength = 0;

        tmpro.text += targetText;
        tmpro.maxVisibleCharacters = int.MaxValue;
        tmpro.ForceMeshUpdate();

        TMP_TextInfo textInfo = tmpro.textInfo;

        Color colorVisible = new Color(textColor.r, textColor.g, textColor.b, 1);
        Color colorHidden = new Color(textColor.r, textColor.g, textColor.b, 0);

        Color32[] vertexColors = textInfo.meshInfo[textInfo.characterInfo[0].materialReferenceIndex].colors32;

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
            if (!charInfo.isVisible)
            {
                continue;
            }
            if (i < preTextLength)
                {
                    for (int v = 0; v < 4; v++)
                    {
                        vertexColors[charInfo.vertexIndex + v] = colorVisible;
                    }
                }
            else
            {
                for (int v = 0; v < 4; v++)
                {
                    vertexColors[charInfo.vertexIndex + v] = colorHidden;
                }
            }

            tmpro.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
        }

    }
    private IEnumerator Build_Typewriter()
    {
        while (tmpro.maxVisibleCharacters < tmpro.textInfo.characterCount)
        {
            tmpro.maxVisibleCharacters += hurryUp ? charactersPerCycle * 5 : charactersPerCycle;
            
            yield return new WaitForSecondsRealtime(0.015f / speed);
        }
    }

    private IEnumerator Build_Fade()
    {
        int minRange = preTextLength;
        int maxRange = minRange + 1;
        byte alphaThreshold = 15;

        TMP_TextInfo textInfo = tmpro.textInfo;

        Color32[] vertexColors = textInfo.meshInfo[textInfo.characterInfo[0].materialReferenceIndex].colors32;
        float[] alphas = new float[textInfo.characterCount];

        while (true)
        {
            float fadeSpeed = ((hurryUp ? charactersPerCycle * 5 : charactersPerCycle) * speed) * 4f;

            for (int i = minRange; i < maxRange; i++)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
                if (!charInfo.isVisible)
                {
                    continue;
                }
                int vertexIndex = textInfo.characterInfo[i].vertexIndex;
                alphas[i] += Mathf.MoveTowards(alphas[i], 255, fadeSpeed);

                for (int v = 0; v < 4; v++)
                {
                    vertexColors[charInfo.vertexIndex + v].a = (byte)alphas[i];
                }

                if (alphas[i] >= 255)
                {
                    minRange++;
                }
            }
            tmpro.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

            bool lastCharacterIsInvisible = !textInfo.characterInfo[maxRange - 1].isVisible;
            if (alphas[maxRange - 1] > alphaThreshold || lastCharacterIsInvisible)
            {
                if (maxRange < textInfo.characterCount)
                {
                    maxRange++;
                }
                else if (alphas[maxRange - 1] >= 255 || lastCharacterIsInvisible)
                {
                    break;
                }
            }
            yield return new WaitForEndOfFrame();
        }
    }
}
