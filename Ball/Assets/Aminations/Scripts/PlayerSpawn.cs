using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpawn : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    public Transform spawnPlayer1;
    public Transform spawnPlayer2;

    private void Start()
    {
        PlayerInput p1 = PlayerInput.Instantiate(
             prefab: playerPrefab,
             playerIndex: 0,  
             controlScheme: "Player 1",
             pairWithDevice: Keyboard.current  
         );
        p1.transform.position = spawnPlayer1.position;
        p1.neverAutoSwitchControlSchemes = true;

        PlayerInput p2 = PlayerInput.Instantiate(
            prefab: playerPrefab,
            playerIndex: 1,
            controlScheme: "Player 2",
            pairWithDevice: Keyboard.current
        );
        p2.transform.position = spawnPlayer2.position;
        p2.neverAutoSwitchControlSchemes = true;
    }
}
