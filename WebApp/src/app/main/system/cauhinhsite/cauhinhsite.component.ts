import { Component, OnInit, ViewChild, ViewChildren } from '@angular/core';
import { SystemConstants } from '../../../core/common/system.constants';
import { DataService } from '../../../core/services/data.service';
import { AuthenService } from '../../../core/services/authen.service';
import { NotificationService } from '../../../core/services/notification.service';
import { Subscription } from 'rxjs';
import { MessageContstants } from '../../../core/common/message.constants';
import { NgForm } from '@angular/forms';
import { ModalDirective } from 'ngx-bootstrap';
import { FocusDirective } from '../../../core/common/focus';

@Component({
  selector: 'app-cauhinhsite',
  templateUrl: './cauhinhsite.component.html',
  styleUrls: ['./cauhinhsite.component.css']
})
export class CauhinhsiteComponent implements OnInit {

  @ViewChild('modalAddEdit') public modalAddEdit: ModalDirective;
  public entity: any;
  public flagXem: boolean = false;
  public flagSave: boolean = false;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = '';
  public totalRow: number;
  public listDMTinhs: any[];
  public flagDelete: boolean = false;
  public flagEdit: boolean = false;
  public ckConfigFull: any = {};

  public dmkhuvucs: any[] = []

  public DMTinh_ADD: boolean = false;
  public DMTinh_UPDATE: boolean = false;
  public DMTinh_DEL: boolean = false;
  public viewModal: boolean = false;
  @ViewChildren(FocusDirective) inputs;

  constructor(private _dataService: DataService, private _notificationService: NotificationService,
    public _authenService: AuthenService) { }

  ngOnInit() {
    this.LoadData();
    this.configCK();
  }
  configCK() {
    this.ckConfigFull.toolbar = [
      [
        "Cut",
        "Copy",
        "Paste",
        "PasteText",
        "PasteFromWord"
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
      ["Link", "Unlink"],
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
      ["Maximize"]
    ];
    this.ckConfigFull.allowedContent = true;
    this.ckConfigFull.extraPlugins = "divarea";
    this.ckConfigFull.extraAllowedContent =
      "p(*)[*]{*};div(*)[*]{*};i(*)[*]{*};li(*)[*]{*};ul(*)[*]{*}";
    this.ckConfigFull.protectedSource = /<i[^>]*><\/i>/g;
    this.ckConfigFull.embed_provider =
      "//ckeditor.iframe.ly/api/oembed?url={url}&callback={callback}";
  }
  LoadData() {
    this.busy = this._dataService.get('/api/cauhinhsite/getbyid')
      .subscribe((response: any) => {
        this.entity = response;
      }, error => this._dataService.handleError(error));
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      this.flagSave = true;
      if (this.entity.Id != undefined) {
        this.busy = this._dataService.put('/api/cauhinhsite/update', JSON.stringify(this.entity))
          .subscribe((response: any) => {
            this._notificationService.printSuccessMessage(MessageContstants.UPDATED_OK_MSG);
          }, error => {
            this._dataService.handleError(error);
          });
      }
    }
  }
}
