using UnityEngine;

public class NumDollarBills : MonoBehaviour
{
    public int totalMoney = 0;

    void Start()
    {
        Pay();
    }

    void Pay() {
        num100s(totalMoney);
    }


    //doing math
    //for each function
    //figure out how many there are of a bill by dividing
    //log it
    //subtract the bills counted from the total
    //continue to the next bill
    void num100s (int totalMoney)
    {
        int num100s = totalMoney/100;
        
        Debug.Log("The total number of hundred dollar bills is " +num100s);

        totalMoney = totalMoney - (num100s * 100);
        
        num50s(totalMoney);
    }

    void num50s (int totalMoney){
        if(totalMoney >= 50){
            Debug.Log("The total number of fifty dollar bills is 1");
            totalMoney = totalMoney - 50;

            num20s(totalMoney);
        }

        else{
            Debug.Log("The total number of fifty dollar bills is 0");
            num20s(totalMoney);
        }
    }

    void num20s (int totalMoney){
        int num20s = totalMoney/20;

        Debug.Log("The total number of twenty dollar bills is " +num20s);

        totalMoney = totalMoney - (num20s * 20);

        num10s(totalMoney);
    }

    void num10s (int totalMoney){
        int num10s = totalMoney/10;

        Debug.Log("The total number of ten dollar bills is " +num10s);

        totalMoney = totalMoney - (num10s * 10);

        num5s(totalMoney);
    }

    void num5s (int totalMoney){
        int num5s = totalMoney/5;

        Debug.Log("The total number of five dollars bills is " +num5s);

        totalMoney = totalMoney - (num5s * 5);

        num1s(totalMoney);
    }

    void num1s (int totalMoney){
        int num1s = totalMoney;

        Debug.Log("The total number of one dollars bills is " +num1s);

        Debug.Log("------------------------------------------------------------------------");
    }
}
