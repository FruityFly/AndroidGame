using UnityEngine;

public class TeamSlotDropArea : MonoBehaviour, ITeamSlot
{
    public void OnCardDrop(CharacterCard card)
    {
        card.transform.position = transform.position;
        print("Card Dropped Here");
    }
}


//code to replace from og point? good to have on hand i guess idk

/*
 * [SerializeField] private GameObject objectToSpawn;
 * 
 * public void OnCardDrop (Card card) 
 * {
 * Instantiate(objectToSpawn, transform.position, transform.rotation);
 *} 
 */