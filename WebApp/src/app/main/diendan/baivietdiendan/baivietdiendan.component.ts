import { Component, OnInit, ViewChild, ViewChildren } from "@angular/core";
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

@Component({
  selector: "app-baivietdiendan",
  templateUrl: "./baivietdiendan.component.html",
  styleUrls: ["./baivietdiendan.component.css"],
})
export class BaivietdiendanComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  // public datepickerNgay = this._utilityService.datepickerOpts;
  public entity: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public baiViet: any = {};
  public baiViets: any[];
  public chuDes: any[] = [];
  public ckConfigFull: any = {};
  public pheDuyets: any = [];
  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  ngOnInit() {
    this.pheDuyets = [
      { id: 0, text: "Không duyệt" },
      { id: 1, text: "Chờ duyệt" },
      { id: 2, text: "Phê duyệt" },
    ];
    this.idpheduyet = 1;
    this.configCK();
    this.loadChuDe();
    this.loadBaiViet();
  }

  configCK() {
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

  onShow() {
    this.FocusInput("name");
  }

  loadChuDe() {
    this.busy = this._dataService.get("/api/chude/getall").subscribe(
      (response: any[]) => {
        this.chuDes = [];
        this.chuDes.push({ id: "", text: "Chọn chủ đề" });
        response.forEach((item) => {
          this.chuDes.push({ id: item.Id, text: item.Ten });
        });
      },
      (error) => this._dataService.handleError(error)
    );
  }

  public idpheduyet: any;
  loadBaiViet(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/diendanbaiviet/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter +
          "&pheduyet=" +
          this.idpheduyet
      )
      .subscribe(
        (response: any) => {
          console.log(response);
          this.baiViets = [];
          this.baiViets = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.baiViets.length > 0) {
            this.baiViets[0].Checked = true;
            this.baiViet = this.baiViets[0];
          } else {
            this.baiViet = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  showAddChuDe() {
    this.entity = {};
    this.entity.IdNhomChuDe = "";
    this.entity.Status = true;
    this.flagView = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditChuDe(flag: boolean) {
    if (this.baiViet.Id) {
      this.busy = this._dataService
        .get("/api/diendanbaiviet/getbyid/" + this.baiViet.Id)
        .subscribe(
          (response: any) => {
            this.entity = response;
            this.entity.IdNhomChuDe =
              this.entity.IdNhomChuDe == null ? "" : this.entity.IdNhomChuDe;
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }
  ghimBaiViet() {
    if (this.baiViet.Id) {
      this.busy = this._dataService
        .get("/api/diendanbaiviet/ghim/" + this.baiViet.Id)
        .subscribe(
          (response: any) => {
            this._notificationService.printSuccessMessage(
              MessageContstants.UPDATED_OK_MSG
            );
            this.loadBaiViet();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }
  homeBaiViet() {
    if (this.baiViet.Id) {
      this.busy = this._dataService
        .get("/api/diendanbaiviet/baiviethome/" + this.baiViet.Id)
        .subscribe(
          (response: any) => {
            this._notificationService.printSuccessMessage(
              MessageContstants.UPDATED_OK_MSG
            );
            this.loadBaiViet();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }
  delete() {
    if (this.baiViet.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.baiViet.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entity.Id == undefined) {
        this.busy = this._dataService
          .post("/api/diendanbaiviet/add", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadBaiViet();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/diendanbaiviet/update", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadBaiViet();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  // Confirm Ok
  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/diendanbaiviet/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadBaiViet();
      });
  }

  ClickRow(coQuanBanHanh: any) {
    this.baiViets.forEach((item) => {
      item.Checked = false;
    });
    coQuanBanHanh.Checked = true;
    this.baiViet = coQuanBanHanh;
  }

  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadBaiViet();
  }

  ChangeAlias() {
    this.entity.Alias = this._utilityService.MakeSeoTitle(this.entity.Ten);
  }

  onChangeDuyet(event: any, id: any) {
    this.busy = this._dataService
      .get("/api/diendanbaiviet/changeduyet/" + id + "/" + event.target.value)
      .subscribe(
        (response: any) => {
          this._notificationService.printSuccessMessage(
            MessageContstants.UPDATED_OK_MSG
          );
          this.loadBaiViet();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  filterTrangThaiPd(item) {
    this.idpheduyet = item.value;
    this.loadBaiViet();
  }

  public lstCheckedTuNhayCam: any;
  @ViewChild("modalShowViPham") public modalShowViPham: ModalDirective;
  checkTuNhayCam() {
    this.busy = this._dataService
      .get("/api/diendanbaiviet/checktunhaycam?pheduyet=" + this.idpheduyet)
      .subscribe((response: any) => {
        this.lstCheckedTuNhayCam = response;
        this.modalShowViPham.show();
        this.loadBaiViet();
      });
  }
}
