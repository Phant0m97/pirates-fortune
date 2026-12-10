using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Single-player first-person exploration and melee slice for the tropical showcase.</summary>
[RequireComponent(typeof(CharacterController))]
public sealed class PirateAdventureController : MonoBehaviour
{
    public Transform view;
    public float walkSpeed = 4.3f, sprintSpeed = 6.4f, jumpHeight = 1.25f, lookSensitivity = 2.2f;
    CharacterController motor;
    float pitch, verticalSpeed, health = 100, stamina = 100, attackCooldown, messageTime;
    string message = "Find the lookout and ask about the missing caches.";
    bool blocking, cursorLocked = true;
    int caches;
    bool questStarted, questComplete;
    TransportSloop boat;

    public static PirateAdventureController Player { get; private set; }
    public int Caches => caches;
    public bool QuestStarted => questStarted;
    public bool QuestComplete => questComplete;

    void Awake()
    {
        Player = this; motor = GetComponent<CharacterController>();
        caches = PlayerPrefs.GetInt("PF_Caches", 0);
        questStarted = PlayerPrefs.GetInt("PF_Quest", 0) == 1;
        questComplete = PlayerPrefs.GetInt("PF_QuestComplete", 0) == 1;
        SetCursor(true);
    }

    void Update()
    {
        if (Pressed(Key.Escape)) SetCursor(!cursorLocked);
        if (!cursorLocked || view == null) return;
        Look();
        if (boat != null)
        {
            if (Pressed(Key.E)) Disembark();
            else boat.Drive(ReadMove());
            return;
        }
        Move();
        blocking = Mouse.current != null && Mouse.current.rightButton.isPressed && stamina > 1;
        if (blocking) stamina = Mathf.Max(0, stamina - 9 * Time.deltaTime);
        else stamina = Mathf.Min(100, stamina + 18 * Time.deltaTime);
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) Attack();
        if (Pressed(Key.E)) Interact();
        attackCooldown = Mathf.Max(0, attackCooldown - Time.deltaTime);
        messageTime = Mathf.Max(0, messageTime - Time.deltaTime);
    }

    void Look()
    {
        if (Mouse.current == null) return;
        Vector2 delta = Mouse.current.delta.ReadValue() * (lookSensitivity * .045f);
        float dx = delta.x;
        float dy = delta.y;
        transform.Rotate(0, dx, 0);
        pitch = Mathf.Clamp(pitch - dy, -78, 78);
        view.localRotation = Quaternion.Euler(pitch, 0, 0);
    }

    void Move()
    {
        Vector2 move=ReadMove(); float x=move.x, z=move.y;
        var kb = Keyboard.current;
        Vector3 wish = (transform.right * x + transform.forward * z).normalized;
        bool sprint = kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed) && z > 0 && stamina > 2 && wish.sqrMagnitude > .1f;
        float speed = sprint ? sprintSpeed : walkSpeed;
        if (sprint) stamina = Mathf.Max(0, stamina - 22 * Time.deltaTime);
        if (motor.isGrounded && verticalSpeed < 0) verticalSpeed = -1.5f;
        if (motor.isGrounded && Pressed(Key.Space)) verticalSpeed = Mathf.Sqrt(jumpHeight * -2 * Physics.gravity.y);
        verticalSpeed += Physics.gravity.y * Time.deltaTime;
        motor.Move((wish * speed + Vector3.up * verticalSpeed) * Time.deltaTime);
    }

    void Attack()
    {
        if (attackCooldown > 0 || stamina < 12) return;
        attackCooldown = .48f; stamina -= 12;
        if (Physics.Raycast(view.position, view.forward, out RaycastHit hit, 2.25f))
        {
            var enemy = hit.collider.GetComponentInParent<PirateEnemy>();
            if (enemy != null) { enemy.TakeHit(35); Say(enemy.IsDefeated ? "The beach is clear." : "Cutlass strike!"); return; }
        }
        Say("Your cutlass cuts through the sea air.");
    }

    void Interact()
    {
        if (Physics.Raycast(view.position, view.forward, out RaycastHit hit, 3.2f))
        {
            var quest = hit.collider.GetComponentInParent<QuestGiver>();
            if (quest != null) { quest.Use(); return; }
            var cache = hit.collider.GetComponentInParent<TreasureCache>();
            if (cache != null) { cache.Use(); return; }
            var vessel = hit.collider.GetComponentInParent<TransportSloop>();
            if (vessel != null) { Board(vessel); return; }
        }
        Say("Nothing close enough to interact with.");
    }

    public void ApplyDamage(float amount)
    {
        if (blocking) { stamina = Mathf.Max(0, stamina - amount * .8f); Say("You block the attack."); return; }
        health = Mathf.Max(0, health - amount);
        if (health <= 0) { health = 100; transform.position = new Vector3(0, 3.2f, 0); Say("You were knocked down and recovered at the island lookout."); }
    }

    public void CollectCache()
    {
        caches++; PlayerPrefs.SetInt("PF_Caches", caches); PlayerPrefs.Save();
        Say("Cache recovered  •  " + caches + " / 3");
    }

    Vector2 ReadMove()
    {
        var kb=Keyboard.current;
        if(kb==null)return Vector2.zero;
        float x=(kb.dKey.isPressed||kb.rightArrowKey.isPressed?1:0)-(kb.aKey.isPressed||kb.leftArrowKey.isPressed?1:0);
        float y=(kb.wKey.isPressed||kb.upArrowKey.isPressed?1:0)-(kb.sKey.isPressed||kb.downArrowKey.isPressed?1:0);
        return new Vector2(x,y).normalized;
    }

    void Board(TransportSloop vessel)
    {
        boat=vessel; motor.enabled=false; transform.SetParent(vessel.transform,true);
        transform.localPosition=new Vector3(0,.42f,0); transform.localRotation=Quaternion.identity;
        Say("Aboard the sloop. WASD to sail; E to step ashore near the island.");
    }

    void Disembark()
    {
        if(new Vector2(transform.position.x,transform.position.z).magnitude>8.5f)
        { Say("Sail back toward the island before leaving the ship."); return; }
        var vessel=boat; transform.SetParent(null,true); boat=null;
        transform.position=vessel.transform.position+vessel.transform.right*3.2f+Vector3.up*.2f;
        motor.enabled=true; Say("Back on the island shore.");
    }

    public void StartQuest()
    {
        if (questStarted) return;
        questStarted = true; PlayerPrefs.SetInt("PF_Quest", 1); PlayerPrefs.Save();
        Say("Lookout: Three supply caches washed ashore. Bring them back to me.");
    }

    public void FinishQuest()
    {
        if (!questStarted || questComplete || caches < 3) return;
        questComplete = true; PlayerPrefs.SetInt("PF_QuestComplete", 1); PlayerPrefs.SetInt("PF_Currency", PlayerPrefs.GetInt("PF_Currency", 0) + 150); PlayerPrefs.Save();
        Say("Quest complete! The lookout rewards you with 150 pieces of eight.");
    }

    public void Say(string text) { message = text; messageTime = 4.5f; }
    static bool Pressed(Key key) => Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;
    void SetCursor(bool locked) { cursorLocked = locked; Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !locked; }

    void OnGUI()
    {
        GUI.skin.label.fontSize = Mathf.Max(14, Screen.height / 48);
        GUI.color = new Color(.98f,.91f,.72f);
        GUI.Label(new Rect(24,18,320,34), "PIRATE'S FORTUNE");
        GUI.color = Color.white;
        GUI.Label(new Rect(24,54,300,26), "HEALTH   " + Mathf.CeilToInt(health));
        GUI.DrawTexture(new Rect(24,82,220,12), Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0, new Color(.35f,.13f,.12f), 0, 0);
        GUI.DrawTexture(new Rect(24,82,220*health/100,12), Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0, new Color(.81f,.23f,.18f), 0, 0);
        GUI.Label(new Rect(24,102,300,26), "STAMINA " + Mathf.CeilToInt(stamina));
        GUI.DrawTexture(new Rect(24,130,220*stamina/100,9), Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0, new Color(.91f,.66f,.25f), 0, 0);
        GUI.Label(new Rect(24,151,360,26), "CACHE    " + Mathf.Min(caches,3) + " / 3      PIECES OF EIGHT   " + PlayerPrefs.GetInt("PF_Currency",0));
        string objective = questComplete ? "The island's first delivery is complete." : questStarted ? "Recover the three beach caches; return to the lookout." : "Talk to the harbor lookout to begin your first job.";
        GUI.Label(new Rect(24,184,520,28), objective);
        if (cursorLocked) GUI.Label(new Rect(Screen.width/2-5,Screen.height/2-15,20,30), "+");
        if (messageTime > 0) GUI.Label(new Rect(Screen.width*.22f,Screen.height*.78f,Screen.width*.6f,80), message);
        GUI.Label(new Rect(24,Screen.height-42,Screen.width-48,30), "WASD move   •   Mouse look   •   LMB cutlass   •   RMB block   •   E interact   •   Space jump   •   Shift sprint   •   Esc release mouse");
        if (!cursorLocked && GUI.Button(new Rect(Screen.width/2-70,Screen.height/2-20,140,40), "Return to game")) SetCursor(true);
    }
}

