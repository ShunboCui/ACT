using UnityEngine;

public class EnemyAnimationEventRelay : MonoBehaviour
{
    public void PlayAttackSound(AnimationEvent animationEvent)
    {
        if (transform.parent != null)
        {
            transform.parent.SendMessageUpwards(nameof(PlayAttackSound), animationEvent, SendMessageOptions.DontRequireReceiver);
        }
    }

    public void DealDamage()
    {
        if (transform.parent != null)
        {
            transform.parent.SendMessageUpwards(nameof(DealDamage), SendMessageOptions.DontRequireReceiver);
        }
    }

    public void EndAttackingAction()
    {
        if (transform.parent != null)
        {
            transform.parent.SendMessageUpwards(nameof(EndAttackingAction), SendMessageOptions.DontRequireReceiver);
        }
    }

    public void EndUnderAttackAnim()
    {
        if (transform.parent != null)
        {
            transform.parent.SendMessageUpwards(nameof(EndUnderAttackAnim), SendMessageOptions.DontRequireReceiver);
        }
    }
}
