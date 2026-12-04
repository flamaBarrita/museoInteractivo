using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MuseoManager : MonoBehaviour
{
    public TMP_Text textoFicha;
    public TMP_Text textoProgreso;
    public GameObject panelCierre;
    public AudioSource audioAmbiente;
    public AudioSource audioInteraccion;

    private HashSet<string> visitados = new HashSet<string>();
    private const int meta = 3;

    void Start()
    {
        Reiniciar();
    }

    public void RegistrarAnimal(string datos)
    {
        string[] partes = datos.Split('|');
        string nombreAnimal = partes[0];
        string descripcion = partes.Length > 1 ? partes[1] : "";
        if (textoFicha != null) textoFicha.text = nombreAnimal + ": " + descripcion;
        if (audioInteraccion != null) audioInteraccion.Play();
        if (visitados.Add(nombreAnimal)) ActualizarConteo();
    }

    void ActualizarConteo()
    {
        if (textoProgreso != null)
            textoProgreso.text = "Explorados: " + visitados.Count + "/" + meta;

        if (visitados.Count >= meta && panelCierre != null)
            panelCierre.SetActive(true);
    }

    public void Reiniciar()
    {
        visitados.Clear();
        if (panelCierre != null)
            panelCierre.SetActive(false);
        if (textoFicha != null)
            textoFicha.text = "Apunta a un animal y aprieta el gatillo.";
        ActualizarConteo();
    }

    public void SilenciarToggle()
    {
        if (audioAmbiente != null)
            audioAmbiente.mute = !audioAmbiente.mute;
        if (audioInteraccion != null)
            audioInteraccion.mute = !audioInteraccion.mute;
    }
}