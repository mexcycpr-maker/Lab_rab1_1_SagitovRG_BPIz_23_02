using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_rab1_1_SagitovRG_БПИz_23_02
{
    public class Book
    {
        public string Title;
        public int PageCount;
        public double Price;

        public void AddPages()
        {
            PageCount += 10;
        }
        public bool ApplyDiscount()
        {
            if ((PageCount > 100) && (Price > 1))
            {
                Price = Price / 2;
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
