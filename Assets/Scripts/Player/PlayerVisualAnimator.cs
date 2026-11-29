using UnityEngine;

// Procedural animation for the illustrated player character: idle breathing, run bob and lean,
// airborne stretch, landing squash and facing flips. Only the visual child is transformed, so
// the physics root (and its collider) stays untouched.
public class PlayerVisualAnimator : MonoBehaviour
{
    public PlayerController controller;

    SpriteRenderer spriteRenderer;
    Vector3 baseLocalPosition;
    bool wasGrounded = true;
    float landSquash;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseLocalPosition = transform.localPosition;
    }

    void LateUpdate()
    {
        if (controller == null)
        {
            controller = PlayerController.Instance;
            if (controller == null) return;
        }

        bool grounded = controller.Grounded;
        float speed = controller.HorizontalSpeed;

        if (!wasGrounded && grounded) landSquash = 0.16f;
        wasGrounded = grounded;
        landSquash = Mathf.MoveTowards(landSquash, 0f, Time.deltaTime * 1.8f);

        if (spriteRenderer != null) spriteRenderer.flipX = !controller.FacingRight;

        Vector3 position = baseLocalPosition;
        Vector3 scale = Vector3.one;
        float tilt = 0f;

        if (!grounded)
        {
            // Airborne: stretch vertically and lean with vertical speed.
            scale = new Vector3(0.96f, 1.06f, 1f);
            float lean = Mathf.Clamp(controller.VerticalSpeed * 0.8f, -8f, 8f);
            tilt = controller.FacingRight ? -lean : lean;
        }
        else if (speed > 0.2f)
        {
            // Run cycle: two bobs per stride plus a slight forward lean.
            float step = Time.time * 11f;
            position.y += Mathf.Abs(Mathf.Sin(step)) * 0.055f;
            float squash = Mathf.Sin(step * 2f);
            scale = new Vector3(1f + squash * 0.02f, 1f - squash * 0.015f, 1f);
            tilt = controller.FacingRight ? -4f : 4f;
        }
        else
        {
            // Idle breathing.
            float breathe = Mathf.Sin(Time.time * 2.2f);
            position.y += breathe * 0.015f;
            scale = new Vector3(1f, 1f + breathe * 0.012f, 1f);
        }

        // Landing squash: y compresses while x widens.
        scale.y -= landSquash;
        scale.x += landSquash * 0.7f;

        transform.localPosition = position;
        transform.localScale = scale;
        transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
    }
}
