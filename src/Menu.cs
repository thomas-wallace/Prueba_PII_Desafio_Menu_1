using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa el conjunto de platillos <see cref="Dish"/> disponibles en el
    /// restaurante.
    /// </summary>
    public class Menu
    {
        private List<Dish> dishes = new List<Dish>();
        

        public Menu()
        {
        }

        public void AddDish(Dish dish)
        {
            this.dishes.Add(dish);
        }
        public Dish GetDishByName(string dishName)
        {
            try
            {
                foreach (var dish in dishes)
                {
                    if (dish.Name == dishName)
                    {
                        return dish;
                    }
                }

                throw new AggregateException("No se encontro ningun platillo con ese nombre");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        public void RemoveDish(Dish dishName)
        {
            try
            {
                foreach (var dish in dishes)
                {
                    if (dish == dishName)
                    { 
                        
                        dishes.Remove(dish);
                    }
                }

                throw new AggregateException("No se encontro ningun platillo con ese nombre");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        
    }
}