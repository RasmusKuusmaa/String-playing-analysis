using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using violinanalysis.Models;
using violinanalysis.Services;

namespace violinanalysis.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly PdfService _pdfService;
        private ScoreDocument? _currentScore;
        private ObservableCollection<BitmapImage> _pdfPages;
        private int _currentPageIndex;

        public MainViewModel()
        {
            _pdfService = new PdfService();
            _pdfPages = new ObservableCollection<BitmapImage>();
            ImportPdfCommand = new RelayCommand(ExecuteImportPdf);
        }

        public ICommand ImportPdfCommand { get; }

        public ScoreDocument? CurrentScore
        {
            get => _currentScore;
            set => SetProperty(ref _currentScore, value);
        }

        public ObservableCollection<BitmapImage> PdfPages
        {
            get => _pdfPages;
            set => SetProperty(ref _pdfPages, value);
        }

        public int CurrentPageIndex
        {
            get => _currentPageIndex;
            set => SetProperty(ref _currentPageIndex, value);
        }

        private void ExecuteImportPdf(object? parameter)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                Title = "Select a Musical Score PDF"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    LoadPdf(openFileDialog.FileName);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(
                        $"Error loading PDF: {ex.Message}",
                        "Error",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Error);
                }
            }
        }

        private void LoadPdf(string filePath)
        {
            PdfPages.Clear();

            CurrentScore = new ScoreDocument
            {
                FilePath = filePath,
                FileName = Path.GetFileName(filePath),
                ImportedDate = DateTime.Now,
                PageCount = _pdfService.GetPageCount(filePath)
            };

            var pages = _pdfService.RenderAllPages(filePath);
            foreach (var page in pages)
            {
                PdfPages.Add(page);
            }

            CurrentPageIndex = 0;
        }
    }
}
