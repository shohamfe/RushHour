using UnityEngine;

public class Vehicle : MonoBehaviour
{
    [SerializeField] private SpriteRenderer vehicleSpriteRenderer;

    public void SetSprite(Sprite newSprite)
    {
        if (vehicleSpriteRenderer != null && newSprite != null)
            vehicleSpriteRenderer.sprite = newSprite;
        else
            Debug.LogWarning("Vehicle SpriteRenderer or sprite is null!");
    }
}