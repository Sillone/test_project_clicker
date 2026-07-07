namespace UI.Overlay{
    public class PopUpContent{
        public string Title { get; }
        public string Message { get; }

        public PopUpContent(string title, string message){
            Title = title;
            Message = message;
        }
    }
}