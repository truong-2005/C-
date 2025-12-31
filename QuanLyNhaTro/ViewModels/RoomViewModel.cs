using Quanlynhatro.Models;
using Quanlynhatro.Services;
using System.Collections.ObjectModel;

namespace Quanlynhatro.ViewModels;

public class RoomViewModel : BaseViewModel
{
    private JsonService<Room> _service =
        new("Data/rooms.json");

    public ObservableCollection<Room> Rooms { get; set; }

    public RoomViewModel()
    {
        Rooms = new ObservableCollection<Room>(_service.Load());
    }

    public void Save()
    {
        _service.Save(Rooms.ToList());
    }
}
