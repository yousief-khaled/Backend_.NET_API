
namespace talapat.apis.Erors
{
    public class APiResponse
    {
        public int StatusCode { get; set; }
        public string? massage { get; set; }
        public APiResponse(int statuscode , string? massage= null )
        {
            StatusCode= statuscode;
            this.massage = massage ?? GetDefault(statuscode) ;
        }

        private string? GetDefault(int getHashCode)
        {
            return getHashCode switch
            {
                400=>"bad reequst"
                ,401=>"You r not authorized"
                ,404=>"resource not found"
                ,500=>"interenal server error",
                _=> null 
            };
        }
    }

}
