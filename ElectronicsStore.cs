using System;
using System.Collections.Generic;

public class ElectronicsStore
{
    private List<ElectronicDevice> devices;

    public ElectronicsStore()
    {
        devices = new List<ElectronicDevice>();
    }

    // Add device
    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"{device.Brand} added to the store.");
    }

    // Remove device
    public void RemoveDevice(ElectronicDevice device)
    {
        if (devices.Remove(device))
        {
            Console.WriteLine($"{device.Brand} removed from the store.");
        }
        else
        {
            Console.WriteLine("Device not found in the store.");
        }
    }

    // Show all details 
    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\n Device Details");

        foreach (var device in devices)
        {
            device.ShowInfo();  

            // Downcasting to access child methods
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone smartphone)
            {
                smartphone.EnableCamera();
            }

            Console.WriteLine(); 
        }
    }
}
