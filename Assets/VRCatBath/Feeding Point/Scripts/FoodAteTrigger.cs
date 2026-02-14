using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace VRCatBath.Interaction{
    public class FoodAteTrigger : MonoBehaviour
    {
        [SerializeField] protected SnackCube snackCubeBeingAte;

        public void SetSnackCubeBeingAte(Collider collider)
        {

            snackCubeBeingAte = collider.GetComponent<SnackCube>();
            if(snackCubeBeingAte != null)
            {
                snackCubeBeingAte.InvokeBeingPlaced();
            }
            
        }

        public void DestroySnackCubeBeingAte(){
            Debug.Log(snackCubeBeingAte);
            if(snackCubeBeingAte != null){
                snackCubeBeingAte.InvokeBeingAte(snackCubeBeingAte.transform);
                snackCubeBeingAte = null;
            }
        }

    }
}

