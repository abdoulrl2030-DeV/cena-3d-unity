using UnityEngine;

/// <summary>
/// Constantes globais do projeto
/// </summary>
public static class Constants
{
    // Tags
    public const string PLAYER_TAG = "Player";
    public const string ENEMY_TAG = "Enemy";
    public const string OBSTACLE_TAG = "Obstacle";
    public const string GROUND_TAG = "Ground";

    // Layers
    public const string PLAYER_LAYER = "Player";
    public const string ENEMY_LAYER = "Enemy";
    public const string GROUND_LAYER = "Ground";

    // Animations
    public const string ANIM_SPEED = "Speed";
    public const string ANIM_DIRECTION_X = "DirectionX";
    public const string ANIM_DIRECTION_Y = "DirectionY";
    public const string ANIM_IS_ATTACKING = "IsAttacking";
    public const string ANIM_IS_HURT = "IsHurt";
    public const string ANIM_IS_DEAD = "IsDead";

    // Physics
    public const float GRAVITY = -9.81f;
    public const float GROUND_DRAG = 5f;
    public const float AIR_DRAG = 1f;
}
