using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// One run on the web: it opens in the forest instead of on a menu, waits for the first move, and ends on the page's own card.
/// Also fits the view and the meters to any shape of screen.
public class Run : MonoBehaviour
{
    public static playerController Player;
    static bool over;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        SceneManager.sceneLoaded += (s, m) => New();
        New();
    }
    static void New()
    {
        over = false;
        policeOfficerController.ResetTime();
        Web.Speed = 1;
        Web.Wait();
        new GameObject("Run").AddComponent<Run>();
    }

    public static void Caught(float seconds)
    {
        if (over) return;
        over = true;
        float best = PlayerPrefs.GetFloat("Highscore");
        bool beaten = seconds > best && best > 0;
        if (seconds > best) { PlayerPrefs.SetFloat("Highscore", seconds); PlayerPrefs.Save(); }
        Web.Speed = 0;
        FindAnyObjectByType<Run>().StartCoroutine(Tell(seconds, best, beaten));
    }
    static IEnumerator Tell(float seconds, float best, bool beaten)
    {
        yield return new WaitForSecondsRealtime(.7f);   // long enough to see who did it
        string note = beaten ? "Your best yet" : best > 0 ? "Your best is " + Clock(best) : "";
        Web.Say("over", JsonUtility.ToJson(new End { title = "Caught", score = Clock(seconds), note = note }));
    }
    [Serializable] class End { public string title, score, note; }
    static string Clock(float s) => $"{Mathf.FloorToInt(s / 60)}:{Mathf.FloorToInt(s % 60):00}";

    /// The page's Play again button.
    [UnityEngine.Scripting.Preserve] public void Again() { if (over) SceneManager.LoadScene("MainScene"); }

    Camera cam; CanvasScaler scaler; RectTransform timer, seen, stamina; int w, h; bool touch; float size = 10; Vector4 inset; float settle;

    void Start()
    {
        gameObject.name = "Game";   // the page calls it by this
        cam = Camera.main;
        Player = GameObject.FindGameObjectWithTag("Player").GetComponent<playerController>();
        foreach (var d in FindObjectsByType<devVisibility>(FindObjectsInactive.Include, FindObjectsSortMode.None)) d.gameObject.SetActive(false);
        var canvas = GameObject.FindGameObjectWithTag("Canvas");
        scaler = canvas.GetComponent<CanvasScaler>();
        // The clock's panel hangs from a plain object that can't be laid out, so it moves up to the canvas itself.
        var clock = FindAnyObjectByType<TimeWanted>();
        timer = (RectTransform)clock.transform.parent;
        Vector2 panel = timer.rect.size; float drawn = timer.lossyScale.x / canvas.transform.lossyScale.x;
        timer.SetParent(canvas.transform, false);
        timer.anchorMin = timer.anchorMax = new Vector2(.5f, 1); timer.pivot = new Vector2(.5f, 1);
        timer.sizeDelta = panel * drawn; timer.localScale = Vector3.one;
        clock.timerText.rectTransform.sizeDelta *= drawn; clock.timerText.fontSize *= drawn;   // sized, not shrunk, or its edges go thin
        seen = (RectTransform)canvas.transform.Find("Slider");
        stamina = (RectTransform)canvas.transform.Find("StaminaSlider");
        Pads.Font = clock.timerText.font;
        if (!Controls.Stick)
        {
            Controls.Stick = Pads.AddStick(new Rect(0, 0, .6f, .8f), new Vector2(92, 112), "Move");
            Controls.SprintPad = Pads.AddPad("Sprint", new Vector2(80, 112), 88);
            DontDestroyOnLoad(Pads.Layer.gameObject);
        }
        Fit();
        StartCoroutine(DriveBy());
    }

    /// While the game waits, a patrol car goes by with its lights on, as in the film that led here. It's only scenery: it lets nobody out
    /// and sees nothing, and once the run has begun it drives off and isn't replaced.
    IEnumerator DriveBy()
    {
        var law = FindAnyObjectByType<lawEnforcementManager>();
        yield return null;
        while (Web.Waiting)
        {
            float edge = cam.orthographicSize * cam.aspect + 5, x = -edge * .55f;
            var car = Instantiate(law.CarPrefab, new Vector3(x, 4, 0), Quaternion.identity);
            foreach (var part in car.GetComponents<Behaviour>()) if (part is policeCarController || part is AudioSource || part is NavMeshPlus.Components.NavMeshModifier) part.enabled = false;
            foreach (var c in car.GetComponents<Collider2D>()) c.enabled = false;
            var flash = car.GetComponent<PoliceLightFlasher>(); if (flash) flash.enabled = false;
            var lights = car.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>();
            float t = 0;
            while (x < edge)
            {
                float d = Time.timeScale == 0 && !Web.Waiting ? 0 : Mathf.Min(Time.unscaledDeltaTime, .05f);
                t += d; x += (Web.Waiting ? 3.2f : 10) * d;
                car.transform.position = new Vector3(x, 4, 0);
                foreach (var l in lights) if (l.name != "headlights") l.enabled = (Mathf.FloorToInt(t * 3) % 2 == 0) == (l.name == "redlight");
                yield return null;
            }
            Destroy(car);
            for (float w = 0; w < 1.5f && Web.Waiting; w += Time.unscaledDeltaTime) yield return null;
        }
    }

    void Update()
    {
        if (Web.Waiting && (Controls.Move != Vector2.zero || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))) Web.Go();
        if (Screen.width != w || Screen.height != h || touch != Web.Touch || inset != Web.Inset) Fit();
        else if (settle > 0) { settle = settle < .001f ? 0 : settle * Mathf.Exp(-Time.unscaledDeltaTime * 11); Fit(); }
        cam.orthographicSize = size * Mathf.Lerp(1, 1.45f, Web.Opening);
        if (timer.gameObject.activeSelf == Web.Waiting) timer.gameObject.SetActive(!Web.Waiting);
        Controls.SprintPad.Fill = Player ? Player.Stamina : 0;
    }

    /// About as much forest on any screen: 20 units by 36 on a computer, 19 by 41 on an upright phone.
    void Fit()
    {
        if (h == Screen.height && inset.y > Web.Inset.y) settle += (inset.y - Web.Inset.y) / h;   // the strip has gone: the meters follow it up
        w = Screen.width; h = Screen.height; touch = Web.Touch; inset = Web.Inset;
        float shape = (float)w / h;
        size = shape >= 1 ? Mathf.Min(10, 19 / shape) : 7.8f / shape;   // upright, closer in, or you can hardly find yourself; there's still more to see up and down than on a computer

        // Meters are sized to the screen, not to a 1080p window.
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        float css = Mathf.Min(w, h) / Web.Px;
        float k = Web.Px * Mathf.Clamp(css / 1080f, .42f, 1.1f);
        scaler.scaleFactor = k;
        var i = Web.Inset / k; i.y += settle * h / k;
        Place(timer, new Vector2(.5f, 1), new Vector2(0, -i.y));
        if (touch)
        {
            // Thumbs cover the bottom of the screen, so the meter that matters most goes under the clock. Stamina is drawn round the button that spends it.
            Place(seen, new Vector2(.5f, 1), new Vector2(0, -i.y - 178));
            stamina.gameObject.SetActive(false);
        }
        else
        {
            Place(seen, new Vector2(.5f, 0), new Vector2(0, i.w + 66));
            Place(stamina, new Vector2(1, 0), new Vector2(-i.z - 70, i.w + 206));
            stamina.gameObject.SetActive(true);
        }
    }
    static void Place(RectTransform r, Vector2 edge, Vector2 at)
    {
        r.anchorMin = r.anchorMax = edge;
        r.anchoredPosition = at;
    }
}
