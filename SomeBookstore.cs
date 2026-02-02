using UnityEngine;

public class SomeBookstore : MonoBehaviour
{
    public float bookPrice = 0.0f;
    public float bookOrders = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        calculatePrice(bookPrice, bookOrders);
    }

    void calculatePrice (float bookPrice, float bookOrders){
        //error cases
        if(bookPrice == 0){
            Debug.Log("Error: Books are not free");
            Debug.Log("------------------------------------------------------------------------");
            return;
        }
    
        if(bookOrders == 0){
            Debug.Log("Error: Order Some Books");
            Debug.Log("------------------------------------------------------------------------");
            return;
        }
        //saving this before i make mods to both variables
        float finalProfit = bookPrice * bookOrders;
        
        //modifying variables to fit question
        bookOrders = bookOrders - 1.0f;
        bookPrice = bookPrice * 0.6f;

        //all of the calculations to figure out the price of everything
        float totalBookPrice = bookPrice * (bookOrders + 1);
        float totalShippingPrice = 3.0f + (0.75f * bookOrders);
        float finalPrice = totalBookPrice + totalShippingPrice;
        finalProfit = finalProfit - finalPrice;

        //print statements
        Debug.Log("The total cost to order all of those books is " +finalPrice);
        Debug.Log("Your profit if you sold all of these books would be " +finalProfit);
        Debug.Log("------------------------------------------------------------------------");
    }

}
