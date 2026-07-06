// import { Component, OnInit, ViewChild, ElementRef } from "@angular/core";
// import { DataService } from "../../../core/services/data.service";
// import { SystemConstants } from "../../../core/common/system.constants";
// import { ModalDirective } from "ngx-bootstrap";
// import { UploadService } from "../../../core/services/upload.service";
// import { UtilityService } from "../../../core/services/utility.service";
// import { NotificationService } from "../../../core/services/notification.service";
// import * as XLSX from "xlsx";
// import * as jsPDF from "jspdf";
// import * as _html2canvas from "html2canvas";
// import * as pdfMake from "pdfmake/build/pdfmake";
// import * as pdfFonts from "pdfmake/build/vfs_fonts";

// import * as htmlToPdfmake from "html-to-pdfmake";

// @Component({
//   selector: "app-chi-so-gia",
//   templateUrl: "./chi-so-gia.component.html",
//   styleUrls: ["./chi-so-gia.component.css"],
// })
// export class ChiSoGiaComponent implements OnInit {
//   constructor(
//     private _dataService: DataService,
//     private _uploadService: UploadService,
//     private _utilityService: UtilityService,
//     private _notificationService: NotificationService
//   ) {}
//   public maxSize: number = SystemConstants.pageDisplay;
//   public pageIndex: number = SystemConstants.pageIndex;
//   public pageSize: number = SystemConstants.pageSize;
//   lstChiSoGia = [];
//   filter = "";
//   namgocs = [];
//   namcongbos = [];
//   totalRow = 0;
//   selectedid = 0;
//   loaidinhmucs = [];
//   idnhomdinhmuc = 0;
//   coquanbanhanhs = [];
//   showpopup = false;
//   ModelCSG: any = {};
//   idTinh = null;
//   Quy = 0;
//   NgayBanHanh: Date;
//   datepickerNgay = this._utilityService.datepickerOpts;
//   lsconbos = [
//     { id: 0, text: "Chưa công bố" },
//     { id: 1, text: "Công bố" },
//   ];
//   @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
//   @ViewChild("inputFile") myInputVariable: ElementRef;

//   ngOnInit() {
//     //this.loadLoaiDinhMuc();
//     this.loadNam();
//     // this.loadAllDSChiSoGia();
//     this.loadDSChiSoGia();
//     this.loadCoquanbanhanh();
//   }
//   loadNam() {
//     for (let n = 2000; n <= 2030; n++) {
//       this.namgocs.push({ id: n, text: n });
//       if (n > 2010) {
//         this.namcongbos.push({ id: n, text: n });
//       }
//     }
//   }
//   resetForm() {
//     this.myInputVariable.nativeElement.value = "";
//   }
//   loadLoaiDinhMuc() {
//     this._dataService.get(`/api/CongBoCSDLApi/GetNhomDinhMuc`).subscribe(
//       (response: any) => {
//         this.loaidinhmucs.push({ id: 0, text: "Tất cả" });
//         response.Items.forEach((element) => {
//           this.loaidinhmucs.push({
//             id: element.IDNhomDinhMuc,
//             text: element.Ten,
//           });
//         });
//       },
//       (error) => this._dataService.handleError(error)
//     );
//   }
//   getTenCoQuan(idTinh) {
//     if (idTinh > 0)
//       if (this.coquanbanhanhs.find((x) => x.id == idTinh) != undefined)
//         return this.coquanbanhanhs.find((x) => x.id == idTinh).text;
//       else return "";
//     else return "";
//   }
//   loadCoquanbanhanh() {
//     this._dataService.get(`/api/CongBoCSDLApi/GetCoquanbanhanh`).subscribe(
//       (response: any) => {
//         response.Items.forEach((element) => {
//           this.coquanbanhanhs.push({ id: element.IDTinh, text: element.Ten });
//         });
//       },
//       (error) => this._dataService.handleError(error)
//     );
//   }
//   public lstChiSoGiaFilter: any[] = [];
//   loadDSChiSoGia() {
//     var data = this._dataService
//       .get(
//         `/api/chisogiaapi/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&IdTinh=${this.idTinh}&filter=${this.filter}`
//       )
//       .subscribe(
//         (response: any) => {
//           console.log(response);
//           this.lstChiSoGia = response.Items;
//           this.lstChiSoGiaFilter = response.FilterItems;
//           this.totalRow = response.TotalRows;
//           this.selectedid = 0;
//         },
//         (error) => this._dataService.handleError(error)
//       );
//   }

