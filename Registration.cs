namespace knightmoves;
public class Registration
{
 public bool ValidateAge(bool oldEnough){
     if (oldEnough) {
      return "old enough";
     }else{
      return "";
     }
}
//should contain a method named ValidateAge that takes a parameter named oldEnough and returns "old enough" if oldEnough is true
//should return an empty string ("") from the ValidateAge method if oldEnough is false
