using System.ComponentModel.DataAnnotations;

public enum SortOrder
{
    [Display(Name = Constants.Asc)] Asc,
    [Display(Name = Constants.Desc)] Desc
}
