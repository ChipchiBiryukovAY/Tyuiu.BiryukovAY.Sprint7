namespace Tyuiu.BiryukovAY.Sprint7.Project.V14.Lib
{
    public class DataService
    {
        public class Transport
        {
            public string TransportType { get; set; } = "";
            public int RouteNumber { get; set; }
            public DateTime StartDate { get; set; }
            public string StartStop { get; set; } = "";
            public string EndStop { get; set; } = "";
            public int TravelTime { get; set; }
            public string Notes { get; set; } = "";
        }

        public List<Transport> LoadFromFile(string path)
        {
            List<Transport> data = new List<Transport>();

            try
            {
                if (!File.Exists(path))
                    return data;

                string[] lines = File.ReadAllLines(path);
                foreach (string line in lines.Skip(1)) 
                {
                    string[] values = line.Split(';');
                    if (values.Length >= 7)
                    {
                        data.Add(new Transport
                        {
                            TransportType = values[0] ?? "",
                            RouteNumber = int.Parse(values[1]),
                            StartDate = DateTime.Parse(values[2]),
                            StartStop = values[3] ?? "",
                            EndStop = values[4] ?? "",
                            TravelTime = int.Parse(values[5]),
                            Notes = values[6] ?? ""
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки файла: {ex.Message}");
            }

            return data;
        }

        public void SaveToFile(List<Transport> data, string path)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(path))
                {
                    writer.WriteLine("TransportType;RouteNumber;StartDate;StartStop;EndStop;TravelTime;Notes");
                    foreach (var item in data)
                    {
                        writer.WriteLine($"{item.TransportType};{item.RouteNumber};{item.StartDate:dd.MM.yyyy};{item.StartStop};{item.EndStop};{item.TravelTime};{item.Notes}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения файла: {ex.Message}");
            }
        }

        public List<Transport> SearchData(List<Transport> data, string searchText)
        {
            if (data == null) return new List<Transport>();

            return data.Where(x =>
                x.TransportType.Contains(searchText) ||
                x.RouteNumber.ToString().Contains(searchText) ||
                x.StartStop.Contains(searchText) ||
                x.EndStop.Contains(searchText) ||
                x.Notes.Contains(searchText)).ToList();
        }

        public List<Transport> FilterByTransportType(List<Transport> data, string transportType)
        {
            if (data == null) return new List<Transport>();
            if (string.IsNullOrEmpty(transportType)) return data;
            return data.Where(x => x.TransportType == transportType).ToList();
        }

        public List<Transport> SortByRouteNumber(List<Transport> data, bool ascending = true)
        {
            if (data == null) return new List<Transport>();
            return ascending ?
                data.OrderBy(x => x.RouteNumber).ToList() :
                data.OrderByDescending(x => x.RouteNumber).ToList();
        }

        public int GetTotalRoutes(List<Transport> data) => data?.Count ?? 0;
        public double GetAverageTravelTime(List<Transport> data) => data?.Average(x => x.TravelTime) ?? 0;
        public int GetMinTravelTime(List<Transport> data) => data?.Min(x => x.TravelTime) ?? 0;
        public int GetMaxTravelTime(List<Transport> data) => data?.Max(x => x.TravelTime) ?? 0;
        public int GetTotalTravelTime(List<Transport> data) => data?.Sum(x => x.TravelTime) ?? 0;

        public Dictionary<string, int> GetTransportTypeStats(List<Transport> data)
        {
            if (data == null) return new Dictionary<string, int>();
            return data.GroupBy(x => x.TransportType)
                      .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
