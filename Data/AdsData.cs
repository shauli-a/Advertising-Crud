namespace AdvertisingCrud.Data
{

    using System.Text.Json;
    using AdvertisingCrud.Models;


    public class AdsData
    {
        private readonly string _filePath = "Data/ads.json";
        public List<Advertiesment> GetAds()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Advertiesment>();
            }
            var jsonData = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Advertiesment>>(jsonData) ?? new List<Advertiesment>();
        }
        public void SaveAds(List<Advertiesment> ads)
        {
            var jsonData = JsonSerializer.Serialize(ads, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, jsonData);
        }
        public int GetNextId()
        {
            var ads = GetAds();
            return ads.Count == 0 ? 1 : ads.Max(a => a.Id) + 1;
        }

        public bool DeleteAd(int id)
        {
            var ads = GetAds();
            var adToDelete = ads.FirstOrDefault(a => a.Id == id);
            if (adToDelete == null)
            {
                return false;
            }
            else
            {
                ads.Remove(adToDelete);
                SaveAds(ads);
                return true;
            }
        }

        public bool UpdateAd(Advertiesment updatedAd)
        {
            var ads = GetAds();
            var index = ads.FindIndex(a => a.Id == updatedAd.Id);
            if (index != -1)
            {
                ads[index] = updatedAd;
                SaveAds(ads);
                return true;
            }
            else 
            {
                return false;
            }
        }
        public bool AddAd(Advertiesment newAd)
        {
            var ads = GetAds();
            newAd.Id = GetNextId();
            ads.Add(newAd);
            SaveAds(ads);
            return true;
        }
    }
}