//   pageChanged(event: any): void {
//     this.pageIndex = event.page;
//     this.loadDSChiSoGia();
//   }
//   onChangeLoai(event) {
//     this.idnhomdinhmuc = event.value;
//     this.pageIndex = 1;
//     this.loadDSChiSoGia();
//   }
//   clickRow(id) {
//     this.selectedid = id;
//   }
//   updateDinhMuc() {
//     // this._dataService.post(`/api/CongBoCSDLApi/UpdateDinhMuc/`, this.lsDinhMuc[1]).subscribe(res => {
//     //   console.log(2222);
//     // });
//   }
//   deleteCSG(id) {
//     this._dataService
//       .deleteByUrl(`/api/chisogiaapi/delete?id=${id}`)
//       .subscribe((res) => {
//         if (res) {
//           this.loadDSChiSoGia();
//         } else {
//         }
//       });
//   }
//   showAddLinkCSG() {
//     this.ModelCSG = {};
//     this.ModelCSG.NamGoc = 0;
//     this.ModelCSG.NamCongBo = 0;
//     this.ModelCSG.IDTinh = 0;
//     this.Quy = 0;
//     this.NgayThangVanBan = null;
//     this.HieuLuc = null;
//     this.modalAddEdit.show();
//     this.showpopup = true;
//   }
//   showEditDinhMuc(isView: boolean) {
//     this.ModelCSG = {};
//     this.ModelCSG.NamGoc = 0;
//     this.ModelCSG.NamCongBo = 0;
//     this.ModelCSG.IDTinh = 0;
//     this.Quy = 0;
//     for (var i = 0; i < this.lstChiSoGia.length; i++) {
//       if (this.lstChiSoGia[i].IDChiSoGia == this.selectedid) {
//         var data = this._dataService
//           .get(`/api/chisogiaapi/getbyid/` + this.selectedid)
//           .subscribe(
//             (response: any) => {
//               this.ModelCSG = response;
//               this.ModelCSG.IsPublic = this.ModelCSG.IsPublic == true ? 1 : 0;
//               this.modalAddEdit.show();
//               this.showpopup = true;
//               this.Quy = parseInt(this.ModelCSG.Quy);
//               this.NgayThangVanBan =
//                 this.ModelCSG.NgayThangVanBan == null
//                   ? null
//                   : new Date(this.ModelCSG.NgayThangVanBan);
//               this.HieuLuc =
//                 this.ModelCSG.HieuLuc == null
//                   ? null
//                   : new Date(this.ModelCSG.HieuLuc);
//             },
//             (error) => this._dataService.handleError(error)
//           );
//       }
//     }
//   }
//   CloseModal() {
//     this.ModelCSG = {};
//     this.ModelCSG.NamGoc = 0;
//     this.ModelCSG.NamCongBo = 0;
//     this.ModelCSG.IDTinh = 0;
//     this.Quy = 0;
//     this.modalAddEdit.hide();
//   }
//   public NgayThangVanBan: Date;
//   public HieuLuc: Date;
//   saveChange() {
//     this.ModelCSG.Quy = this.Quy;
//     this.Quy = parseInt(this.ModelCSG.Quy);
//     this.ModelCSG.NgayThangVanBan =
//       this.NgayThangVanBan == null
//         ? null
//         : moment(this.NgayThangVanBan).format("DD/MM/YYYY");
//     this.ModelCSG.HieuLuc =
//       this.HieuLuc == null ? null : moment(this.HieuLuc).format("DD/MM/YYYY");
//     this.ModelCSG.IsPublic =
//       this.ModelCSG.IsPublic != null ? parseInt(this.ModelCSG.IsPublic) : 0;
//     if (!this.ModelCSG.IDChiSoGia) {
//       this._dataService
//         .post(`/api/chisogiaapi/add`, this.ModelCSG)
//         .subscribe((res) => {
//           this.modalAddEdit.hide();
//           this.loadDSChiSoGia();
//           this.AddDataChiTiet(res);
//           this.ModelCSG = {};
//         });
//     } else {
//       this._dataService
//         .put(`/api/chisogiaapi/update`, this.ModelCSG)
//         .subscribe((res) => {
//           this.modalAddEdit.hide();
//           this.loadDSChiSoGia();
//           this.UpdateDataChiTiet(res);
//           this.ModelCSG = {};
//         });
//     }
//   }
//   CongBoCSG(selectedid) {
//     var updateCongBo: any = {};
//     updateCongBo.IDChiSoGia = selectedid;
//     this._dataService
//       .put(`/api/chisogiaapi/updatecongbo`, updateCongBo)
//       .subscribe((res) => {
//         this.loadDSChiSoGia();
//         updateCongBo = {};
//       });
//   }
//   file: File;
//   fileTemp: any;
//   @ViewChild("fileExcellUpload") fileExcell;
//   arrayBuffer: any;
//   public _lsVung: any[];
//   public _lsXayDungCT: any[];
//   public _lsPhanXD: any[];
//   public _lsVLNCMTC: any[];
//   public _lsVLXD: any[];
//   AddDataChiTiet(idChiSoGia) {
//     this.file = this.fileExcell.nativeElement.files[0];
//     let fileReader = new FileReader();
//     fileReader.onload = (e) => {
//       this.arrayBuffer = fileReader.result;
//       var data = new Uint8Array(this.arrayBuffer);
//       var arr = new Array();
//       for (var i = 0; i != data.length; ++i)
//         arr[i] = String.fromCharCode(data[i]);
//       var workbook = XLSX.read(arr.join(""), { type: "binary" });
//       // sheet 1
//       this._lsVung = XLSX.utils.sheet_to_json(
//         workbook.Sheets[workbook.SheetNames[0]],
//         { raw: true, header: 1, blankrows: false, defval: null }
//       );
//       this.xuLyDaTaVung(this._lsVung, idChiSoGia);
//       // sheet 2
//       this._lsXayDungCT = XLSX.utils.sheet_to_json(
//         workbook.Sheets[workbook.SheetNames[1]],
//         { raw: true, header: 1, blankrows: false, defval: null }
//       );
//       this.xuLyDaTa(this._lsXayDungCT, idChiSoGia, 1);
//       // sheet 3
//       this._lsPhanXD = XLSX.utils.sheet_to_json(
//         workbook.Sheets[workbook.SheetNames[2]],
//         { raw: true, header: 1, blankrows: false, defval: null }
//       );
//       this.xuLyDaTa(this._lsPhanXD, idChiSoGia, 2);
//       // sheet 4
//       this._lsVLNCMTC = XLSX.utils.sheet_to_json(
//         workbook.Sheets[workbook.SheetNames[3]],
//         { raw: true, header: 1, blankrows: false, defval: null }
//       );
//       this.xuLyDaTaVLNCMTC(this._lsVLNCMTC, idChiSoGia);
//       // sheet 5
//       this._lsVLXD = XLSX.utils.sheet_to_json(
//         workbook.Sheets[workbook.SheetNames[4]],
//         { raw: true, header: 1, blankrows: false, defval: null }
//       );
//       this.xuLyDaTaGiaVLXD(this._lsVLXD, idChiSoGia, 4);
//     };
//     fileReader.readAsArrayBuffer(this.file);
//   }
//   UpdateDataChiTiet(idChiSoGia) {
//     this.file = this.fileExcell.nativeElement.files[0];
//     let fileReader = new FileReader();
//     fileReader.onload = (e) => {
//       this.arrayBuffer = fileReader.result;
//       var data = new Uint8Array(this.arrayBuffer);
//       var arr = new Array();
//       for (var i = 0; i != data.length; ++i)
//         arr[i] = String.fromCharCode(data[i]);
//       var workbook = XLSX.read(arr.join(""), { type: "binary" });
//       this._dataService
//         .deleteByUrl(`/api/chisogiaapi/deletechitietall?id=${idChiSoGia}`)
//         .subscribe((res) => {
//           // sheet 1
//           this._lsVung = XLSX.utils.sheet_to_json(
//             workbook.Sheets[workbook.SheetNames[0]],
//             { raw: true, header: 1, blankrows: false, defval: null }
//           );
//           this.xuLyDaTaVung(this._lsVung, idChiSoGia);
//           // sheet 2
//           this._lsXayDungCT = XLSX.utils.sheet_to_json(
//             workbook.Sheets[workbook.SheetNames[1]],
//             { raw: true, header: 1, blankrows: false, defval: null }
//           );
//           this.xuLyDaTa(this._lsXayDungCT, idChiSoGia, 1);
//           // sheet 3
//           this._lsPhanXD = XLSX.utils.sheet_to_json(
//             workbook.Sheets[workbook.SheetNames[2]],
//             { raw: true, header: 1, blankrows: false, defval: null }
//           );
//           this.xuLyDaTa(this._lsPhanXD, idChiSoGia, 2);
//           // sheet 4
//           this._lsVLNCMTC = XLSX.utils.sheet_to_json(
//             workbook.Sheets[workbook.SheetNames[3]],
//             { raw: true, header: 1, blankrows: false, defval: null }
//           );
//           this.xuLyDaTaVLNCMTC(this._lsVLNCMTC, idChiSoGia);
//           // sheet 5
//           this._lsVLXD = XLSX.utils.sheet_to_json(
//             workbook.Sheets[workbook.SheetNames[4]],
//             { raw: true, header: 1, blankrows: false, defval: null }
//           );
//           this.xuLyDaTaGiaVLXD(this._lsVLXD, idChiSoGia, 4);
//         });
//     };
//     fileReader.readAsArrayBuffer(this.file);
//   }

