namespace  Mvc.Models.Formdata;
public class Formdata
{
    public string? SelectedItems{get;set;}
    public string? SelectOptions{get;set;}
    public List<string>? SelectedPreferences{get;set;} =new List<string>();
}