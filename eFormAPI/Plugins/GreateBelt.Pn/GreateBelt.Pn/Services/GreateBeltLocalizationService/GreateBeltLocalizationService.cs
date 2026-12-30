// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace GreateBelt.Pn.Services.GreateBeltLocalizationService
{
    using Microsoft.Extensions.Localization;
    using Microting.eFormApi.BasePn.Localization.Abstractions;

    public class GreateBeltLocalizationService(IEformLocalizerFactory factory) : IGreateBeltLocalizationService
    {
        private readonly IStringLocalizer _localizer = factory.Create(typeof(EformGreateBeltPlugin));

        public string GetString(string key)
        {
            var str = _localizer[key];
            return str.Value;
        }

        public string GetString(string format, params object[] args)
        {
            var message = _localizer[format];
            if (message?.Value == null)
            {
                return null;
            }

            return string.Format(message.Value, args);
        }
    }
}
