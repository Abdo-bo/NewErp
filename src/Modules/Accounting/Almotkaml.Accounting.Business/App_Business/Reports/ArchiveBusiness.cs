using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Linq;
using Almotkaml.Accounting.Abstraction;
using System.Collections.Generic;
using System;

namespace Almotkaml.Accounting.Business.App_Business.Reports
{
    public sealed class ArchiveBusiness : Business, IArchiveBusiness
    {
        public ArchiveBusiness(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
            => (ApplicationUser.Permissions.GovernmentBill 
                || ApplicationUser.Permissions.Custody
                || ApplicationUser.Permissions.ManualEntry)
                    && permission;

        public ArchiveModel Prepare()
        {
            if (!HavePermission())
                return Null<ArchiveModel>(RequestState.NoPermission);

            return new ArchiveModel()
            {
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                DateTo = ApplicationUser.NowDate.FormatToString(),
            };
        }

        public bool Search(ArchiveModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var archiveGrid = new List<ArchiveGridRow>();
            if(model.DocumentsType == DocumentsType.Bills || model.DocumentsType == null)
                if (ApplicationUser.Permissions.GovernmentBill || ApplicationUser.Permissions.BillBond
                    || ApplicationUser.Permissions.BillCash)
                {
                    archiveGrid.AddRange(UnitOfWork.GovernmentBills
                 .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                 .ToArchiveGrid());

                    foreach (var item in archiveGrid)
                    {
                        item.ImageIDs = UnitOfWork.GovernmentBills.GetBillImagesIds(item.DocID).AsIList();
                    }
                }


            if (model.DocumentsType == DocumentsType.Custodies || model.DocumentsType == null)
                if (ApplicationUser.Permissions.GovernmentCustody || ApplicationUser.Permissions.Custody)
            {
                archiveGrid.AddRange(UnitOfWork.GovernmentCustodies
              .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
              .ToArchiveGrid());

                foreach (var item in archiveGrid)
                {
                    item.ImageIDs = UnitOfWork.GovernmentCustodies.GetCustodyImagesIds(item.DocID).AsIList();
                }
            }

            if (model.DocumentsType == DocumentsType.Entries || model.DocumentsType == null)
                if (ApplicationUser.Permissions.ManualEntry)
            {
                archiveGrid.AddRange(UnitOfWork.Entries
            .GetAllByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
            .ToArchiveGrid());

                foreach (var item in archiveGrid)
                {
                    item.ImageIDs = UnitOfWork.Entries.GetEntryImagesIds(item.DocID).AsIList();
                        if (item.DocID == 10453)
                        {

                        }
                    }
            }
            //  ImageIds ,

            model.ArchiveGrid = archiveGrid;

            return true; //model.Grid.Any() || Fail(Messages.NoResults);
        }

        public bool Report(ArchiveModel model,long DocId, DocumentsType DocType)
        {
            if (!HavePermission())
                return false;

            //var doc;
            var archiveGrid = new List<ArchiveGridRow>();

            if (DocType == DocumentsType.Bills)
                if (ApplicationUser.Permissions.GovernmentBill || ApplicationUser.Permissions.BillBond
                    || ApplicationUser.Permissions.BillCash)
                {
                    archiveGrid = UnitOfWork.GovernmentBills.GetWithImg(DocId)
                    .Select(a=> new ArchiveGridRow()
                    {
                        DocID=a.GovernmentBillId,
                        Img=a.Image,
                        ImgName = DateTime.Now.ToString("yy-MMM-dd ddd_hh_mm_ss"),
                    }).ToList();
                    
                }


            if (DocType == DocumentsType.Custodies )
                if (ApplicationUser.Permissions.GovernmentCustody || ApplicationUser.Permissions.Custody)
                {
                    archiveGrid = UnitOfWork.GovernmentCustodies.GetWithImg(DocId)
                    .Select(a => new ArchiveGridRow()
                    {
                        DocID = a.GovernmentCustodyId,
                        Img = a.Image,
                        ImgName = DateTime.Now.ToString("yy-MMM-dd ddd_hh_mm_ss"),
                    }).ToList();
                }

            if (DocType == DocumentsType.Entries )
                if (ApplicationUser.Permissions.ManualEntry)
                {
                    archiveGrid = UnitOfWork.Entries.GetWithImg(DocId)
                      .Select(a => new ArchiveGridRow()
                      {
                          DocID = a.EntryId,
                          Img = a.Image,
                          ImgName = DateTime.Now.ToString("yy-MMM-dd ddd_hh_mm_ss"),
                      }).ToList();
                }
            //  ImageIds ,

            model.ArchiveGrid = archiveGrid;
            return true;
        }
    }
}