using AutoMapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/portaldocumentthaythe")]
    [Authorize]
    public class PortalDocumentThayTheController: ApiControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPortalDocumentThayTheRepository _portalDocumentThayTheRepository;
        private readonly IDocumentRepository _DocumentRepository;
        public PortalDocumentThayTheController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IPortalDocumentThayTheRepository portalDocumentThayTheRepository, IDocumentRepository DocumentRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _portalDocumentThayTheRepository = portalDocumentThayTheRepository;
            _DocumentRepository = DocumentRepository;
        }

        [Route("getbyid")]
        [HttpGet]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var modelVm = _portalDocumentThayTheRepository.GetDanhSachVanBanThayThe(id).ToList();

                var modelThayThe = _portalDocumentThayTheRepository.GetMulti(x => x.IdVanBanThayThe == id).Select(x => x.IdVanBan).ToList();
                modelThayThe.Union(modelVm.Select(x => x.IdVanBanThayThe));
                response = request.CreateResponse(HttpStatusCode.OK, new {
                    data = modelVm,
                    dathaythes = modelThayThe
                });
                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        public HttpResponseMessage Add(HttpRequestMessage request, int id, List<PortalDocumentThayTheViewModel> portalDocumentViewModels )
        {
            HttpResponseMessage response = null;

            PortalDocumentThayThe DocThayThe = new PortalDocumentThayThe();

            foreach(var item in portalDocumentViewModels)
            {
                DocThayThe.IdVanBan = id;
                DocThayThe.IdVanBanThayThe = item.IdVanBanThayThe;
                DocThayThe.IdLoaiThayThe = item.IdLoaiThayThe;

                _portalDocumentThayTheRepository.Add(DocThayThe);
                _unitOfWork.Commit();
            }

            response = request.CreateResponse(HttpStatusCode.Created, id);

            return response;
        }

        [Route("update")]
        [HttpPut]
        public HttpResponseMessage Update(HttpRequestMessage request, int id, List<PortalDocumentThayTheViewModel> portalDocumentViewModels)
        {
            HttpResponseMessage response = null;

            PortalDocumentThayThe DocThayThe = new PortalDocumentThayThe();

            _portalDocumentThayTheRepository.DeleteMulti(x => x.IdVanBan == id);
            _unitOfWork.Commit();

            foreach (var item in portalDocumentViewModels)
            {
                DocThayThe.IdVanBan = id;
                DocThayThe.IdVanBanThayThe = item.IdVanBanThayThe;
                DocThayThe.IdLoaiThayThe = item.IdLoaiThayThe;
                _portalDocumentThayTheRepository.Add(DocThayThe);
                _unitOfWork.Commit();

                int thaythe = 0;
                if(item.IdLoaiThayThe == 1)
                {
                    thaythe = 2;
                }
                if (item.IdLoaiThayThe == 2)
                {
                    thaythe = 1;
                }
                var doc = _DocumentRepository.GetSingleById(item.IdVanBanThayThe);
                if(doc != null && doc.TinhTrang != 1)
                {
                    doc.TinhTrang = thaythe;
                    _DocumentRepository.Update(doc);
                    _unitOfWork.Commit();
                }
            }

            response = request.CreateResponse(HttpStatusCode.Created, id);

            return response;
        }

        [Route("delete")]
        [HttpDelete]
        public HttpResponseMessage Delete(HttpRequestMessage request, string listid)
        {
            HttpResponseMessage response = null;

            var lstid = new JavaScriptSerializer().Deserialize<List<int>>(listid);

            foreach(var item in lstid)
            {
                _portalDocumentThayTheRepository.Delete(item);
                _unitOfWork.Commit();
            }

            response = request.CreateResponse(HttpStatusCode.OK, lstid);

            return response;
        }

        [Route("deletebyid")]
        [HttpDelete]
        public HttpResponseMessage DeleteById(HttpRequestMessage request, int id)
        {
            HttpResponseMessage response = null;
            var del = _portalDocumentThayTheRepository.GetSingleById(id);
            _portalDocumentThayTheRepository.Delete(del);
            _unitOfWork.Commit();
            return request.CreateResponse(HttpStatusCode.OK, id);
        }
    }
}