using UnityEngine;
using System.Collections;

public class PlayerProceduralAnim : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform modelTransform; // Drag the "Model" child here!

    [Header("Run Animation")]
    [SerializeField] private float runBobSpeed = 12f;   // Speed of the waddle
    [SerializeField] private float runBobAmount = 0.08f; // Height of the bounce
    [SerializeField] private float runWobble = 3f;      // Angle of side-to-side rocking
    [SerializeField] private float runTilt = 10f;       // Forward lean angle

    [Header("Idle Animation")]
    [SerializeField] private float idleBreatheSpeed = 2f;
    [SerializeField] private float idleBreatheAmount = 0.03f;

    [Header("Action Animations")]
    [SerializeField] private float attackWindUp = -20f;
    [SerializeField] private float attackSlam = 40f;

    private Vector3 defaultScale;
    private Vector3 defaultPos;
    private bool isDoingAction = false;
    
    // Smooth damp variables (for buttery smooth transitions)
    private float currentTilt = 0f;
    private float currentWobble = 0f;
    private float currentBob = 0f;
    private float tiltVelocity, wobbleVelocity, bobVelocity;

    void Start()
    {
        if (modelTransform == null) modelTransform = transform;
        defaultScale = modelTransform.localScale;
        defaultPos = modelTransform.localPosition;
    }

    public void HandleRunAnimation(bool isMoving, Vector3 velocity)
    {
        if (isDoingAction) return;

        float targetTilt, targetWobble, targetBobY;

        if (isMoving)
        {
            // --- RUNNING LOGIC ---
            // 1. Calculate the Sine Waves based on Time
            float wave = Mathf.Sin(Time.time * runBobSpeed);
            float bobWave = Mathf.Abs(wave); // Bouncing UP only

            targetTilt = runTilt;
            targetWobble = wave * runWobble; // Rock left/right
            targetBobY = bobWave * runBobAmount;
        }
        else
        {
            // --- IDLE LOGIC ---
            // Gentle breathing wave
            float breathe = Mathf.Sin(Time.time * idleBreatheSpeed) * idleBreatheAmount;
            
            targetTilt = 0f;
            targetWobble = 0f;
            targetBobY = 0f; // Reset height to 0

            // Apply Breathing to Scale
            Vector3 targetScale = defaultScale + new Vector3(breathe, -breathe, breathe) * 0.5f;
            modelTransform.localScale = Vector3.Lerp(modelTransform.localScale, targetScale, Time.deltaTime * 3f);
        }

        // --- SMOOTHING ---
        // SmoothDamp filters out the "Jank" and sudden snaps
        currentTilt = Mathf.SmoothDamp(currentTilt, targetTilt, ref tiltVelocity, 0.1f);
        currentWobble = Mathf.SmoothDamp(currentWobble, targetWobble, ref wobbleVelocity, 0.1f);
        currentBob = Mathf.SmoothDamp(currentBob, targetBobY, ref bobVelocity, 0.1f);

        // --- APPLY TO MODEL ---
        // Apply Position (Bobbing)
        modelTransform.localPosition = defaultPos + new Vector3(0, currentBob, 0);

        // Apply Rotation (Tilt Forward + Wobble Side-to-Side)
        // We add the wobble to the Z axis for that cute "penguin" waddle
        modelTransform.localRotation = Quaternion.Euler(currentTilt, 0, currentWobble);
    }

    public void TriggerAttack() { StartCoroutine(SmootherAttack()); }
    public void TriggerDash() { StartCoroutine(SmootherDash()); }
    public void TriggerCast() { StartCoroutine(SmootherCast()); }

    // --- SMOOTHER ACTIONS ---

    IEnumerator SmootherAttack()
    {
        isDoingAction = true;
        
        float timer = 0;
        float duration = 0.25f;

        Quaternion startRot = modelTransform.localRotation;
        
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            
            // Animation Curve: Wind up back, then slam forward hard
            // We use a custom curve logic: First 30% is windup, rest is slam
            float angle;
            if (t < 0.3f) 
                angle = Mathf.Lerp(0, attackWindUp, t / 0.3f); // Lean back
            else 
                angle = Mathf.Lerp(attackWindUp, attackSlam, (t - 0.3f) / 0.7f); // Slam forward

            modelTransform.localRotation = Quaternion.Euler(angle, 0, 0);
            yield return null;
        }

        yield return ReturnToNormal(0.2f);
        isDoingAction = false;
    }

    IEnumerator SmootherDash()
    {
        isDoingAction = true;
        
        // Quick squash
        modelTransform.localScale = new Vector3(1.2f, 0.6f, 1.2f); 
        
        float timer = 0;
        while(timer < 0.2f)
        {
            timer += Time.deltaTime;
            // Tilt heavily forward
            modelTransform.localRotation = Quaternion.Lerp(Quaternion.identity, Quaternion.Euler(45, 0, 0), timer * 10f);
            // Stretch out
            modelTransform.localScale = Vector3.Lerp(modelTransform.localScale, new Vector3(0.7f, 0.7f, 1.4f), Time.deltaTime * 10f);
            yield return null;
        }
        
        yield return ReturnToNormal(0.3f);
        isDoingAction = false;
    }

    IEnumerator SmootherCast()
    {
        isDoingAction = true;
        float timer = 0;
        // Simple 360 spin
        while(timer < 0.3f)
        {
            timer += Time.deltaTime;
            modelTransform.Rotate(0, 1200 * Time.deltaTime, 0);
            yield return null;
        }
        yield return ReturnToNormal(0.2f);
        isDoingAction = false;
    }

    IEnumerator ReturnToNormal(float time)
    {
        float timer = 0;
        Quaternion startRot = modelTransform.localRotation;
        Vector3 startScale = modelTransform.localScale;
        Vector3 startPos = modelTransform.localPosition;

        while (timer < time)
        {
            timer += Time.deltaTime;
            float t = timer / time;
            
            // Smoothly blend everything back to defaults
            modelTransform.localRotation = Quaternion.Slerp(startRot, Quaternion.identity, t);
            modelTransform.localScale = Vector3.Lerp(startScale, defaultScale, t);
            modelTransform.localPosition = Vector3.Lerp(startPos, defaultPos, t);
            yield return null;
        }
        modelTransform.localRotation = Quaternion.identity;
        modelTransform.localScale = defaultScale;
        modelTransform.localPosition = defaultPos;
    }
}