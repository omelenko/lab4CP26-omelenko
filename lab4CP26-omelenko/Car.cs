using System;
using System.Collections.Generic;
using System.Text;

namespace lab4CP26_omelenko;

public class Car
{
    public int Id { get; set; }
    public string Type { get; set; }
    public string Model { get; set; }
    public string Manufacturer { get; set; }
    public string Provider { get; set; }
    public Decimal Price { get; set; }

    public Car(string type, string model, string manufacturer, string provider, Decimal price)
    {
        Type = type;
        Model = model;
        Manufacturer = manufacturer;
        Provider = provider;
        Price = price;
    }

    public override string ToString()
    {
        return Type + "\n" + Model + "\n" + Manufacturer + "\n" + Price.ToString();
    }
}
