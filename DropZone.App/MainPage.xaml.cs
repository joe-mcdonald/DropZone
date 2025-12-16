namespace DropZone.App;
using System.Net.Http.Json;
using DropZone.App.Models;



public partial class MainPage : ContentPage
{
	private static readonly HttpClient _http =
        new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5117")
        };


    public MainPage()
    {
        InitializeComponent();
    }



    private async void OnCreateRoomClicked(object sender, EventArgs e)
    {

		try
        {
            var response = await _http.PostAsync("/api/rooms", null);
            response.EnsureSuccessStatusCode();

            var room = await response.Content.ReadFromJsonAsync<RoomResponse>();

            RoomCodeLabel.Text = room!.RoomId;
            ExpiryLabel.Text = $"Expires at {room.ExpiresAt:t}";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }

        // StatusLabel.Text = "Creating room...";

        // // TODO: call backend API
        // await Task.Delay(500);

        // // Temporary placeholder
        // string roomCode = "12345";

        // StatusLabel.Text = $"Room created: {roomCode}";
    }

    private async void OnJoinRoomClicked(object sender, EventArgs e)
    {
        var roomCode = RoomCodeEntry.Text;

        if (string.IsNullOrWhiteSpace(roomCode) || roomCode.Length != 5)
        {
            StatusLabel.Text = "Please enter a valid 5-digit room code.";
            return;
        }

        StatusLabel.Text = $"Joining room {roomCode}...";

        // TODO: connect to SignalR
        await Task.Delay(500);

        StatusLabel.Text = $"Joined room {roomCode}";
    }
}