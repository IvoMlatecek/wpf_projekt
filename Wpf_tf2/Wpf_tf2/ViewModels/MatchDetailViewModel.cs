using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using tf2_database.Data;
using tf2_database.Helpers;
using tf2_database.Models;

namespace tf2_database.ViewModels
{
    public class MatchDetailViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        public Match Match { get; }
        public ObservableCollection<Comment> Comments { get; } = new();
        public ObservableCollection<MatchPlayer> Players { get; } = new();

        private string _author = ""; public string NewAuthor { get => _author; set => SetField(ref _author, value); }
        private string _content = ""; public string NewContent { get => _content; set => SetField(ref _content, value); }

        private Comment? _selectedComment;
        public Comment? SelectedComment
        {
            get => _selectedComment;
            set { SetField(ref _selectedComment, value); OnPropertyChanged(nameof(IsCommentSelected)); }
        }
        public bool IsCommentSelected => SelectedComment != null;

        public string EmbedUrl => BuildEmbedUrl(Match.VideoUrl);

        public ICommand AddCommentCommand { get; }
        public ICommand EditCommentCommand { get; }
        public ICommand DeleteCommentCommand { get; }
        public ICommand SelectCommentCommand { get; }

        public MatchDetailViewModel(DatabaseService db, Match match)
        {
            _db = db;
            Match = match;
            AddCommentCommand    = new RelayCommand(AddComment,
                () => !string.IsNullOrWhiteSpace(NewAuthor) && !string.IsNullOrWhiteSpace(NewContent));
            EditCommentCommand   = new RelayCommand(EditComment,  () => SelectedComment != null);
            DeleteCommentCommand = new RelayCommand(DeleteComment, () => SelectedComment != null);
            SelectCommentCommand = new RelayCommand<Comment>(c => { SelectedComment = c; Populate(); });
            LoadData();
        }

        private void LoadData()
        {
            Comments.Clear();
            foreach (var c in _db.GetComments(Match.Id)) Comments.Add(c);
            Players.Clear();
            foreach (var p in _db.GetMatchPlayers(Match.Id)) Players.Add(p);
        }

        private void AddComment()
        {
            _db.AddComment(new Comment { MatchId = Match.Id, AuthorName = NewAuthor, Content = NewContent });
            NewAuthor = ""; NewContent = ""; LoadData();
        }

        private void EditComment()
        {
            if (SelectedComment == null) return;
            SelectedComment.AuthorName = NewAuthor;
            SelectedComment.Content = NewContent;
            _db.UpdateComment(SelectedComment);
            SelectedComment = null; NewAuthor = ""; NewContent = "";
            LoadData();
        }

        private void DeleteComment()
        {
            if (SelectedComment == null) return;
            if (MessageBox.Show("Delete comment?", "Confirm",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            { _db.DeleteComment(SelectedComment.Id); SelectedComment = null; LoadData(); }
        }

        private void Populate()
        {
            if (SelectedComment == null) return;
            NewAuthor = SelectedComment.AuthorName;
            NewContent = SelectedComment.Content;
        }

        private static string BuildEmbedUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return "";
            if (url.Contains("youtube.com/watch?v="))
                return url.Replace("youtube.com/watch?v=", "youtube.com/embed/").Split('&')[0];
            if (url.Contains("youtu.be/"))
            {
                var id = url.Split("youtu.be/").Last().Split('?')[0];
                return $"https://www.youtube.com/embed/{id}";
            }
            return url;
        }
    }
}
