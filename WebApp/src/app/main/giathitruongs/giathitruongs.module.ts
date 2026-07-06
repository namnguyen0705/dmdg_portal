import { NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { GiathitruongsRoutingModule } from "./giathitruongs-routing.module";
import { FormsModule } from "@angular/forms";
import { BusyModule } from "angular2-busy";
import { ModalModule } from "ngx-bootstrap/modal";
import { PaginationModule } from "ngx-bootstrap/pagination";
import { FocusModule } from "../../core/common/forcus.module";
import { NgSelect2Module } from "ng-select2";
import { AngularDraggableModule } from "angular2-draggable";
import { NKDatetimeModule } from "ng2-datetime/ng2-datetime";
import { TextMaskModule } from "angular2-text-mask";
import { TabsModule } from "ngx-bootstrap/tabs";
import { CKEditorModule } from "ng2-ckeditor";
import { ModalimageModule } from "../../shared/modalimage/modalimage.module";
import { UploadService } from "../../core/services/upload.service";
import { NotificationService } from "../../core/services/notification.service";
import { DataService } from "../../core/services/data.service";
import { GiathitruongcategoryComponent } from "./giathitruongcategory/giathitruongcategory.component";
import { GiathitruonglistComponent } from "./giathitruonglist/giathitruonglist.component";
import { GiathitruongtiepnhanComponent } from "./giathitruongtiepnhan/giathitruongtiepnhan.component";
import { TypeaheadModule } from "ngx-bootstrap/typeahead";
import { DropdowntreeModule } from "../../shared/dropdowntree/dropdowntree.module";
import { BsDropdownModule } from "ngx-bootstrap";

@NgModule({
  imports: [
    CommonModule,
    GiathitruongsRoutingModule,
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
    TypeaheadModule.forRoot(),
    DropdowntreeModule,
    BsDropdownModule.forRoot(),
  ],
  declarations: [
    GiathitruongcategoryComponent,
    GiathitruonglistComponent,
    GiathitruongtiepnhanComponent,
  ],
  providers: [DataService, NotificationService, UploadService],
})
export class GiaThiTruongsModule {}
