using System;
using System.Collections.Generic;
using System.IO;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Services
{
    internal class DataContractJsonSerializer
    {
        private Type type;

        public DataContractJsonSerializer(Type type)
        {
            this.type = type;
        }

        internal List<Issue> ReadObject(FileStream fs)
        {
            throw new NotImplementedException();
        }

        internal void WriteObject(FileStream fs, List<Issue> issues)
        {
            throw new NotImplementedException();
        }
    }
}