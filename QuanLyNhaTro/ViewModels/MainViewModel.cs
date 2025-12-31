using Quanlynhatro.Models;
using System.Collections.ObjectModel;

namespace Quanlynhatro.ViewModels;

public class MainViewModel : BaseViewModel
{
    public RoomViewModel RoomVM { get; set; }

    public string RoomName { get; set; } = "";
    public decimal RoomPrice { get; set; }

    public MainViewModel()
    {
        RoomVM = new RoomViewModel();
    }

    public void AddRoom()
    {
        RoomVM.Rooms.Add(new Room
        {
            RoomName = RoomName,
            Price = RoomPrice,
            IsOccupied = false
        });

        RoomVM.Save();
        RoomName = "";
        RoomPrice = 0;

        OnPropertyChanged(nameof(RoomVM));
    }
}
