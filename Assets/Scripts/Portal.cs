using UnityEngine;

// Портал: при касании переключает игрока в режим, указанный в Target Mode.
// Вешается на префабы Portal_Ship и Portal_Ball.
public class Portal : MonoBehaviour
{
    public PlayerMode targetMode = PlayerMode.Ship;
}
