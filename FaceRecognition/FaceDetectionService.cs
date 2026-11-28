using System;
using System.Collections.Generic;
using System.Drawing;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    /// <summary>
    /// OpenCV Haar Cascade ile yüz tespiti yapan servis sınıfı.
    /// OOP: Encapsulation - kamera ve cascade gizlendi; dışa yalnızca yüksek seviye metotlar açıldı.
    /// </summary>
    public class FaceDetectionService : IDisposable
    {
        // ===== Fields =====
        private VideoCapture? _capture;
        private CascadeClassifier? _faceCascade;
        private bool _isRunning;
        private bool _disposed;
        private Thread? _captureThread;

        // ===== Events =====
        public event Action<Bitmap, List<FaceDetectionModel>>? OnFrameCaptured;
        public event Action<string>? OnError;
        public event Action<string>? OnStateChanged;

        // ===== Properties =====
        public bool IsRunning => _isRunning;
        public int MinFaceSize { get; set; } = 60;
        public double ScaleFactor { get; set; } = 1.1;
        public int MinNeighbors { get; set; } = 5;

        // ===== Constructor =====
        public FaceDetectionService()
        {
            _faceCascade = new CascadeClassifier();
            LoadDefaultCascade();
        }

        // ===== Private Helpers =====
        private void LoadDefaultCascade()
        {
            // OpenCV'nin dahili Haar Cascade dosyasını yükler
            var cascadePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "haarcascade_frontalface_default.xml"
            );

            if (!File.Exists(cascadePath))
            {
                // Fallback: OpenCV'nin kurulum klasöründen bul
                cascadePath = FindCascadeFile();
            }

            if (!string.IsNullOrEmpty(cascadePath) && File.Exists(cascadePath))
            {
                _faceCascade!.Load(cascadePath);
                OnStateChanged?.Invoke("Cascade Yüklendi");
            }
            else
            {
                OnError?.Invoke("Yüz cascade dosyası bulunamadı. haarcascade_frontalface_default.xml dosyasını uygulama klasörüne kopyalayın.");
            }
        }

        private string FindCascadeFile()
        {
            // OpenCV'nin yaygın kurulum yollarını tara
            var searchPaths = new[]
            {
                @"C:\tools\opencv\build\etc\haarcascades\haarcascade_frontalface_default.xml",
                @"C:\opencv\build\etc\haarcascades\haarcascade_frontalface_default.xml",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    @"opencv\build\etc\haarcascades\haarcascade_frontalface_default.xml")
            };

            foreach (var p in searchPaths)
                if (File.Exists(p)) return p;

            return string.Empty;
        }

        // ===== Public Methods =====

        /// <summary>Kamerayı başlatır ve yüz tespiti döngüsünü açar</summary>
        public void StartCamera(int cameraIndex = 0)
        {
            if (_isRunning) return;

            _capture = new VideoCapture(cameraIndex);
            if (!_capture.IsOpened())
            {
                OnError?.Invoke($"Kamera {cameraIndex} açılamadı.");
                return;
            }

            _isRunning = true;
            OnStateChanged?.Invoke("Kamera Açık");

            _captureThread = new Thread(CaptureLoop)
            {
                IsBackground = true,
                Name = "FaceCaptureThread"
            };
            _captureThread.Start();
        }

        /// <summary>Kamerayı durdurur</summary>
        public void StopCamera()
        {
            _isRunning = false;
            _captureThread?.Join(2000);
            _capture?.Release();
            _capture?.Dispose();
            _capture = null;
            OnStateChanged?.Invoke("Kamera Kapalı");
        }

        /// <summary>Statik görüntü dosyasından yüz tespit eder</summary>
        public List<FaceDetectionModel> DetectFacesFromFile(string filePath)
        {
            using var mat = Cv2.ImRead(filePath);
            if (mat.Empty())
            {
                OnError?.Invoke("Görüntü dosyası yüklenemedi.");
                return new List<FaceDetectionModel>();
            }

            var faces = DetectFaces(mat);
            var bitmap = BitmapConverter.ToBitmap(mat);
            OnFrameCaptured?.Invoke(bitmap, faces);
            return faces;
        }

        // ===== Private Methods =====

        private void CaptureLoop()
        {
            using var frame = new Mat();
            while (_isRunning)
            {
                _capture!.Read(frame);
                if (frame.Empty()) continue;

                var faces = DetectFaces(frame);
                DrawFaceRectangles(frame, faces);

                var bitmap = BitmapConverter.ToBitmap(frame);
                OnFrameCaptured?.Invoke(bitmap, faces);

                Thread.Sleep(33); // ~30 FPS
            }
        }

        private List<FaceDetectionModel> DetectFaces(Mat frame)
        {
            var results = new List<FaceDetectionModel>();

            if (_faceCascade == null || _faceCascade.Empty()) return results;

            using var gray = new Mat();
            Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);

            var rects = _faceCascade.DetectMultiScale(
                gray,
                scaleFactor: ScaleFactor,
                minNeighbors: MinNeighbors,
                minSize: new OpenCvSharp.Size(MinFaceSize, MinFaceSize)
            );

            int index = 0;
            foreach (var r in rects)
            {
                var model = new FaceDetectionModel(
                    new System.Drawing.Rectangle(r.X, r.Y, r.Width, r.Height),
                    $"Yüz {index + 1}",
                    0.85 + (index * 0.01) // placeholder confidence
                );
                results.Add(model);
                index++;
            }

            return results;
        }

        private void DrawFaceRectangles(Mat frame, List<FaceDetectionModel> faces)
        {
            foreach (var face in faces)
            {
                var rect = new OpenCvSharp.Rect(
                    face.BoundingBox.X, face.BoundingBox.Y,
                    face.BoundingBox.Width, face.BoundingBox.Height
                );

                Cv2.Rectangle(frame, rect, Scalar.LimeGreen, 2);

                Cv2.PutText(
                    frame,
                    face.GetDisplayLabel(),
                    new OpenCvSharp.Point(rect.X, rect.Y - 10),
                    HersheyFonts.HersheySimplex,
                    0.6,
                    Scalar.LimeGreen,
                    2
                );
            }
        }

        // ===== IDisposable =====
        public void Dispose()
        {
            if (!_disposed)
            {
                StopCamera();
                _faceCascade?.Dispose();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
