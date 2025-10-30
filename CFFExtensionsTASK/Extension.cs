namespace CFFExtensionsTASK;
using System.Linq;


public static class Extension
{
    public static bool IsOdd(this int age)
    {
        if (age % 2 == 0)
        {
            return true;
        }

        return false;

    }

    public static bool IsEven(this int age)
    {
        if (age % 2 != 0)
        {
            return true;
        }

        return false;
    }

    public static bool HasDigit( this string str)
    {
        foreach (var digit in str)
        {
            if (char.IsDigit(digit))
            {
                return true;
            }

        }

        return false;
    }

    public static bool CheckPassword( this string password)
    {
        string newPassword = password.ToString();
        bool lengthPass = newPassword.Length >= 8;
        bool hasUpper = newPassword.Any(char.IsUpper);
        bool hasLower = newPassword.Any(char.IsLower);
        bool hasDigit = newPassword.Any(char.IsDigit);
        if (lengthPass && hasLower && hasUpper && hasLower && hasDigit)
        {
            return true;
        }
        else
        {
            return false;
        }




    }

    public static string Capitalize( this string str)
    {
        string newStr = char.ToUpper(str[0]) + str.Substring(1).ToLower();
        return newStr;
    }
    
    public static string CustomSubstring( this string sentence, int startIndex, int lastIndex){
        string result = "";

        for(int i = startIndex; i<startIndex + lastIndex;i++){
            if(i<sentence.Length){

                result +=sentence[i];
            }
       
      
        }
        return result;

    }
    public static string CustomSubstring( this string sentence, int startIndex){
        string result = "";

        for(int i = startIndex; i<sentence.Length ;i++){
            result +=sentence[i];

        }
        return result;
    }
   public  static bool CustomContains( this string sentence, string word)
    {
        
        if (word.Length > sentence.Length)
            return false;

      
        for (int i = 0; i <= sentence.Length - word.Length; i++)
        {

            string part = CustomSubstring(sentence, i, word.Length);

           
            if (part == word)
                return true;
        }
        
        return false;
    }

    
    
    
}