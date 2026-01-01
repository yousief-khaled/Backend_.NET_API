using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using talabatDomain.core.models;

namespace talabatDomain.core.specifications
{
   public class basespecifecation<T> : Ispecification<T> where T : baseclass
    {
        public Expression<Func<T, bool>> critreia { get ; set ; }
        public List<Expression<Func<T, object>>> includes { get ; set ; } =  new List<Expression<Func<T, object>>>();
        public Expression<Func<T, object>> orderby { get; set; }
        public Expression<Func<T, object>> orderbydesc { get; set; }
        public int take { get; set; }
        public int skip { get; set; }
        public  bool ispagnationenable { get; set; }

        basespecifecation(int c,int a)
        {
            take = 0;
            skip=0;
        }
        //get all 
        public basespecifecation() {
          
       
        }
        //get by id 
        public basespecifecation(Expression<Func<T,bool>> critriaa)
        {
            critreia = critriaa;
            //includes = new List<Expression<Func<T, object>>>();
        }
        //public void addorderby(Expression<Func<T, object>> orderbyexprs)
        //{
        //    orderby=orderbyexprs;
        //}
        public void applaypagnation(int skip,int take)
        {
            ispagnationenable = true;
            this.skip= skip;
            this.take= take;
        }
    }
}
