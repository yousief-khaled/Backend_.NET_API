namespace talapat.apis.Erors
{
    public class apiExcptionsresponce : APiResponse
    {
        public string Ditails { get; set; }
        public apiExcptionsresponce(int statuscode,string? massage= null,string? details=null):base(statuscode,massage)
        {
            Ditails = details;
        }
    }
}
