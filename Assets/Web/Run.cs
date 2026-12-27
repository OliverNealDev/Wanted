using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// One run on the web: it opens in the forest instead of on a menu, waits for the first move, and ends on the page's own card.
public class Run : MonoBehaviour
{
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

    Camera cam; GameObject timer; float size;

    void Start()
    {
        gameObject.name = "Game";   // the page calls it by this
        cam = Camera.main; size = cam.orthographicSize;
        foreach (var d in FindObjectsByType<devVisibility>(FindObjectsInactive.Include, FindObjectsSortMode.None)) d.gameObject.SetActive(false);
        timer = FindAnyObjectByType<TimeWanted>().transform.parent.gameObject;
        // Stamina is placed from the middle of the screen, which puts it off the side of anything narrower than 16:9. The same place, measured from the edge.
        var stamina = (RectTransform)GameObject.FindGameObjectWithTag("Canvas").transform.Find("StaminaSlider");
        float from = stamina.anchorMin.x, y = stamina.anchorMin.y;
        stamina.anchorMin = stamina.anchorMax = new Vector2(1, y);
        stamina.anchoredPosition += new Vector2((from - 1) * 1920, 0);
    }

    void Update()
    {
        if (Web.Waiting && (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))) Web.Go();
        cam.orthographicSize = size * Mathf.Lerp(1, 1.45f, Web.Opening);
        if (timer.activeSelf == Web.Waiting) timer.SetActive(!Web.Waiting);   // the page's strip is over it until then
    }
}
