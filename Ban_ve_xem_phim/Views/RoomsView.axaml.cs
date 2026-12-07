using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class RoomsView : UserControl
{
    private List<Room> _rooms = new();
    private int _index;

    public RoomsView()
    {
        InitializeComponent();
        Seats.EditMode = true;
        PType.ItemsSource = new[] { "2D", "3D", "IMAX", "4DX" };
        LoadRooms();
        Seats.Changed += Stats;

        var tools = new[] { TNormal, TVip, TCouple, TAisle, TMaint };
        void Tool(Button b, SeatType t) { Seats.Tool = t; Navigator.Activate(b, tools); }
        TNormal.Click += (_, _) => Tool(TNormal, SeatType.Normal);
        TVip.Click += (_, _) => Tool(TVip, SeatType.Vip);
        TCouple.Click += (_, _) => Tool(TCouple, SeatType.Couple);
        TAisle.Click += (_, _) => Tool(TAisle, SeatType.Aisle);
        TMaint.Click += (_, _) => Tool(TMaint, SeatType.Maintenance);

        RoomList.SelectionChanged += (_, _) => { if (RoomList.SelectedIndex >= 0) LoadRoom(RoomList.SelectedIndex); };
        BtnSave.Click += (_, _) => SaveCurrentRoom();
        BtnUndo.Click += (_, _) => { SavedMsg.IsVisible = false; LoadRoom(_index); };
        BtnPreview.Click += (_, _) => { };
        BtnAddRoom.Click += (_, _) => AddRoom();
        if (_rooms.Count > 1) RoomList.SelectedIndex = 1;
        else if (_rooms.Count > 0) RoomList.SelectedIndex = 0;
    }

    private void LoadRooms()
    {
        using var db = new CineTixDbContext();
        _rooms = db.Rooms.OrderBy(r => r.Id).ToList();
        RoomList.ItemsSource = _rooms;
    }

    private void AddRoom()
    {
        using (var db = new CineTixDbContext())
        {
            var room = new Room { Name = $"Phòng {_rooms.Count + 1:00}", Type = "2D", Seats = 120, Status = "Tắt" };
            db.Rooms.Add(room);
            db.SaveChanges();

            var layout = SeatLayoutFactory.Create(soldSeed: 100 + room.Id);
            foreach (var row in layout)
            {
                foreach (var s in row)
                {
                    db.RoomSeats.Add(new RoomSeat
                    {
                        RoomId = room.Id,
                        Row = s.Row,
                        Col = s.Col,
                        Label = s.Label,
                        Type = s.Type == SeatType.Sold ? SeatType.Normal : s.Type,
                    });
                }
            }
            db.SaveChanges();
        }
        LoadRooms();
        RoomList.SelectedIndex = _rooms.Count - 1;
    }

    private void SaveCurrentRoom()
    {
        if (_index < 0 || _index >= _rooms.Count) return;
        var room = _rooms[_index];
        var allSeats = Seats.Layout.SelectMany(r => r).ToList();
        int capacity = allSeats.Count(x => x.Type == SeatType.Normal)
                     + allSeats.Count(x => x.Type == SeatType.Vip)
                     + allSeats.Count(x => x.Type == SeatType.Couple) * 2;

        using (var db = new CineTixDbContext())
        {
            var dbRoom = db.Rooms.Find(room.Id);
            if (dbRoom != null)
            {
                dbRoom.Name = string.IsNullOrWhiteSpace(PName.Text) ? dbRoom.Name : PName.Text.Trim();
                dbRoom.Type = PType.SelectedItem as string ?? dbRoom.Type;
                dbRoom.Seats = capacity;
            }
            var existing = db.RoomSeats.Where(s => s.RoomId == room.Id).ToList();
            db.RoomSeats.RemoveRange(existing);
            foreach (var s in allSeats)
            {
                db.RoomSeats.Add(new RoomSeat { RoomId = room.Id, Row = s.Row, Col = s.Col, Label = s.Label, Type = s.Type });
            }
            db.SaveChanges();
        }
        LoadRooms();
        RoomList.SelectedIndex = _index;
        SavedMsg.IsVisible = true;
    }

    private void LoadRoom(int i)
    {
        if (i < 0 || i >= _rooms.Count) return;
        _index = i;
        SavedMsg.IsVisible = false;
        var room = _rooms[i];

        List<List<Seat>> layout;
        using (var db = new CineTixDbContext())
        {
            var dbSeats = db.RoomSeats.Where(s => s.RoomId == room.Id).OrderBy(s => s.Row).ThenBy(s => s.Col).ToList();
            if (dbSeats.Count > 0)
            {
                layout = dbSeats.GroupBy(s => s.Row).OrderBy(g => g.Key)
                    .Select(g => g.Select(s => new Seat { Label = s.Label, Type = s.Type, Row = s.Row, Col = s.Col }).ToList())
                    .ToList();
            }
            else
            {
                layout = SeatLayoutFactory.Create(soldSeed: 100 + room.Id);
                foreach (var seat in layout.SelectMany(r => r).Where(x => x.Type == SeatType.Sold)) seat.Type = SeatType.Normal;
            }
        }

        Seats.Load(layout);
        RoomTitle.Text = room.FullName;
        PName.Text = room.Name;
        PType.SelectedItem = room.Type;
        PRows.Text = layout.Count.ToString();
        PCols.Text = layout[0].Count.ToString();
        Stats();
    }

    private void Stats()
    {
        var all = Seats.Layout.SelectMany(r => r).ToList();
        int normal = all.Count(x => x.Type == SeatType.Normal), vip = all.Count(x => x.Type == SeatType.Vip);
        int couple = all.Count(x => x.Type == SeatType.Couple), maint = all.Count(x => x.Type == SeatType.Maintenance);
        SNormal.Text = normal.ToString(); SVip.Text = vip.ToString(); SCouple.Text = couple.ToString(); SMaint.Text = maint.ToString();
        STotal.Text = $"{normal + vip + couple * 2} ghế";
        SavedMsg.IsVisible = false;
    }
}
