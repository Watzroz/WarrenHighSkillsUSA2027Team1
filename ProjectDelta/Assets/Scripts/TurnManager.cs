using Newtonsoft.Json.Bson;
using System.Collections;
using UnityEngine;


public enum TurnStates { START, PLAYER, ENEMY, WIN, LOSE} //phases for the turns - start the fight, then switch between player and enemy turns until one wins or loses
public class TurnManager : MonoBehaviour
{


    public GameObject playerPrefabs; //so we can spawn the player(s) when the fighting starts
    public GameObject enemyPrefabs; //spawn enemys (make list for multiple??)

    public Transform playerStart; //position of player
    public Transform enemyStart;//position of enemy

    public TurnStates states; //get states
    CharacterStats playerStats; //playerstats reference
    CharacterStats enemyStats; //enemy stats reference


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        states = TurnStates.START;//set the state to start at beginning kinda useless
        StartCoroutine(SetUp()); //calls the setup coroutine
    }

    // Update is called once per frame
    IEnumerator SetUp() //make a coroutine so the states dont switch immediately 
    {
        GameObject playerSpawned = Instantiate(playerPrefabs, playerStart); //create the player and set its position
        playerStats = playerSpawned.GetComponent<CharacterStats>(); //get the players stats

        GameObject enemySpawned = Instantiate(enemyPrefabs, enemyStart);//create the enemy and set its position
        enemyStats = enemySpawned.GetComponent<CharacterStats>(); //get the enemy stats


        yield return new WaitForSeconds(2f);

        states = TurnStates.PLAYER; //switch state to player turn
        PlayerTurn(); //call player turn
    }

    IEnumerator PlayerAttack() //function for player attack
    {
        bool enemyDead = enemyStats.Damaged(playerStats.damage); //damages enemy and checks its health

        Debug.Log("Enemy Health: " + enemyStats.currentHP); //announces enemy health
        yield return new WaitForSeconds(2f);

        if (enemyDead) //if enemy is dead change state to win
        {
            states = TurnStates.WIN;
            //End Battle
            BattleEnd(); 
        }
        else //else go to enemy turn
        {
            states = TurnStates.ENEMY;
            //start enemy turn
            StartCoroutine(EnemyTurn()); 
        }
    }

    IEnumerator EnemyTurn()//enemy turn function
    {
        Debug.Log("Enemy Turn");//announces enemy turn

        yield return new WaitForSeconds(1f);

        bool playerDead = playerStats.Damaged(enemyStats.damage); //damages player then checks health

        Debug.Log("Health: " + playerStats.currentHP); //announces player health

        yield return new WaitForSeconds(1f);
        if (playerDead) //if player is dead switch state to lose and end battle, else go to player turn
        {
            states = TurnStates.LOSE;
            BattleEnd();
        }
        else
        {
            states = TurnStates.PLAYER;
            PlayerTurn();
        }

    }

    void BattleEnd() //if state is win, announce player wins, otherwise player lost
    {
        if(states == TurnStates.WIN)
        {
            Debug.Log("YOU WON!!!!!!");
        }
        else
        {
            Debug.Log("You Lost!!!!");
        }

    }
    public void PlayerTurn() //announces players turn and lets them do actions
    {
        Debug.Log("Your Turn");
    }

    public void OnAttack() //attack action for player 
    {
        if (states != TurnStates.PLAYER)//if not player turn does not do anything
        {
            return;
        }

        StartCoroutine(PlayerAttack());
    }
}
