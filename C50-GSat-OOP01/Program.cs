#region 1

public struct DeliveryAddress
{
    public string City;
    public string Street;
}
public class Customer
{
    public string Name;
}

#endregion
//A-  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified? 
// since struct is value type , assgin variable to another varible will create another copy and the and the changes will effect only the copy one howver the origanl value will not change 
// B-  What happens when a Customer variable is copied into another variable and one variable modifies the object ?
//since customer is class not struct and class is refrence type copy the variable will copy the refrence so when on variable change both variable will see the same chnages 
