using System.Linq.Expressions;

namespace talapat.apis.Erors
{
    public class apivaledationeError:APiResponse
    {
        public IEnumerable<string> Errors { get; set; }
        public apivaledationeError() : base(400)
        {
            Errors = new List<string>();
        }
    }
}
