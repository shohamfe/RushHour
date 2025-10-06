using UnityEngine;

public class Vehicle : MonoBehaviour
{
    [SerializeField] private SpriteRenderer vehicleSpriteRenderer;

    // A public function that other scripts can call to change this vehicle's sprite.
    public void SetSprite(Sprite newSprite)
    {
        // First, check that our reference and the new sprite are not null to avoid errors.
        if (vehicleSpriteRenderer != null && newSprite != null)
            // Assign the new sprite to the 'sprite' property of the SpriteRenderer.
            vehicleSpriteRenderer.sprite = newSprite;
        else
            Debug.LogWarning("Vehicle SpriteRenderer or sprite is null!");
    }
}