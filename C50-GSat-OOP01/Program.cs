/*#region 1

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
*/
/*#region 2
public struct Shipment
{

    public string
    Description; public
    double Weight; public
    decimal DeliveryFee;

}
#endregion
//a) Identify at least three problems with this design from an encapsulation perspective.
// 1-Public mutable fields
//2- no validation
//3- I cannot allow set and prevent get
//b) How can private fields and public properties improve this design? 
//privte fields hold the data so it will not be assiable for all
//public properties act as controlled access points with validation */
#region 3
// 02- . Create a DeliveryAddress struct

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}
#endregion