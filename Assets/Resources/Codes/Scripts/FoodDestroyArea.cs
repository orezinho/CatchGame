using UnityEngine;

public class FoodDestroyArea : MonoBehaviour
{

    public RandomFood randomFood;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Food"))
        {
            Destroy(collision.gameObject);
            randomFood.DepleteLife();
            Debug.Log("Food Destroyed");
        }
    }
}
