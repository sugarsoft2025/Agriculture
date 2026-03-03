public class PagedModel<TModel>
{
    public int CurrentPage { get; set; }
    public int TotalItems { get; set; }
    public IList<TModel> Items { get; set; } = new List<TModel>();
}
