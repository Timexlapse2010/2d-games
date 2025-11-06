using UnityEngine;

public class AnimatedObjectDestroy : MonoBehaviour
{
    [SerializeField] private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       // Destroy(gameObject, animator.GetCurrentAnimatorstateInfo(0).length);
       Destroy(gameObject,1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
