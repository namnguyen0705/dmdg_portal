import { saveAs } from "file-saver";
import {
  Component,
  OnInit,
  ViewChild,
  Output,
  EventEmitter,
  ViewChildren,
  Input,
  AfterViewInit,
} from "@angular/core";
import { ModalDirective } from "ngx-bootstrap/modal";
import { DataService } from "../../../core/services/data.service";
import { NotificationService } from "../../../core/services/notification.service";
import { MessageContstants } from "../../../core/common/message.constants";
import { SystemConstants } from "../../../core/common/system.constants";
import { FocusDirective } from "../../../core/common/focus";
import { AuthenService } from "../../../core/services/authen.service";
import { UtilityService } from "../../../core/services/utility.service";
import { NgForm } from "@angular/forms";
import { Subscription } from "rxjs";
import { FileUploader, FileUploaderOptions, FileItem } from "ng2-file-upload";
import { Http } from "@angular/http";

@Component({
  selector: "app-quanlyfile",
  templateUrl: "./quanlyfile.component.html",
  styleUrls: ["./quanlyfile.component.css"],
})
export class QuanlyfileComponent implements OnInit {
  public baseFolder: string = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalFolder") public modalFolder: ModalDirective;
  @ViewChild("modalFile") public modalFile: ModalDirective;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public listFolders: any[];
  public Folder: any = {};
  public ParentFolder: any;
  public entityFolder: any;
  public busy: Subscription;
  public listFileEdit: any[];
  public listFiles: any[];
  public listFileImage: any[];
  // public ImgSelect: any = {};
  public flagXem: boolean = false;
  public listFileSelects: any[] = [];
  public IsCheck: boolean = false;

  public uploader: FileUploader = new FileUploader({});
  private uploaderOptions: FileUploaderOptions = {};
  public hasBaseDropZoneOver: boolean = false;

  public duoifile: string = "";
  public userUploadFile: string = "";

