import { NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { PostCategoryComponent } from "./post-category/post-category.component";
import { PostListComponent } from "./post-list/post-list.component";
import { PostRouter } from "./post.router";
import { FormsModule } from "@angular/forms";
import { BusyModule } from "angular2-busy";
import { ModalModule } from "ngx-bootstrap/modal";
import { PaginationModule } from "ngx-bootstrap/pagination";
import { FocusModule } from "../../core/common/forcus.module";
import { NgSelect2Module } from "ng-select2";
import { AngularDraggableModule } from "angular2-draggable";
import { NKDatetimeModule } from "ng2-datetime/ng2-datetime";
import { TextMaskModule } from "angular2-text-mask";
import { DataService } from "../../core/services/data.service";
import { NotificationService } from "../../core/services/notification.service";
import { TabsModule } from "ngx-bootstrap/tabs";
import { CKEditorModule } from "ng2-ckeditor";
import { ModalimageModule } from "../../shared/modalimage/modalimage.module";
import { ModalvideoModule } from "../../shared/modalvideo/modalvideo.module";
import { DropdowntreeModule } from "../../shared/dropdowntree/dropdowntree.module";
import { UploadService } from "../../core/services/upload.service";
import { BsDropdownModule } from "ngx-bootstrap";
@NgModule({
  imports: [
    CommonModule,
    PostRouter,
    FormsModule,
    AngularDraggableModule,
    BusyModule,
    ModalModule.forRoot(),
    FocusModule,
    NgSelect2Module,
    PaginationModule.forRoot(),
    NKDatetimeModule,
    TextMaskModule,
    CKEditorModule,
    TabsModule.forRoot(),
    ModalimageModule,
    ModalvideoModule,
    DropdowntreeModule,
    BsDropdownModule.forRoot()
  ],
  declarations: [PostCategoryComponent, PostListComponent],
  providers: [DataService, NotificationService, UploadService],
})
export class PostModule { }
