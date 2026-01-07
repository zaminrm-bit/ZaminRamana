using Domainlayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domainlayer.Data
{
    internal class AppDbContext
    {
        public Book[] GetAllBooks()
        {
            Book book1 = new()
            {
                Id = 1,
                Name = "Dede Qorqud"
            };
            Book book2 = new()
            {
                Id = 2,
                Name = "Qirmizi Kitab"
            };

            return new Book[] { book1, book2 };


            }
    }
}



            
                      
              
            
            
            
               
            
            




           

            
            
        
        
