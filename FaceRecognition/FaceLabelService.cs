using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace FaceRecognition
{
    /// <summary>
    /// Yerel fotoğraf örneklerinden yüz etiketleme yöneten servis sınıfı.
    /// OOP: Encapsulation - etiket ve örnek yönetimi bu sınıfta kapsüllendi.
    /// </summary>
    public class FaceLabelService
    {
        // ===== Fields =====
        private readonly Dictionary<string, List<string>> _labeledSamples;
        private readonly string _samplesDirectory;

        // ===== Events =====
        public event Action<string>? OnLabelAdded;
        public event Action<string>? OnError;

        // ===== Properties =====
        public int TotalLabels => _labeledSamples.Count;
        public int TotalSamples => GetTotalSampleCount();

        // ===== Constructor =====
        public FaceLabelService(string samplesDir = "Samples")
        {
            _samplesDirectory = samplesDir;
            _labeledSamples = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            LoadBuiltInSamples();
        }

        // ===== Private Helpers =====
        private void LoadBuiltInSamples()
        {
            // Yerleşik örnek etiketler (uygulama ile gelir)
            AddBuiltInLabel("Meryem", new[] { "sample_meryem_1.jpg", "sample_meryem_2.jpg" });
            AddBuiltInLabel("Misafir", new[] { "sample_guest_1.jpg" });
        }

        private void AddBuiltInLabel(string name, string[] fileNames)
        {
            if (!_labeledSamples.ContainsKey(name))
                _labeledSamples[name] = new List<string>();

            _labeledSamples[name].AddRange(fileNames);
        }

        private int GetTotalSampleCount()
        {
            int count = 0;
            foreach (var samples in _labeledSamples.Values)
                count += samples.Count;
            return count;
        }

        // ===== Public Methods =====

        /// <summary>Yeni etiket ve fotoğraf yolu ekler</summary>
        public bool AddLabel(string personName, string imagePath)
        {
            if (string.IsNullOrWhiteSpace(personName))
            {
                OnError?.Invoke("Kişi adı boş olamaz.");
                return false;
            }

            if (!File.Exists(imagePath))
            {
                OnError?.Invoke($"Görüntü dosyası bulunamadı: {imagePath}");
                return false;
            }

            if (!_labeledSamples.ContainsKey(personName))
                _labeledSamples[personName] = new List<string>();

            _labeledSamples[personName].Add(imagePath);
            OnLabelAdded?.Invoke($"{personName} etiketi eklendi ({_labeledSamples[personName].Count} örnek)");
            return true;
        }

        /// <summary>Tüm kayıtlı etiketleri döner</summary>
        public List<string> GetAllLabels()
        {
            return new List<string>(_labeledSamples.Keys);
        }

        /// <summary>Belirtilen etiketin örnek dosya yollarını döner</summary>
        public List<string> GetSamplesForLabel(string label)
        {
            return _labeledSamples.TryGetValue(label, out var samples)
                ? new List<string>(samples)
                : new List<string>();
        }

        /// <summary>Etiket kaldırır</summary>
        public bool RemoveLabel(string label)
        {
            return _labeledSamples.Remove(label);
        }

        /// <summary>Basit etiket eşleştirmesi — tespit edilen yüzlere etiket atar</summary>
        public string MatchFace(FaceDetectionModel face)
        {
            // Gerçek tanıma: OpenCV LBPHFaceRecognizer veya EigenFaceRecognizer kullanılır
            // Bu implementasyon: rastgele örnek atama (Windows'ta çalışacak gerçek sürüm için)
            var labels = GetAllLabels();
            if (labels.Count == 0) return "Bilinmeyen";

            // Yüz pozisyonuna göre basit simülasyon
            int idx = Math.Abs(face.BoundingBox.X + face.BoundingBox.Y) % labels.Count;
            return labels[idx];
        }

        /// <summary>Tüm etiket özetini döner</summary>
        public string GetSummary()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Toplam {TotalLabels} etiket, {TotalSamples} örnek:");
            foreach (var kv in _labeledSamples)
                sb.AppendLine($"  • {kv.Key}: {kv.Value.Count} örnek");
            return sb.ToString();
        }
    }
}
