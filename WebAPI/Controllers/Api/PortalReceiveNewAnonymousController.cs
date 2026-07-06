using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Providers;
using System.Web;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/dangkynhantin")]
    [AllowAnonymous]
    public class PortalReceiveNewAnonymousController : ApiControllerBase
    {
        private readonly IReceiveNewRepository _receiveNewRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalReceiveNewAnonymousController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IReceiveNewRepository receiveNewRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _receiveNewRepository = receiveNewRepository;
        }


        [Route("add")]
        [HttpPost]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalReceiveNewViewModel receiveNewVm)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    var result = _receiveNewRepository.GetMulti(x => x.Email == receiveNewVm.Email);
                    if (result.Any())
                    {
                        return request.CreateResponse(HttpStatusCode.Created, "OK");
                    }
                    var newReceiveNew = new PortalReceiveNew();
                    newReceiveNew.UpdateReceiveNew(receiveNewVm);
                    newReceiveNew.CreatedDate = DateTime.Now;
                    newReceiveNew.Status = true;
                    _receiveNewRepository.Add(newReceiveNew);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }
    }
}





