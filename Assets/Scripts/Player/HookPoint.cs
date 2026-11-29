using UnityEngine;

/// <summary>
/// Punto de enganche válido para el sistema de gancho.
/// Gestiona el feedback visual cuando el jugador se encuentra
/// dentro del rango de detección.
/// </summary>
public class HookPoint : MonoBehaviour
{
    #region Variables

    #region Visual

    [Header("Visual")]

    [SerializeField] ParticleSystem proximityParticles;

    #endregion

    #endregion

    #region Unity Callbacks

    private void Awake()
    {
        SetInRange(false);
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Actualiza el estado visual del punto de enganche.
    /// </summary>
    /// <param name="inRange">
    /// True si el jugador puede engancharse actualmente a este punto
    /// </param>
    public void SetInRange(bool inRange)
    {
        if (inRange)
        {
            proximityParticles.Play();
        }
        else
        {
            proximityParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    #endregion
}