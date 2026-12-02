using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryManagement.BLL.Model
{
    public class Product
    {

        int ID {  get; set; }
        
        string Name { get; set; }

        int Quantity { get; set; }

        decimal Price { get; set; }

        int CategoryID { get; set; }

        DateTime CreatedDate { get; set; }

        DateTime UpdatedDate { get; set; }

        bool IsActive { get; set; }

    }
}
