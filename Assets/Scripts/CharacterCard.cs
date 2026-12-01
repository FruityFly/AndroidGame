using UnityEngine;
using UnityEngine.InputSystem;


/*
 * Kafka Suenishi
 * 12/01/26
 * allows player to drag and drop cards onto team slots
 */

public class CharacterCard : MonoBehaviour
{

    private Collider2D collider;
    private Vector3 dragStartPos;


    private void Start()
    {
        collider = GetComponent<Collider2D>();
    }



    private void OnMouseDown()
    {
        dragStartPos = transform.position;
        transform.position = GetMousePositionInWorldSpace();
    }

    /// <summary>
    /// update card to mouse position
    ///
    /// </summary>
    private void OnMouseDrag()
    {
        transform.position = GetMousePositionInWorldSpace();
    }


    private void OnMouseUp()
    {
        collider.enabled = false;
        Collider2D hitCollider = Physics2D.OverlapPoint(transform.position);
        collider.enabled = true;

        //if overlapping with team slot, drop
        if (hitCollider != null && hitCollider.TryGetComponent(out ITeamSlot teamSlot))
        {
            teamSlot.OnCardDrop(this);
        }
        else
        {
            //return card to original position if not overlapping
            transform.position = dragStartPos;
        }
    }



    /// <summary>
    /// converts mouse in screen space to world space
    /// and sets z-axis to 0
    /// </summary>
    /// <returns></returns>
    public Vector3 GetMousePositionInWorldSpace()
    {
        Vector3 p = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        p.z = 0f;
        return p;
    }
}
