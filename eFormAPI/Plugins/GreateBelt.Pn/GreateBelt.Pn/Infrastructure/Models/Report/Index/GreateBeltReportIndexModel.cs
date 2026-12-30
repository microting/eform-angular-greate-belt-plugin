// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace GreateBelt.Pn.Infrastructure.Models.Report.Index
{
    using System;

    public class GreateBeltReportIndexModel
    {
        public int Id { get; set; }
        public string CustomField1 { get; set; }
        public string CustomField2 { get; set; }
        public string CustomField3 { get; set; }
        public string CustomField4 { get; set; }
        public string CustomField5 { get; set; }
        public string CustomField6 { get; set; }
        public int TemplateId { get; set; }
        public int ItemId { get; set; }
        public DateTime? DoneAtUserEditable { get; set; }
        public string DoneBy { get; set; }
        public string ItemName { get; set; }
        public bool IsArchived { get; set; }
    }
}
