using UnityEngine;

/// <summary>
/// Extensões úteis para tipos comuns do Unity
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Define apenas o componente X de um Vector3
    /// </summary>
    public static Vector3 WithX(this Vector3 vector, float x)
    {
        return new Vector3(x, vector.y, vector.z);
    }

    /// <summary>
    /// Define apenas o componente Y de um Vector3
    /// </summary>
    public static Vector3 WithY(this Vector3 vector, float y)
    {
        return new Vector3(vector.x, y, vector.z);
    }

    /// <summary>
    /// Define apenas o componente Z de um Vector3
    /// </summary>
    public static Vector3 WithZ(this Vector3 vector, float z)
    {
        return new Vector3(vector.x, vector.y, z);
    }

    /// <summary>
    /// Retorna um Vector2 a partir de um Vector3 (ignorando Z)
    /// </summary>
    public static Vector2 ToVector2(this Vector3 vector)
    {
        return new Vector2(vector.x, vector.y);
    }

    /// <summary>
    /// Retorna um Vector3 a partir de um Vector2 com Z definido
    /// </summary>
    public static Vector3 ToVector3(this Vector2 vector, float z = 0f)
    {
        return new Vector3(vector.x, vector.y, z);
    }

    /// <summary>
    /// Retorna a direção normalizada entre dois pontos
    /// </summary>
    public static Vector2 DirectionTo(this Vector3 from, Vector3 to)
    {
        return (to - from).normalized.ToVector2();
    }

    /// <summary>
    /// Retorna a distância entre dois pontos (ignorando Z)
    /// </summary>
    public static float Distance2D(this Vector3 from, Vector3 to)
    {
        return Vector2.Distance(from.ToVector2(), to.ToVector2());
    }
}
