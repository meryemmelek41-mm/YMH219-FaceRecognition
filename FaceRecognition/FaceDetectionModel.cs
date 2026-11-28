using System;
using System.Drawing;

namespace FaceRecognition
{
    /// <summary>
    /// Tespit edilen yüz bilgilerini tutan model sınıfı.
    /// OOP: Encapsulation - tüm yüz verisi bu modelde kapsüllendi.
    /// </summary>
    public class FaceDetectionModel
    {
        // ===== Properties =====

        /// <summary>Yüzün görüntüdeki koordinatları ve boyutu</summary>
        public Rectangle BoundingBox { get; set; }

        /// <summary>Yüz etiketi / tanınan kişi adı</summary>
        public string Label { get; set; }

        /// <summary>Tanıma güven skoru (0.0 - 1.0)</summary>
        public double Confidence { get; set; }

        /// <summary>Tespit zaman damgası</summary>
        public DateTime DetectedAt { get; set; }

        /// <summary>Çerçeve numarası (kamera akışı için)</summary>
        public int FrameIndex { get; set; }

        // ===== Constructor =====

        public FaceDetectionModel()
        {
            DetectedAt = DateTime.Now;
            Label = "Bilinmeyen";
            Confidence = 0.0;
        }

        public FaceDetectionModel(Rectangle box, string label, double confidence) : this()
        {
            BoundingBox = box;
            Label = label;
            Confidence = confidence;
        }

        // ===== Methods =====

        /// <summary>Görüntü üzerine çizim için etiket metni oluşturur</summary>
        public string GetDisplayLabel()
        {
            return $"{Label} ({Confidence:P0})";
        }

        /// <summary>Liste öğesi için özet metni</summary>
        public override string ToString()
        {
            return $"[{DetectedAt:HH:mm:ss}] {Label} - Güven: {Confidence:P0} | Konum: ({BoundingBox.X},{BoundingBox.Y})";
        }

        /// <summary>Yüz merkez noktasını döner</summary>
        public Point GetCenter()
        {
            return new Point(
                BoundingBox.X + BoundingBox.Width / 2,
                BoundingBox.Y + BoundingBox.Height / 2
            );
        }
    }
}
