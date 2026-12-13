
using UnityEditor;
using UnityEngine;

public class BuscarShootBullet : EditorWindow
{
    [MenuItem("Tools/Buscar shootBullet")]
    static void Buscar()
    {
        var componentes =
            Resources.FindObjectsOfTypeAll<shootBullet>();

        foreach (var componente in componentes)
        {
            Debug.Log(
                $"shootBullet encontrado en: " +
                $"{componente.gameObject.name}",
                componente.gameObject
            );
        }

        Debug.Log($"Total encontrados: {componentes.Length}");
    }
}
