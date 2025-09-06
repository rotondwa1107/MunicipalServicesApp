using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using MunicipalServicesApp.Models;


namespace MunicipalServicesApp.Services
{
    public class IssueRepository
    {
        private readonly List<Issue> _issues = new List<Issue>();
        private readonly string _filePath;

        public IssueRepository(string storageFilePath)
        {
            _filePath = storageFilePath;
            Load();
        }

        public IssueRepository(List<Issue> issues, string filePath)
        {
            _issues = issues;
            _filePath = filePath;
        }

        public IReadOnlyList<Issue> GetAll() => _issues.AsReadOnly();

        public void Add(Issue issue)
        {
            _issues.Add(issue);
            Save();
        }

        private void Save()
        {
            try
            {
                var serializer = new DataContractJsonSerializer(typeof(List<Issue>));
                using (var fs = new FileStream(_filePath, FileMode.Create))
                {
                    serializer.WriteObject(fs, _issues);
                }
            }
            catch (Exception)
            {
                // For student app: ignore or log to a file. Do not crash UI.
            }
        }

        private void Load()
        {
            try
            {
                if (!File.Exists(_filePath)) return;
                var serializer = new DataContractJsonSerializer(typeof(List<Issue>));
                using (var fs = new FileStream(_filePath, FileMode.Open))
                {
                    var data = serializer.ReadObject(fs) as List<Issue>;
                    if (data != null) _issues.AddRange(data);
                }
            }
            catch (Exception)
            {
                // Corrupt file? start with empty list.
            }
        }
    }
}
