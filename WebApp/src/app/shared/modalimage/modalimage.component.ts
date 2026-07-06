import {
  Component,
  OnInit,
  ViewChild,
  Output,
  EventEmitter,
  ViewChildren,
  Input,
} from "@angular/core";
import { ModalDirective } from "ngx-bootstrap/modal";
import { DataService } from "../../core/services/data.service";
import { NotificationService } from "../../core/services/notification.service";
import { MessageContstants } from "../../core/common/message.constants";
import { SystemConstants } from "../../core/common/system.constants";
import { FocusDirective } from "../../core/common/focus";
import { AuthenService } from "../../core/services/authen.service";
import { UtilityService } from "../../core/services/utility.service";
import { NgForm } from "@angular/forms";
import { Subscription } from "rxjs";
import { FileUploader, FileUploaderOptions, FileItem } from "ng2-file-upload";
import { TreeComponent } from "angular-tree-component";

@Component({
  selector: "modalimage",
  templateUrl: "./modalimage.component.html",
  styleUrls: ["./modalimage.component.css"],
})
export class ModalimageComponent implements OnInit {
  public baseFolder: string = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalFolder") public modalFolder: ModalDirective;
  @ViewChild("modalFile") public modalFile: ModalDirective;
  @Output() SaveCompolete: EventEmitter<any> = new EventEmitter();
  @Output() OnHidden: EventEmitter<any> = new EventEmitter();
  @ViewChild("treeFolder") tree: TreeComponent;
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

  @ViewChildren(FocusDirective) inputs;
  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  ngOnInit() {
    // this.setUploadFile();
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
          if (this.pathFolder != "") {
            this.findFolderByPath();
          } else {
            this.Folder = this.listFolders[0];
          }

          if (flagEdit == false) {
            this.loadFile();
          }
        }
      },
      (error) => this._dataService.handleError(error)
    );
  }

  loadFile() {
    this.busy = this._dataService
      .get(
        "/api/file/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&idFolder=" +
          this.Folder.Id +
          "&filter=" +
          this.filter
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
  private pathFolder;
  showImage(path?: any) {
    this.pathFolder = "";
    if (!this.IsCheck) {
      this.IsCheck = true;
      if (path != null && path != "") {
        var arr = path.split("/");
        arr.pop();
        let pat = arr.join("/") + "/";
        this.busy = this._dataService
          .get("/api/file/getbypath?pat=" + pat)
          .subscribe(
            (response: any) => {
              this.pathFolder = response;
              this.loadFolder();
            },
            (error) => this._dataService.handleError(error)
          );
      } else {
        this.loadFolder();
      }
    } else {
      if (path != null && path != "") {
        var arr = path.split("/");
        arr.pop();
        let pat = arr.join("/") + "/";
        this.busy = this._dataService
          .get("/api/file/getbypath?pat=" + pat)
          .subscribe(
            (response: any) => {
              this.pathFolder = response;
              this.findFolderByPath();
              setTimeout(() => {
                this.onInitialized(this.tree);
              }, 1);
            },
            (error) => this._dataService.handleError(error)
          );
      }
    }
    this.modalAddEdit.show();
  }

  onShow() {}

  handler() {
    this.OnHidden.emit(true);
    this.tree.treeModel.focusedNodeId = null;
    this.tree.treeModel.activeNodeIds = {};
  }

  showAddFolder() {
    this.entityFolder = {};
    this.entityFolder.ParentId = this.Folder.Id;
    this.modalFolder.show();
  }
  findFolderByPath() {
    this.listFolders.forEach((x) => {
      if (x.Id == this.pathFolder) {
        this.Folder = x;
        return;
      } else {
        if (x.children) {
          this.recursivefolderPath(x.children);
        }
      }
    });
  }
  recursivefolderPath(arr: any[]) {
    arr.forEach((x) => {
      if (x.Id == this.pathFolder) {
        this.Folder = x;
        return;
      } else {
        if (x.children) {
          this.recursivefolderPath(x.children);
        }
      }
    });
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
      let node = tree.treeModel.getNodeById(this.Folder.Id); // .getFocusedNode();
      if (node) {
        node.toggleActivated(true);
        // tree.treeModel.isActive(node);
        //node.setActiveNode(true);
      }
    }, 1);
  }

  SelectFolder(event) {
    this.Folder = event.node.data;
    this.loadFile();
  }

  UnSelectFolder(event) {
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
    // entity.Name = this.ImgSelect.Name;
    // entity.Path = this.webSite + this.ImgSelect.Path;
    // entity.NameFullSize = this.ImgSelect.NameFullSize;
    // entity.NameThumb = this.ImgSelect.NameThumb;
    entity = this.listFileSelects;
    this.SaveCompolete.emit(entity);
    this.modalAddEdit.hide();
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
      // console.log(this.uploader);
      // Viết thông báo các loại lỗi file vào đây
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
    if (event.ctrlKey) {
      fileimage.Checked = true;
    } else {
      this.listFileImage.forEach((item) => {
        item.Checked = false;
      });
      fileimage.Checked = true;
      this.listFileSelects = [];
    }
    this.listFileSelects.push(fileimage);
  }

  DbClickImage(event) {
    this.SaveChaged();
  }

  DeleteImage() {
    if (this.listFileSelects.length > 0) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.listFileSelects[0].Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/file/delete", "id", id)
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
}
