using System;
public class PrintNumberData : IPrintNumberData
{    
    public string Print(int [] data)
    {
        if (data == null || data.Length == 0)
        {
            return "Data is empty or null.";
        }
        
        return string.Join(", ", data);
    }
}
