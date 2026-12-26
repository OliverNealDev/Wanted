using UnityEngine;

/// What the player is asking for, whether by keys or by thumbs.
public static class Controls
{
    public static Stick Stick; public static Pad SprintPad;

    public static Vector2 Move
    {
        get
        {
            var v = Vector2.zero;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v.y += 1;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v.y -= 1;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) v.x -= 1;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) v.x += 1;
            if (v != Vector2.zero) return v;
            return Stick ? Vector2.ClampMagnitude(Stick.Value * 1.5f, 1) : v;   // full speed well before the edge
        }
    }
    public static bool Sprint => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || (SprintPad && SprintPad.Held);
    public static bool Interact => Input.GetKeyDown(KeyCode.E);

    /// With no E to press, a cherry is eaten on touching it, unless there'd be no room for what it gives.
    public static bool EatsByItself => Web.Touch && Run.Player && Run.Player.Stamina < .92f;
}
