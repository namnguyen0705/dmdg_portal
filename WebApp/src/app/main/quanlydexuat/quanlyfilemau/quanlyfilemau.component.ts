import { UploadService } from "./../../../core/services/upload.service";
import { Component, OnChanges, OnInit, ViewChild } from "@angular/core";
import { ModalDirective } from "ngx-bootstrap/modal";
import { Subscription } from "rxjs";
import { MessageContstants } from "../../../core/common/message.constants";
import { SystemConstants } from "../../../core/common/system.constants";
import { DataService } from "../../../core/services/data.service";
import { NotificationService } from "../../../core/services/notification.service";
import { NgForm } from "@angular/forms";

@Component({
  selector: "app-quanlyfilemau",
  templateUrl: "./quanlyfilemau.component.html",
  styleUrls: ["./quanlyfilemau.component.css"],
})
export class QuanlyfilemauComponent implements OnInit {
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("addEditForm") form: NgForm;
  public busy: Subscription;
  public totalRow: number;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public maxSize: number = SystemConstants.pageDisplay;
  public BASE_API = SystemConstants.BASE_API;
  public entity: any;
  public files: any[];
  public file: any;
  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    private _uploadService: UploadService
  ) { }

  ngOnInit() {
    this.loadFile();
  }

  loadFile() {
    this.file = {};
    this.busy = this._dataService.get("/api/filemau/getfiledexuat").subscribe(
      (response: any) => {
        this.totalRow = response.File.length;
        this.files = [];
        this.files = response.File;
        if (this.files.length > 0) {
          this.files[0].Checked = true;
          this.file = this.files[0];
        }
      },
      (error) => this._dataService.handleError(error)
    );
  }

  showAddFile() {
    this.entity = {};
    this.modalAddEdit.show();
  }

  showEditFile(flag: boolean) {
    if (this.file.Id) {
      this.busy = this._dataService
        .get("/api/filemau/getbyid/" + this.file.Id)
        .subscribe(
          (response: any) => {
            this.entity = response;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }
  public fileSelect: any;
  saveChange(form: NgForm) {
    if (form.valid) {
      let formData: FormData = new FormData();
      formData.append('files', this.fileSelect);

      if (this.entity !== "" && this.entity !== undefined && this.entity !== null) {
        for (var property in this.entity) {
          if (this.entity.hasOwnProperty(property)) {
            formData.append(property, this.entity[property]);
          }
        }
      }

      if (this.entity.Id == undefined) {
        this.busy = this._dataService
          .postFile("/api/filemau/add", formData)
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(MessageContstants.CREATED_OK_MSG);
              this.loadFile();
            },
            (error) => {
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .postFile("/api/filemau/update", formData)
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(MessageContstants.UPDATED_OK_MSG);
              this.loadFile();
            },
            (error) => {
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  ClickRow(event) {
    this.files.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.file = event;
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadFile();
  }

  fileSelected(file) {
    this.fileSelect = file;
    this.entity.TenTapTin = file.name;
  }

  public id: number;
  public entityFile: any = {};
  ChangedFile(event: any) {
    const file = event.currentTarget.files;
    let dotIndex = file["0"].name.lastIndexOf(".");
    let nameCheck = file["0"].name.substring(dotIndex + 1);
    if (nameCheck.includes("exe") || nameCheck.includes("bat")) {
      this._notificationService.printErrorMessage(
        MessageContstants.UPLOAD_FILE_FAILED
      );
    } else {
      this._uploadService
        .postWithFile(`/api/filemau/UploadFile/`, null, file)
        .then((res) => {
          if (res["success"]) {
            this.entityFile = {};
            this.entityFile.TapTin = res["filepath"];
            this.entityFile.TenTapTin = file["0"].name;
            this.entityFile.DungLuongTapTin = file["0"].size;
            // this.entityFile.IdMenu = this.id;
            this.addFile(this.entityFile);
            this.loadFile();
            this._notificationService.printSuccessMessage(
              MessageContstants.UPLOAD_FILE_SUCCESS
            );
            event.preventDefault();
          } else {
            this._notificationService.printErrorMessage(
              MessageContstants.UPLOAD_FILE_FAILED
            );
          }
        });
    }
  }

  addFile(entity) {
    this.busy = this._dataService
      .post(`/api/filemau/savefile`, entity)
      .subscribe((response: any) => {
        this.loadFile();
      });
  }

  getNameFile(name: string) {
    if (name != null && name != "") {
      let index = name.lastIndexOf("/");
      let newName = name.slice(index + 1, name.length);
      return newName;
    }
  }

  deleteFile(event) {
    let name = this.file.DuongDanTapTin;
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this._dataService
          .deleteByUrl("/api/filemau/deletefile?duongdantaptin=" + name)
          .subscribe((response: any) => {
            this._dataService
              .deleteByUrl(
                "/api/filemau/deletefilefromtable?id=" + this.file.Id
              )
              .subscribe((response: any) => {
                this.loadFile();
              });
            this._notificationService.printSuccessMessage(
              MessageContstants.DELETED_OK_MSG
            );
          });
      }
    );
  }
}
