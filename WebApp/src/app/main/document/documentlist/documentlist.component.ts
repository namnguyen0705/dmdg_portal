import {
  Component,
  ElementRef,
  OnInit,
  ViewChild,
  ViewChildren,
} from "@angular/core";
import { DataService } from "../../../core/services/data.service";
import { ModalDirective } from "ngx-bootstrap/modal";
import { NotificationService } from "../../../core/services/notification.service";
import { MessageContstants } from "../../../core/common/message.constants";
import { SystemConstants } from "../../../core/common/system.constants";
import { AuthenService } from "../../../core/services/authen.service";
import { UtilityService } from "../../../core/services/utility.service";
import { NgForm } from "@angular/forms";
import { FocusDirective } from "../../../core/common/focus";
import { Subscription } from "rxjs";
import { UploadService } from "../../../core/services/upload.service";
import { ModalimageComponent } from "../../../shared/modalimage/modalimage.component";
import { TabsetComponent } from "ngx-bootstrap";
import { Observable } from "rxjs/Observable";
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";

import * as htmlToPdfmake from "html-to-pdfmake";
import { saveAs } from "file-saver";
import { LoggedInUser } from "../../../core/domain/loggedin.user";
@Component({
  selector: "app-documentlist",
  templateUrl: "./documentlist.component.html",
  styleUrls: ["./documentlist.component.css"],
})
export class DocumentlistComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  @ViewChild("imageDocument") imageDocument;
  @ViewChild("ckeditor") ckeditor;
  @ViewChild("addEditForm") form: NgForm;
  @ViewChild("staticTabs") staticTabs: TabsetComponent;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityDocument: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Document: any = {};
  public listDocument: any[];
  public ckConfig: any = {};
  public ckConfigFull: any = {};
  public Code: number = 0;
  public ImageSelect: any;
  public idCategory: string = "";
  public idCoQuanBanHanh: string = "";
  public hieuLuc: string = "";
  public listCategories: any[] = [];
  public datepickerNgay = this._utilityService.datepickerOpts;
  public NgayBanHanh: Date = null;
  public NgayCoHieuLuc: Date = null;
  public listCoQuanBanHanhs: any[] = [];
  public listTinhTrangs: any[] = [
    { id: "", text: "Chọn hiệu lực..." },
    { id: "0", text: "Còn hiệu lực" },
    { id: "1", text: "Hết hiệu lực" },
    { id: "2", text: "Hết hiệu lực 1 phần" },
  ];
  public listThayThe: any[] = [
    { id: "1", text: "Thay thế một phần" },
    { id: "2", text: "Thay thế toàn bộ" },
  ];
  public tenVanBan: string = "";
  public listVanBanThayThes: any[] = [];
  public DOCUMENTLIST_ADD: boolean = false;
  public DOCUMENTLIST_EDIT: boolean = false;
  public DOCUMENTLIST_DELETE: boolean = false;
  public sapxepngay: number = 1;

  public lstMultiSelect: any[] = [];
  public lstIdDaThayThe: any[] = [];

  public datepickerTuNgay = this._utilityService.datepickerOptsTuNgay;
  public datepickerDenNgay = this._utilityService.datepickerOptsDenNgay;
  public TuNgay: Date = null;
  public DenNgay: Date = null;

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService,
    private _uploadService: UploadService
  ) {
    this.listVanBanThayThes = Observable.create((observer: any) => {
      // Runs on every search
      observer.next(this.tenVanBan);
    }).mergeMap((search: string) => this.LoadVanBanFind(search));
  }

  public user: LoggedInUser;
  public isQuanTri: boolean = false;
  ngOnInit() {
    this.user = this._authenService.getLoggedInUser();
    var roles: any[] = JSON.parse(this.user.roles);
    if (roles.findIndex((x) => x == "Admin" || x == "BIENTAP") != -1) {
      this.isQuanTri = true;
    }
    if (localStorage.getItem("trangthai") != null) {
      this.idTrangThaiKichHoat = localStorage.getItem("trangthai");
    }
    localStorage.removeItem("trangthai");
    this.configCK();
    this.loadDocument();
    this.loadCategory();
    this.loadCoQuanBanHanh();
    this.loadKichHoat();
    this.loadKieuPdf();
    this.loadFileListDocument();
    this.DOCUMENTLIST_ADD = this._authenService.hasPermission(
      "DOCUMENTLIST",
      "create"
    );
    this.DOCUMENTLIST_EDIT = this._authenService.hasPermission(
      "DOCUMENTLIST",
      "update"
    );
    this.DOCUMENTLIST_DELETE = this._authenService.hasPermission(
      "DOCUMENTLIST",
      "delete"
    );
    this.searchLoaiThoiGian = [];
    this.searchLoaiThoiGian.push({ id: "", text: "Loại thời gian" });
    this.searchLoaiThoiGian.push({ id: "1", text: "Ngày gửi" });
    this.searchLoaiThoiGian.push({ id: "2", text: "Ngày duyệt" });
  }

  public idLoaThoiGian: string = "";
  public searchLoaiThoiGian: any[] = [];
  onChangeLoaiThoiGian(event) {
    this.idLoaThoiGian = event.value;
    this.loadDocument();
  }

  LoadVanBanFind(search: string): Observable<any> {
    return this._dataService.get(
      "/api/document/getallnotdathaythe?filter=" +
        search +
        "&notin=" +
        this.lstIdDaThayThe.join(",")
    );
  }

  typeaheadOnSelect(event) {
    this.tenVanBan = "";
    let checkIdDaDuocThayThe = this.lstIdDaThayThe.filter((x) => {
      x == event.item.Id;
    });
    let checks = this.lstMultiSelect.filter((x) => x.Id == event.item.Id);

    if (checks.length > 0) {
      this._notificationService.printErrorMessage("Văn bản đã được chọn");
    } else if (checkIdDaDuocThayThe.length > 0) {
      this._notificationService.printErrorMessage("Văn bản đã được thay thế");
    } else if (event.item.Id == this.entityDocument.Id) {
      this._notificationService.printErrorMessage(
        "Không thể thay thế lại văn bản"
      );
    } else {
      this.lstMultiSelect.push({
        Name: event.item.Name,
        IdLoaiThayThe: "",
        IdVanBanThayThe: event.item.Id,
      });
    }
  }

  configCK() {
    this.ckConfig.toolbar_Basic = [
      ["Source", "-"],
      [
        "Bold",
        "Italic",
        "Underline",
        "Strike",
        "-",
        "Subscript",
        "Superscript",
      ],
      ["NumberedList", "BulletedList", "-", "Outdent", "Indent", "Blockquote"],
      ["JustifyLeft", "JustifyCenter", "JustifyRight", "JustifyBlock"],
      ["Link", "Unlink", "Anchor"],
    ];
    this.ckConfig.toolbar = "Basic";
    this.ckConfig.height = "130px";
    this.ckConfig.removePlugins = "elementspath";

    this.ckConfigFull.toolbar = [
      ["Source", "-", "Templates", "-", "saveButton"],
      [
        "Cut",
        "Copy",
        "Paste",
        "PasteText",
        "PasteFromWord",
        "-",
        "Print",
        "SpellChecker",
        "Scayt",
      ],
      [
        "Undo",
        "Redo",
        "-",
        "Find",
        "Replace",
        "-",
        "SelectAll",
        "RemoveFormat",
      ],
      // ['Form', 'Checkbox', 'Radio', 'TextField', 'Textarea', 'Select', 'Button', 'ImageButton', 'HiddenField'],
      [
        "Bold",
        "Italic",
        "Underline",
        "Strike",
        "-",
        "Subscript",
        "Superscript",
      ],
      ["NumberedList", "BulletedList", "-", "Outdent", "Indent", "Blockquote"],
      ["JustifyLeft", "JustifyCenter", "JustifyRight", "JustifyBlock"],
      ["Link", "Unlink", "Anchor"],
      // ['Image', 'Flash', 'Table', 'HorizontalRule', 'Smiley', 'SpecialChar', 'PageBreak'],
      [
        "imageExplorer",
        "Table",
        "HorizontalRule",
        "Smiley",
        "SpecialChar",
        "PageBreak",
      ],
      ["Styles", "Format", "Font", "FontSize"],
      ["TextColor", "BGColor"],
      ["Maximize", "ShowBlocks", "-", "About"],
      ["abbr", "inserthtml"],
    ];
    this.ckConfigFull.allowedContent = true;
    this.ckConfigFull.extraPlugins = "divarea";
    this.ckConfigFull.extraAllowedContent =
      "p(*)[*]{*};div(*)[*]{*};i(*)[*]{*};li(*)[*]{*};ul(*)[*]{*}";
    this.ckConfigFull.protectedSource = /<i[^>]*><\/i>/g;
    this.ckConfigFull.embed_provider =
      "//ckeditor.iframe.ly/api/oembed?url={url}&callback={callback}";
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  changedCategory(event: any) {
    this.idCategory = event.value;
    this.pageIndex = 1;
    this.loadDocument();
  }

  changedCoQuanBanHanh(event) {
    this.idCoQuanBanHanh = event.value;
    this.pageIndex = 1;
    this.loadDocument();
  }

  changedHieuLuc(event) {
    this.hieuLuc = event.value;
    this.pageIndex = 1;
    this.loadDocument();
  }

  openImageExplorer(event, code: number) {
    this.ImageSelect = event;
    this.Code = code;
    this.modalImage.showImage();
  }

  openImageExplorerNew(event, code: number, path: any) {
    this.fileSelected = [];
    this.ImageSelect = event;
    this.Code = code;
    this.modalImage.showImage(path);
  }

  loadCategory() {
    this.busy = this._dataService.get("/api/documentcategory/getall").subscribe(
      (response: any[]) => {
        this.listCategories = [];
        this.listCategories.push({ id: "", text: "Chọn loại văn bản..." });
        response.forEach((item) => {
          this.listCategories.push({ id: item.Id, text: item.Name });
        });
      },
      (error) => this._dataService.handleError(error)
    );
  }

  public lstCoQuanBanHanhVanBanHoiDap: any[] = [];
  public lstCoQuanAll: any[] = [];
  loadCoQuanBanHanh() {
    this.busy = this._dataService.get("/api/coquanbanhanh/getall").subscribe(
      (response: any[]) => {
        this.listCoQuanBanHanhs = [];
        this.listCoQuanBanHanhs.push({ id: "", text: "Chọn cơ quan ban hành" });
        response.forEach((item) => {
          this.listCoQuanBanHanhs.push({ id: item.Id, text: item.TenCoQuan });
        });
        this.lstCoQuanAll = this.listCoQuanBanHanhs;

        //Nếu loại văn bản là văn bản hỏi đáp (id = 11), thì chỉ có 2 loại cơ quan ban hành
        this.lstCoQuanBanHanhVanBanHoiDap = [];
        this.lstCoQuanBanHanhVanBanHoiDap.push({
          id: "",
          text: "Chọn cơ quan ban hành",
        });
        this.lstCoQuanBanHanhVanBanHoiDap.push({
          id: 2,
          text: "Bộ xây dựng",
        });
        this.lstCoQuanBanHanhVanBanHoiDap.push({
          id: 6,
          text: "Cục kinh tế xây dựng",
        });
      },
      (error) => this._dataService.handleError(error)
    );
  }

  loadDocument(num?: number) {
    let tuNgay = null;
    if (this.TuNgay != null) tuNgay = moment(this.TuNgay).format("DD/MM/YYYY");
    let denNgay = null;
    if (this.DenNgay != null)
      denNgay = moment(this.DenNgay).format("DD/MM/YYYY");
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/document/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&idCategory=" +
          this.idCategory +
          "&idCoQuanBanHanh=" +
          this.idCoQuanBanHanh +
          "&idHieuLuc=" +
          this.hieuLuc +
          "&filter=" +
          this.filter +
          "&kichhoat=" +
          this.idTrangThaiKichHoat +
          "&sapxepngay=" +
          this.sapxepngay +
          "&tuNgay=" +
          tuNgay +
          "&denNgay=" +
          denNgay +
          "&loaiThoiGian=" +
          this.idLoaThoiGian
      )
      .subscribe(
        (response: any) => {
          this.listDocument = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listDocument.length > 0) {
            this.listDocument[0].Checked = true;
            this.Document = this.listDocument[0];
          } else {
            this.Document = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public listFile: any[];
  loadFileListDocument() {
    this._dataService
      .get("/api/document/getlistfile")
      .subscribe((response: any) => {
        this.listFile = response;
      });
  }

  public docFile: any[];
  getFile(idDoc: number) {
    this.docFile = [];
    this.docFile = this.listFile.filter((x) => x.IdDocument == idDoc);
    return this.docFile;
  }

  public allDocumentFilter: any[] = [];

  ChangeAlias() {
    this.entityDocument.Alias = this._utilityService.MakeSeoTitle(
      this.entityDocument.Name
    );
  }

  handler() {
    this.form.resetForm();
    this.ckeditor.instance.setData("");
  }

  showAddDocument() {
    this.entityDocument = {};
    this.entityDocument.Description = "";
    this.entityDocument.Content = "";
    this.entityDocument.FilePath = "";
    this.entityDocument.IdCategory = "";
    this.entityDocument.ToChucCaNhan = "";
    this.entityDocument.IdCoQuanBanHanh = this.idCoQuanBanHanh;
    this.entityDocument.Status = false;
    this.tenVanBan = "";
    this.fileSelected = [];
    this.docFile = [];
    this.flagSave = false;
    this.NgayBanHanh = null;
    this.NgayCoHieuLuc = null;
    this.isVanBanHoiDap = true;
    this.lstMultiSelect = [];
    this.modalAddEdit.show();
  }

  showEditDocument(flag: boolean) {
    if (this.Document.Id) {
      this.lstMultiSelect = [];
      this.fileSelected = [];
      this.busy = this._dataService
        .get("/api/document/getbyid/" + this.Document.Id)
        .subscribe(
          (response: any) => {
            this.entityDocument = response;
            if (this.entityDocument.IdCategory == 11) {
              this.isVanBanHoiDap = false;
              this.lstCoQuanAll = this.lstCoQuanBanHanhVanBanHoiDap;
            } else {
              this.isVanBanHoiDap = true;
              this.lstCoQuanAll = this.listCoQuanBanHanhs;
            }
            if (this.entityDocument.DateIssued != null) {
              this.NgayBanHanh = new Date(this.entityDocument.DateIssued);
            }
            if (this.entityDocument.EffectiveDate != null) {
              this.NgayCoHieuLuc = new Date(this.entityDocument.EffectiveDate);
            }
            this.entityDocument.IdCategory =
              this.entityDocument.IdCategory == null
                ? ""
                : this.entityDocument.IdCategory;
            this.entityDocument.IdCoQuanBanHanh == null
              ? ""
              : this.entityDocument.IdCoQuanBanHanh;
            this.flagView = flag;
            this.flagSave = false;
            this._dataService
              .get("/api/document/getfilebyiddoc?id=" + this.Document.Id)
              .subscribe((response: any) => {
                this.docFile = response;
              });
            this._dataService
              .get("/api/portaldocumentthaythe/getbyid?id=" + this.Document.Id)
              .subscribe((response: any) => {
                this.lstMultiSelect = response.data;
                this.lstIdDaThayThe = response.dathaythes;
                this.lstIdDaThayThe.push(this.entityDocument.Id);
              });
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  changeSelectValue(event) {
    this.entityDocument.CategoryId = event.value;
  }

  onShow() {
    this.staticTabs.tabs.forEach((x) => (x.active = false));
    this.staticTabs.tabs[0].active = true;
    this.FocusInput("name");
  }

  public fileInfo: {
    Id?;
    IdDocument?;
    IdTapTin;
    IdFolder;
    Name;
    FilePath;
  };
  public fileSelected: any[];
  SaveCompolete(event: any[]) {
    try {
      if (this.Code == 2) {
        let link = this.ckeditor.instance.document.createElement("img");
        link.setAttribute("alt", "Image");
        link.setAttribute(
          "src",
          this.baseFolder + event[0].Path + event[0].NameFullSize
        );
        this.ckeditor.instance.insertElement(link);
      } else if (this.Code == 1) {
        this.entityDocument.FilePath = event[0].Path + event[0].NameFullSize;
        this.fileSelected = event;
        // this.entityDocument.Image = event.Path + event.NameFullSize;
      }
    } catch (error) {}
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      // if (this.tenVanBan == "") {
      //   this.entityDocument.IdThayTheVanBan = null;
      //   this.entityDocument["ThayTheVanban"] = null;
      // }
      if (this.NgayBanHanh != null) {
        this.entityDocument.DateIssued = moment(this.NgayBanHanh).format(
          "DD/MM/YYYY"
        );
      }
      if (this.NgayCoHieuLuc != null) {
        this.entityDocument.EffectiveDate = moment(this.NgayCoHieuLuc).format(
          "DD/MM/YYYY"
        );
      }
      if (this.entityDocument.Id == undefined) {
        this.busy = this._dataService
          .post("/api/document/add", JSON.stringify(this.entityDocument))
          .subscribe(
            (response: any) => {
              if (response) {
                if (this.fileSelected != undefined) {
                  this._dataService
                    .post(
                      "/api/document/addfile?idDocument=" + response,
                      JSON.stringify(this.fileSelected)
                    )
                    .subscribe((response: any) => {});
                }
                //code add chọn nhiều vb thay thế

                if (this.lstMultiSelect.length > 0) {
                  this._dataService
                    .post(
                      "/api/portaldocumentthaythe/add?id=" + response,
                      this.lstMultiSelect
                    )
                    .subscribe((response: any) => {});
                }
              }
              this.modalAddEdit.hide();
              this.loadDocument();
              this.loadFileListDocument();
              this.fileSelected = [];
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/document/update", JSON.stringify(this.entityDocument))
          .subscribe(
            (response: any) => {
              if (this.fileSelected != undefined) {
                this._dataService
                  .post(
                    "/api/document/addfile?idDocument=" +
                      this.entityDocument.Id,
                    JSON.stringify(this.fileSelected)
                  )
                  .subscribe((response: any) => {});
              }
              //code update chọn nhiều vb thay thế
              debugger;
              if (this.lstMultiSelect.length > 0) {
                this._dataService
                  .put(
                    "/api/portaldocumentthaythe/update?id=" +
                      this.entityDocument.Id,
                    this.lstMultiSelect
                  )
                  .subscribe((reponse: any) => {});
              }

              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadDocument();
              this.loadFileListDocument();
              this.fileSelected = [];
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  ClickRow(event) {
    this.listDocument.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.Document = event;
  }

  deleteDocument() {
    if (this.Document.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.Document.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/document/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadDocument();
      });
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadDocument();
  }

  showModalPdf() {
    let tuNgay = null;
    if (this.TuNgay != null) tuNgay = moment(this.TuNgay).format("DD/MM/YYYY");
    let denNgay = null;
    if (this.DenNgay != null)
      denNgay = moment(this.DenNgay).format("DD/MM/YYYY");
    this.pageIndex = 1;
    this.busy = this._dataService
      .get(
        "/api/document/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&idCategory=" +
          this.idCategory +
          "&idCoQuanBanHanh=" +
          this.idCoQuanBanHanh +
          "&idHieuLuc=" +
          this.hieuLuc +
          "&filter=" +
          this.filter +
          "&kichhoat=" +
          this.idTrangThaiKichHoat +
          "&sapxepngay=" +
          this.sapxepngay +
          "&tuNgay=" +
          tuNgay +
          "&denNgay=" +
          denNgay +
          "&loaiThoiGian=" +
          this.idLoaThoiGian
      )
      .subscribe(
        (response: any) => {
          this.allDocumentFilter = response.FilterItems;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public entity = {};
  exportExcel() {
    let tuNgay = null;
    if (this.TuNgay != null) tuNgay = moment(this.TuNgay).format("DD/MM/YYYY");
    let denNgay = null;
    if (this.DenNgay != null)
      denNgay = moment(this.DenNgay).format("DD/MM/YYYY");
    this.busy = this._dataService
      .get(
        "/api/document/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&idCategory=" +
          this.idCategory +
          "&idCoQuanBanHanh=" +
          this.idCoQuanBanHanh +
          "&idHieuLuc=" +
          this.hieuLuc +
          "&filter=" +
          this.filter +
          "&kichhoat=" +
          this.idTrangThaiKichHoat +
          "&sapxepngay=" +
          this.sapxepngay +
          "&tuNgay=" +
          tuNgay +
          "&denNgay=" +
          denNgay +
          "&loaiThoiGian=" +
          this.idLoaThoiGian
      )
      .subscribe(
        (response: any) => {
          this.allDocumentFilter = response.FilterItems;
          this._dataService
            .postFile("/api/document/exportexcel", this.allDocumentFilter)
            .subscribe((response: any) => {
              var a = document.createElement("a");
              a.href = this.baseFolder + response;
              a.click();
              this._notificationService.printSuccessMessage(
                MessageContstants.XUATEXCEL_SUCCESS
              );
            });
        },
        (error) => this._dataService.handleError(error)
      );
  }

  @ViewChild("content") public content: ElementRef;
  exportPDF() {
    pdfMake.vfs = pdfFonts.pdfMake.vfs;
    const doc = new jsPDF();
    const pdfTable = this.content.nativeElement;
    var html = htmlToPdfmake(pdfTable.innerHTML);
    const documentDefinition = {
      content: html,
      widths: ["*"],
      pageOrientation: this.kieuPdf,
    };
    pdfMake.createPdf(documentDefinition).download("vanban.pdf");
  }

  public idTrangThaiKichHoat = "";
  public lstTrangThaiKichHoat: any[] = [];
  public lstSapXepNgay: any[] = [];
  loadKichHoat() {
    this.lstTrangThaiKichHoat.push(
      { id: "", text: "Chọn trạng thái" },
      { id: 0, text: "Khóa" },
      { id: 1, text: "Kích hoạt" }
    );

    this.lstSapXepNgay.push(
      { id: 0, text: "Ngày ban hành cũ nhất" },
      { id: 1, text: "Ngày ban hành mới nhất" }
    );
  }
  onChangeTrangThaiKichHoat(event) {
    this.idTrangThaiKichHoat = event.value;
    this.loadDocument();
  }
  onChangeSapXep(event) {
    this.sapxepngay = event.value;
    this.loadDocument();
  }
  public idKieuPdf: number = 1;
  public lstKieuPdf: any[] = [];
  loadKieuPdf() {
    this.lstKieuPdf.push({ id: 1, text: "Ngang" }, { id: 2, text: "Dọc" });
  }
  public kieuPdf: string = "landscape";
  selectKieuExport(event) {
    this.idKieuPdf = event.value;
    if (this.idKieuPdf == 1) {
      this.kieuPdf = "landscape";
    } else {
      this.kieuPdf = "portrait";
    }
  }

  download(duongdan: string, ten: string) {
    let href = this.baseFolder + duongdan + ten;
    saveAs(href, ten);
  }

  deleteTepTin(event, index) {
    if (this.listFile.length > 0) {
      this.docFile.splice(index, 1);
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_TEPTIN,
        () => {
          this._dataService
            .deleteByUrl("/api/document/deletetaptin?id=" + event)
            .subscribe((response: any) => {
              this.loadFileListDocument();
              this._notificationService.printSuccessMessage(
                MessageContstants.DELETED_OK_MSG
              );
            });
        }
      );
    }
  }

  XoaSelectedFile(i: number) {
    var newFileList = Array.from(this.fileSelected);
    newFileList.splice(i, 1);
    this.fileSelected = newFileList;
  }

  deleteVbThayThe(item, index) {
    if (item.Id == undefined) {
      this.lstMultiSelect.splice(index, 1);
    } else {
      if (item.Id) {
        this._notificationService.printConfirmationDialog(
          MessageContstants.CONFIRM_DELETE_MSG,
          () => {
            this.busy = this._dataService
              .delete("/api/portaldocumentthaythe/deletebyid", "id", item.Id)
              .subscribe((response: Response) => {
                this._notificationService.printSuccessMessage(
                  MessageContstants.DELETED_OK_MSG
                );
                this.lstMultiSelect.splice(index, 1);
              });
          }
        );
      } else {
        this._notificationService.prinWarningMessage(MessageContstants.WARNING);
      }
    }
  }

  public isVanBanHoiDap: boolean = true;
  ChangeVanBan(event) {
    if (event.value == "11") {
      this.isVanBanHoiDap = false;
      this.lstCoQuanAll = this.lstCoQuanBanHanhVanBanHoiDap;
    } else {
      this.isVanBanHoiDap = true;
      this.lstCoQuanAll = this.listCoQuanBanHanhs;
    }
  }
}
