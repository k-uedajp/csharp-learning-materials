using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductManager.Models;

namespace ProductManager.Services
{
    /// <summary>為替レートを取得するAPIの窓口。</summary>
    public interface IExchangeRateApi
    {
        /// <summary>baseCurrency の1単位が、quoteCurrency でいくらかを取得する。</summary>
        Task<ExchangeRate> GetRateAsync(string baseCurrency, string quoteCurrency);
    }
}
