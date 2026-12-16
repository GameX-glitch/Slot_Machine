using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class Reel : MonoBehaviour
{
    [SerializeField] private RectTransform strip;
    [SerializeField] private Image[] symbolImages;
    [SerializeField] private float symbolHeight = 150f;
    [SerializeField] private float restY = 150f;
    [SerializeField] private float spinSpeed = 1800f;

    private SymbolData[] allSymbols;

    public bool IsSpinning { get; private set; }
    public SymbolData MiddleSymbol { get; private set; }

    public void Init(SymbolData[] symbols)
    {
        allSymbols = symbols;
        strip.anchoredPosition = new Vector2(0f, restY);

        for (int i = symbolImages.Length - 1; i >= 0; i--)
        {
            SymbolData symbol = RandomFiller();
            symbolImages[i].sprite = symbol.sprite;
            if (i == 2) MiddleSymbol = symbol;
        }
    }

    public IEnumerator Spin(float duration, SymbolData result)
    {
        IsSpinning = true;

        // Phase 1: fast constant scrolling
        float elapsed = 0f;
        while (elapsed < duration)
        {
            yield return ScrollOneStep(RandomFiller(), spinSpeed);
            elapsed += symbolHeight / spinSpeed;
        }

        // Phase 2: feed the result in, so it lands in slot 2 after 3 shifts
        yield return ScrollOneStep(result, spinSpeed);
        yield return ScrollOneStep(RandomFiller(), spinSpeed * 0.6f);
        yield return ScrollOneStep(RandomFiller(), spinSpeed * 0.3f, true);

        MiddleSymbol = result;
        IsSpinning = false;
    }

    private IEnumerator ScrollOneStep(SymbolData newTopSymbol, float speed, bool eased = false)
    {
        float travelTime = symbolHeight / speed;
        if (eased) travelTime = 0.35f;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / travelTime;
            float progress = Mathf.Clamp01(t);
            if (eased) progress = 1f - Mathf.Pow(1f - progress, 3f);

            strip.anchoredPosition = new Vector2(0f, restY - symbolHeight * progress);
            yield return null;
        }

        // Reset and shift sprites down one slot (visually seamless)
        strip.anchoredPosition = new Vector2(0f, restY);
        for (int i = symbolImages.Length - 1; i > 0; i--)
            symbolImages[i].sprite = symbolImages[i - 1].sprite;
        symbolImages[0].sprite = newTopSymbol.sprite;
    }

    private SymbolData RandomFiller()
    {
        return allSymbols[Random.Range(0, allSymbols.Length)];
    }
}