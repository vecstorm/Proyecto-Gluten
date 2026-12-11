using UnityEngine;

public class MapZoneImage : MonoBehaviour
{
    [SerializeField] private int imageID;

    [Tooltip("Imagen de color que se muestra encima cuando esta es la zona actual.")]
    [SerializeField] private Sprite highlightSprite;

    // ID de la zona que representa esta imagen
    public int ImageID => imageID;

    // Version coloreada de esta zona para el resaltado del mapa
    public Sprite HighlightSprite => highlightSprite;
}