public sealed class QuestGiver : MonoBehaviour
{
    public void Use()
    {
        var p=PirateAdventureController.Player; if(p==null)return;
        if(!p.QuestStarted)p.StartQuest(); else if(p.Caches>=3)p.FinishQuest(); else p.Say("Lookout: Search the bright beach and bring me all three caches.");
    }
}

public sealed class TreasureCache : MonoBehaviour
{
    public int cacheId;
    bool collected;
    void Start()
    {
        collected=PlayerPrefs.GetInt("PF_Cache_"+cacheId,0)==1;
        if(collected)gameObject.SetActive(false);
    }
    public void Use()
    {
        if(collected)return;
        collected=true; PlayerPrefs.SetInt("PF_Cache_"+cacheId,1); PlayerPrefs.Save();
        if(PirateAdventureController.Player!=null)PirateAdventureController.Player.CollectCache();
        gameObject.SetActive(false);
    }
}

public sealed class PirateEnemy : MonoBehaviour
{
    public float health=70, moveSpeed=1.15f;
    float attackTimer;
    bool defeated;
    public bool IsDefeated=>defeated;
    void Update()
    {
        if(defeated||PirateAdventureController.Player==null)return;
        var player=PirateAdventureController.Player.transform;
        Vector3 delta=player.position-transform.position; delta.y=0;
        if(delta.magnitude>1.45f && delta.magnitude<9f)transform.position+=delta.normalized*moveSpeed*Time.deltaTime;
        attackTimer-=Time.deltaTime;
        if(delta.magnitude<1.65f&&attackTimer<=0){attackTimer=1.25f;PirateAdventureController.Player.ApplyDamage(12);}
    }
    public void TakeHit(float amount)
    {
        if(defeated)return; health-=amount;
        if(health<=0){defeated=true;foreach(var c in GetComponentsInChildren<Collider>())c.enabled=false;}
    }
}

public sealed class TransportSloop : MonoBehaviour
{
    public float sailingSpeed=3.4f, turnRate=26f, waveBob=.08f;
    float baseHeight, phase;
    void Start(){baseHeight=transform.position.y;phase=Random.value*10f;}
    void Update(){var p=transform.position;p.y=baseHeight+Mathf.Sin(Time.time*1.2f+phase)*waveBob;transform.position=p;}
    public void Drive(Vector2 input)
    {
        transform.Rotate(0,input.x*turnRate*Time.deltaTime,0,Space.Self);
        transform.Translate(Vector3.forward*(input.y*sailingSpeed*Time.deltaTime),Space.Self);
    }
}