  @ViewChildren(FocusDirective) inputs;
  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService,
    private http: Http
  ) {}

  ngOnInit() {
    // this.setUploadFile();
    this.loadFolder();
    this.loadAllUser();
    this.LoadFileSize();
  }
  public fileSize: any;
  LoadFileSize() {
    this.busy = this._dataService.get("/api/cauhinhsite/getbyid").subscribe(
      (response: any) => {
        this.fileSize = response.SizeFileUpload;
      },
      (error) => this._dataService.handleError(error)
    );
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  loadFolder(flagEdit: boolean = false) {
    this.busy = this._dataService.get("/api/folder/getall").subscribe(
      (response: any[]) => {
        this.Folder = {};
        this.listFolders = this.BuildTree(response);
        if (this.listFolders.length > 0) {
          this.Folder = this.listFolders[0];
          if (flagEdit == false) {
            this.loadFile();
          }
        }
      },
      (error) => this._dataService.handleError(error)
    );
  }

  loadFile() {
    if (this.duoifile == null || this.duoifile == "Tất cả") {
      this.duoifile = "";
    }
    this.busy = this._dataService
      .get(
        "/api/file/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&idFolder=" +
          this.Folder.Id +
          "&filter=" +
          this.filter +
          "&duoifile=" +
          this.duoifile +
          "&userUploadFile=" +
          this.userUploadFile
      )
      .subscribe(
        (response: any) => {
          this.listFileImage = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public lstUser: any[] = [];
  loadAllUser() {
    this.busy = this._dataService
      .get("/api/appUser/getalluser")
      .subscribe((response: any) => {
        this.lstUser = response;
      });
  }

  getUserName(item): any {
    let name;
    this.lstUser.forEach((x) => {
      if (item == x.Id) {
        name = x.FullName;
      }
    });
    this.lstUserCreated.push(name);
    return name;
  }

  showAddFolder() {
    this.entityFolder = {};
    this.entityFolder.ParentId = this.Folder.Id;
    this.modalFolder.show();
  }

  showEditFolder() {
    if (this.Folder.Id) {
      this.busy = this._dataService
        .get("/api/folder/getbyid/" + this.Folder.Id)
        .subscribe(
          (response: any) => {
            this.entityFolder = response;
            this.modalFolder.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  onShowFolder() {
    this.FocusInput("nameFolder");
  }

  treeOptions = {
    isExpandedField: "expanded",
    idField: "Id",
  };

  onInitialized(tree) {
    setTimeout(() => {
      tree.treeModel.focusNextNode();
      let node = tree.treeModel.getFocusedNode();
      if (node) {
        node.toggleActivated(true);
      }
    }, 1);
  }

  SelectFolder(event) {
    this.Folder = event.node.data;
    this.loadFile();
  }

  UnSelectFolder(event) {
    this.pageIndex = 1;
    this.Folder = {};
  }

  saveChangeFolder(form: NgForm) {
    if (form.valid) {
      if (this.entityFolder.Id == undefined) {
        this.busy = this._dataService
          .post("/api/folder/add", JSON.stringify(this.entityFolder))
          .subscribe(
            (response: any) => {
              this.modalFolder.hide();
              form.resetForm();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadFolder();
            },
            (error) => this._dataService.handleError(error)
          );
      } else {
        this.busy = this._dataService
          .put("/api/folder/update", JSON.stringify(this.entityFolder))
          .subscribe(
            (response: any) => {
              this.modalFolder.hide();
              form.resetForm();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadFolder(true);
            },
            (error) => this._dataService.handleError(error)
          );
      }
    }
  }

  SaveChaged() {
    let entity: any = {};
    entity = this.listFileSelects;
  }

  BuildTree = (arr: any[]): any[] => {
    let roots: any[] = [];
    roots = arr.filter((x) => x.ParentId == null);
    for (var i = 0; i < roots.length; i++) {
      this.Tree(arr, roots[i]);
    }
    return roots;
  };

  Tree(arr: any[], list: any) {
    let childs = arr.filter((x) => x.ParentId == list.Id);
    list.expanded = true;
    list.children = childs;
    for (var i = 0; i < childs.length; i++) {
      this.Tree(arr, childs[i]);
    }
  }

  showUploadFile() {
    this.setUploadFile();
    this.listFileEdit = [];
    this.uploader.queue = [];
    this.modalFile.show();
  }

  saveChangeFile(form: NgForm) {
    if (this.uploader.queue.length > 0) {
      this.uploader.options.additionalParameter = {
        type: "file",
        folder: this.Folder.Id,
      };
      this.uploader.uploadAll();
    }
  }

  public fileOverBase(e: any): void {
    this.hasBaseDropZoneOver = e;
  }

  removeFileEdit(item) {
    let index = this.listFileEdit.findIndex((x) => x.Id == item);
    if (index > -1) {
      this.listFileEdit.splice(index, 1);
    }
  }

  removeFile(item) {
    this.uploader.removeFromQueue(item);
    if (this.uploader.queue.filter((x) => x.isSuccess == false).length > 0) {
    } else {
      this.listFiles = [];
      for (let item of this.uploader.queue) {
        this.listFiles.push({
          File: item._xhr.response.replace(/"/gi, ""),
          FileName: item.file.name,
        });
      }
    }
  }

  private setUploadFile() {
    this.uploaderOptions.url = this.baseFolder + "/api/file/UploadFile";
    let authHeader: any[] = [];
    authHeader.push({
      name: "Authorization",
      value: "Bearer " + this._authenService.getLoggedInUser().access_token,
    });
    this.uploaderOptions.headers = authHeader;
    this.uploader.setOptions(this.uploaderOptions);

    this.uploader.onErrorItem = (
      item: any,
      response: any,
      status: any,
      headers: any
    ) => {
      this._notificationService.printErrorMessage(
        "File tải lên quá dung lượng."
      );
    };
    this.uploader.onCompleteAll = () => {
      if (this.uploader.queue.filter((x) => x.isSuccess == false).length > 0) {
      } else {
        this.listFiles = [];
        for (let item of this.uploader.queue) {
          this.listFiles.push({
            File: item._xhr.response.replace(/"/gi, ""),
            FileName: item.file.name,
          });
        }
        this.modalFile.hide();
        // this.loadFile();
      }
    };
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadFile();
  }

  SelectImage(event, fileimage: any) {
    // if (event.ctrlKey) {
    //   fileimage.Checked = true;
    // } else {
    this.listFileImage.forEach((item) => {
      item.Checked = false;
    });
    fileimage.Checked = true;
    this.listFileSelects = [];
    // }
    this.listFileSelects.push(fileimage);
    if (this.listFileSelects.length > 0) {
      this.isDownLoad = false;
    } else {
      this.isDownLoad = true;
    }
  }

  ClickRow(event) {
    this.listFileSelects = [];
    this.listFileImage.forEach((x) => {
      x.Checked = false;
    });
    event.Checked = true;
    this.listFileSelects.push(event);
    if (this.listFileSelects.length > 0) {
      this.isDownLoad = false;
    } else {
      this.isDownLoad = true;
    }
  }

  public lstFileType: any[] = [];
  getFileType(event) {
    var fileName, fileExtension;
    fileName = event;
    fileExtension = fileName.substr(fileName.lastIndexOf(".") + 1);
    this.lstFileType.push(fileExtension);
    return fileExtension;
  }

  public lstUserCreated: any[] = [];
  getName(event) {
    var fileName, fileExtension;
    fileName = event;
    fileExtension = fileName.substring(fileName.lastIndexOf("."), 0);
    return fileExtension;
  }

  DbClickImage(event) {
    this.SaveChaged();
  }

  DeleteImage() {
    var lst = this.listFileSelects.map((x) => x.Id);
    if (lst.length > 0) {
      this._notificationService.printConfirmationDialog(
        "Bạn có chắc muốn xóa tệp tin này?",
        () => this.deleteItemConfirm(JSON.stringify(lst))
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/file/delete", "lstid", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.listFileSelects = [];
        this.loadFile();
      });
  }

  DeleteFolder() {
    if (this.Folder.Id) {
      this._notificationService.printConfirmationDialog(
        "Bạn có muốn xóa thư mục " + this.Folder.Name + " đi không?",
        () => this.deleteFolderConfirm(this.Folder.Id)
      );
    }
  }

  deleteFolderConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/folder/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadFolder();
      });
  }

  public isListView: boolean;

  listView() {
    this.isListView = true;
  }

  gridView() {
    this.isListView = false;
  }

  findByFilter(item) {
    if (item.value == "Tất cả") {
      this.duoifile = "";
    } else {
      this.duoifile = item.value;
    }

    this.pageIndex = 1;
    this.loadFile();
    this.isShowFilter = false;
  }

  findByUserFilter(item) {
    this.userUploadFile = item.value;
    this.pageIndex = 1;
    this.loadFile();
  }

  public allowClear: boolean = true;

  filterClick(event) {
    if (event.value == null) {
      this.pageIndex = 1;
    }
  }

  fileFilter() {
    this.isShowFilter = !this.isShowFilter;
    this.isShowUserFilter = false;
    this.removeDup(this.lstFileType);
  }
  public isShowUserFilter: boolean;
  userFilter() {
    this.isShowUserFilter = !this.isShowUserFilter;
    this.isShowFilter = false;
    this.removeDupName(this.lstUserCreated);
  }
  public isShowFilter: boolean;

  public lstTypeUnique: any[] = [];
  removeDup(name) {
    let unique = {};
    name.forEach((i) => {
      if (!unique[i]) {
        unique[i] = true;
      }
    });
    this.lstTypeUnique = Object.keys(unique);
    this.lstTypeUnique.unshift("Tất cả");
  }

  public lstNameUnique: any[] = [];
  removeDupName(name) {
    let unique = {};
    name.forEach((i) => {
      if (!unique[i]) {
        unique[i] = true;
      }
    });
    this.lstNameUnique = Object.keys(unique);
  }

  public options: any = {
    dropdownAutoWidth: true,
    closeOnSelect: true,
    placeholder: "Chọn",
  };

  public lstFileUpload: any[] = [];
  public dungLuongFile: number;

  public isDownLoad: boolean = true;
  downLoadFile(event: any) {
    let href =
      this.baseFolder +
      this.listFileSelects[0].Path +
      this.listFileSelects[0].Name;
    saveAs(href, this.listFileSelects[0].Name);
  }
}
