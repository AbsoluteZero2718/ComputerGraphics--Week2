using UnityEngine;

public class SunflowerAnimation : MonoBehaviour
{
    Animator sunflowerAnimation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sunflowerAnimation = GetComponent<Animator>(); 
    }

    public void OnClick(string animatorType)
    {
        sunflowerAnimation.SetTrigger(animatorType);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