//   xuLyDaTaVung(lsVung, idChiSoGia) {
//     let dataImport = [];
//     for (let i = 4; i < lsVung.length; i++) {
//       let item = lsVung[i];
//       if (item[8] != null && item[9] != null) {
//         let dataRowChung = [];
//         dataRowChung.push(item[8]);
//         dataRowChung.push(item[9]);
//         dataRowChung.push(item[7]);
//         switch (this.Quy) {
//           case 1: {
//             if (item[10] != null && item[11] != null) {
//               let dataRow = [];
//               dataRow.push(this.ChuanHoaSo(item[10]));
//               dataRow.push(this.ChuanHoaSo(item[11]));
//               dataRow.push("0");
//               dataRow.push("0");
//               dataImport.push(
//                 this.addDataRowVung(idChiSoGia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 2: {
//             if (item[12] != null && item[13] != null) {
//               let dataRow = [];
//               dataRow.push(this.ChuanHoaSo(item[12]));
//               dataRow.push(this.ChuanHoaSo(item[13]));
//               dataRow.push("0");
//               dataRow.push("0");
//               dataImport.push(
//                 this.addDataRowVung(idChiSoGia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 3: {
//             if (item[14] != null && item[15] != null) {
//               let dataRow = [];
//               dataRow.push(this.ChuanHoaSo(item[14]));
//               dataRow.push(this.ChuanHoaSo(item[15]));
//               dataRow.push("0");
//               dataRow.push("0");
//               dataImport.push(
//                 this.addDataRowVung(idChiSoGia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 4: {
//             if (item[16] != null && item[17] != null) {
//               let dataRow = [];
//               dataRow.push(this.ChuanHoaSo(item[16]));
//               dataRow.push(this.ChuanHoaSo(item[17]));
//               dataRow.push(this.ChuanHoaSo(item[18]));
//               dataRow.push(this.ChuanHoaSo(item[19]));
//               dataImport.push(
//                 this.addDataRowVung(idChiSoGia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//         }
//       }
//     }
//     if (dataImport.length > 0) {
//       this._dataService
//         .post(
//           "/api/chisogiaapi/chitietchisogiavung/addlist",
//           JSON.stringify(dataImport)
//         )
//         .subscribe(
//           (response: any) => {},
//           (error) => this._dataService.handleError(error)
//         );
//     }
//   }
//   addDataRowVung(idChiSoGia, dataRowChung, dataRow) {
//     return {
//       IDChiSoGia: idChiSoGia,
//       LoaiChiSoGia: idChiSoGia,
//       LoaiCongTrinh: dataRowChung[0],
//       CongTrinh: dataRowChung[1],
//       MaHieu: dataRowChung[2],
//       NamGoc: dataRow[0],
//       QuyTruoc: dataRow[1],
//       NNamGoc: dataRow[3],
//       NNamTruoc: dataRow[4],
//     };
//   }
//   xuLyDaTa(lsData, idChiSoGia, loaichisogia) {
//     let dataImport = [];
//     for (let i = 3; i < lsData.length; i++) {
//       let item = lsData[i];
//       if (item[8] != null && item[9] != null) {
//         let dataRowChung = [];
//         dataRowChung.push(item[7]); //mã hiệu
//         dataRowChung.push(item[8]); //loại công trình
//         dataRowChung.push(item[9]); //Công trình
//         switch (this.Quy) {
//           case 1: {
//             let dataRow = [];
//             for (let j = 10; j <= 17; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             dataRow.push("0");
//             dataRow.push("0");
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRow(idChiSoGia, loaichisogia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 2: {
//             let dataRow = [];
//             for (let j = 18; j <= 25; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             dataRow.push("0");
//             dataRow.push("0");
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRow(idChiSoGia, loaichisogia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 3: {
//             let dataRow = [];
//             for (let j = 26; j <= 33; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             dataRow.push("0");
//             dataRow.push("0");
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRow(idChiSoGia, loaichisogia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 4: {
//             let dataRow = [];
//             for (let j = 34; j <= 43; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRow(idChiSoGia, loaichisogia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//         }
//       }
//     }
//     if (dataImport.length > 0) {
//       this._dataService
//         .post(
//           "/api/chisogiaapi/chitietchisogias235/addlist",
//           JSON.stringify(dataImport)
//         )
//         .subscribe(
//           (response: any) => {},
//           (error) => this._dataService.handleError(error)
//         );
//     }
//   }
//   xuLyDaTaGiaVLXD(lsData, idChiSoGia, loaichisogia) {
//     let dataImport = [];
//     for (let i = 3; i < lsData.length; i++) {
//       let item = lsData[i];
//       let dataRowChung = [];
//       if (item[8] != null) {
//         dataRowChung.push(item[7]);
//         dataRowChung.push(item[8]);
//         dataRowChung.push(""); //Công trình
//         switch (this.Quy) {
//           case 1: {
//             let dataRow = [];
//             for (let j = 9; j <= 16; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             dataRow.push("0");
//             dataRow.push("0");
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRow(idChiSoGia, loaichisogia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 2: {
//             let dataRow = [];
//             for (let j = 17; j <= 24; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             dataRow.push("0");
//             dataRow.push("0");
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRow(idChiSoGia, loaichisogia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 3: {
//             let dataRow = [];
//             for (let j = 25; j <= 32; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             dataRow.push("0");
//             dataRow.push("0");
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRow(idChiSoGia, loaichisogia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 4: {
//             let dataRow = [];
//             for (let j = 33; j <= 42; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRow(idChiSoGia, loaichisogia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//         }
//       }
//     }
//     if (dataImport.length > 0) {
//       this._dataService
//         .post(
//           "/api/chisogiaapi/chitietchisogias235/addlist",
//           JSON.stringify(dataImport)
//         )
//         .subscribe(
//           (response: any) => {},
//           (error) => this._dataService.handleError(error)
//         );
//     }
//   }
//   addDataRow(idChiSoGia, loaichisogia, dataRowChung, dataRow) {
//     return {
//       IDChiSoGia: idChiSoGia,
//       LoaiChiSoGia: loaichisogia,
//       LoaiCongTrinh: dataRowChung[1],
//       CongTrinh: dataRowChung[2],
//       MaHieu: dataRowChung[0],
//       T1NamGoc: dataRow[0],
//       T1ThangTruoc: dataRow[1],
//       T2NamGoc: dataRow[2],
//       T2ThangTruoc: dataRow[3],
//       T3NamGoc: dataRow[4],
//       T3ThangTruoc: dataRow[5],
//       QNamGoc: dataRow[6],
//       QThangTruoc: dataRow[7],
//       NNamGoc: dataRow[8],
//       NThangTruoc: dataRow[9],
//     };
//   }
//   xuLyDaTaVLNCMTC(lsData, idChiSoGia) {
//     let dataImport = [];
//     for (let i = 3; i < lsData.length; i++) {
//       let item = lsData[i];
//       if (item[8] != null && item[9] != null) {
//         let dataRowChung = [];
//         dataRowChung.push(item[8]);
//         dataRowChung.push(item[9]);
//         dataRowChung.push(item[7]);
//         switch (this.Quy) {
//           case 1: {
//             let dataRow = [];
//             for (let j = 10; j < 34; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRowVLNCMTC(idChiSoGia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 2: {
//             let dataRow = [];
//             for (let j = 34; j < 58; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRowVLNCMTC(idChiSoGia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 3: {
//             let dataRow = [];
//             for (let j = 58; j < 82; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             dataRow.push("0");
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRowVLNCMTC(idChiSoGia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//           case 4: {
//             let dataRow = [];
//             for (let j = 82; j <= 111; j++) {
//               dataRow.push(this.ChuanHoaSo(item[j]));
//             }
//             if (!dataRow.every((element) => element === 0)) {
//               dataImport.push(
//                 this.addDataRowVLNCMTC(idChiSoGia, dataRowChung, dataRow)
//               );
//             }
//             break;
//           }
//         }
//       }
//     }
//     if (dataImport.length > 0) {
//       this._dataService
//         .post(
//           "/api/chisogiaapi/chitietchisogiavlncmtc/addlist",
//           JSON.stringify(dataImport)
//         )
//         .subscribe(
//           (response: any) => {},
//           (error) => this._dataService.handleError(error)
//         );
//     }
//   }
//   addDataRowVLNCMTC(idChiSoGia, dataRowChung, dataRow) {
//     return {
//       IDChiSoGia: idChiSoGia,
//       LoaiChiSoGia: idChiSoGia,
//       LoaiCongTrinh: dataRowChung[0],
//       CongTrinh: dataRowChung[1],
//       MaHieu: dataRowChung[2],
//       T1VLNamGoc: dataRow[0],
//       T1NCNamGoc: dataRow[1],
//       T1MTCNamGoc: dataRow[2],
//       T1VLThangTruoc: dataRow[3],
//       T1NCThangTruoc: dataRow[4],
//       T1MTCThangTruoc: dataRow[5],
//       T2VLNamGoc: dataRow[6],
//       T2NCNamGoc: dataRow[7],
//       T2MTCNamGoc: dataRow[8],
//       T2VLThangTruoc: dataRow[9],
//       T2NCThangTruoc: dataRow[10],
//       T2MTCThangTruoc: dataRow[11],
//       T3VLNamGoc: dataRow[12],
//       T3NCNamGoc: dataRow[13],
//       T3MTCNamGoc: dataRow[14],
//       T3VLThangTruoc: dataRow[15],
//       T3NCThangTruoc: dataRow[16],
//       T3MTCThangTruoc: dataRow[17],
//       QVLNamGoc: dataRow[18],
//       QNCNamGoc: dataRow[19],
//       QMTCNamGoc: dataRow[20],
//       QVLThangTruoc: dataRow[21],
//       QNCThangTruoc: dataRow[22],
//       QMTCThangTruoc: dataRow[23],
//       NVLNamGoc: dataRow[24],
//       NNCNamGoc: dataRow[25],
//       NMTCNamGoc: dataRow[26],
//       NVLThangTruoc: dataRow[27],
//       NNCThangTruoc: dataRow[28],
//       NMTCThangTruoc: dataRow[29],
//     };
//   }
//   onUpload(event) {
//     const file = event.currentTarget.files;
//     this._uploadService
//       .postWithFile(`/api/chisogiaapi/UploadFile/`, null, file)
//       .then((res) => {
//         if (res["success"]) {
//           this.ModelCSG.TapTin = res["filepath"];
//         } else {
//         }
//       });
//   }
//   ChuanHoaSo(soString: any): string {
//     if (typeof soString == "string") {
//       return soString.trim().replace(" ", "");
//     } else if (typeof soString == "number") {
//       return soString.toString();
//     } else {
//       return "0";
//     }
//   }
//   deleteFile(id) {
//     this._dataService
//       .deleteByUrl(`/api/chisogiaapi/DeleteFile?iddelete=${id}&tabletype=3`)
//       .subscribe((res) => {
//         if (res != id) {
//           this._notificationService.printErrorMessage(res);
//         } else {
//           this._notificationService.printSuccessMessage("Xóa file thành công");
//           this.ModelCSG.TapTin = "";
//           // this.lsBangGiaNhanCong.forEach(element => {
//           //   if(element.IDBangGia == id){
//           //     element.TapTin = '';
//           //   }
//           // });
//           this.resetForm();
//         }
//       });
//   }
//   @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
//   showModalPdf() {
//     this.pageIndex = 1;
//     this.modalShowPDF.show();
//   }

//   exportExcel() {}

//   @ViewChild("content") public content: ElementRef;
//   exportPDF() {
//     pdfMake.vfs = pdfFonts.pdfMake.vfs;
//     const doc = new jsPDF();
//     const pdfTable = this.content.nativeElement;
//     var html = htmlToPdfmake(pdfTable.innerHTML);
//     const documentDefinition = {
//       content: html,
//       table: { headerRows: 1, widths: "auto" },
//     };
//     pdfMake.createPdf(documentDefinition).download("chisogia.pdf");
//   }
// }
