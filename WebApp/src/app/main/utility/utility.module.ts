import { NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { FooterComponent } from "./footer/footer.component";
import { FeedbackComponent } from "./feedback/feedback.component";
import { UtilityRouter } from "./utility.router";
import { SlideComponent } from "./slide/slide.component";
import { ContactDetailComponent } from "./contactdetail/contactdetail.component";
import { CKEditorModule } from "ng2-ckeditor";
import { ModalimageModule } from "../../shared/modalimage/modalimage.module";
import { FormsModule } from "@angular/forms";
import { BusyModule } from "angular2-busy";
import { ModalModule } from "ngx-bootstrap/modal";
import { PaginationModule } from "ngx-bootstrap/pagination";
import { FocusModule } from "../../core/common/forcus.module";
import { NgSelect2Module } from "ng-select2";
import { AngularDraggableModule } from "angular2-draggable";
import { PageComponent } from "./page/page.component";
import { TabsModule } from "ngx-bootstrap/tabs";
import { LinkwebComponent } from "./linkweb/linkweb.component";
import { LibraryComponent } from "./library/library.component";
import { ReceiveComponent } from "./receive/receive.component";
import { ContactComponent } from "./contact/contact.component";
import { MenuComponent } from "./menu/menu.component";
import { DropdowntreeModule } from "../../shared/dropdowntree/dropdowntree.module";
import { PagephanmemComponent } from "./pagephanmem/pagephanmem.component";
import { QuanlyfileComponent } from "./quanlyfile/quanlyfile.component";
import { TreeModule } from "angular-tree-component";
import { FileUploadModule } from "ng2-file-upload";
import { BsDropdownModule } from "ngx-bootstrap";
import { NKDatetimeModule } from "ng2-datetime/ng2-datetime";

import { ReceiveEmailComponent } from "./receiveemail/receiveemail.component";
import { SendmailuserComponent } from "./usermail/sendmailuser/sendmailuser.component";
import { UsermailComponent } from "./usermail/usermail.component";
import { ListuserComponent } from "./usermail/listuser/listuser.component";
import { SendmailhistoryComponent } from "./usermail/sendmailhistory/sendmailhistory.component";
@NgModule({
  imports: [
    CommonModule,
    UtilityRouter,
    CKEditorModule,
    ModalimageModule,
    FormsModule,
    BusyModule,
    ModalModule.forRoot(),
    PaginationModule.forRoot(),
    FocusModule,
    AngularDraggableModule,
    TabsModule.forRoot(),
    NgSelect2Module,
    DropdowntreeModule,
    TreeModule.forRoot(),
    FileUploadModule,
    BsDropdownModule.forRoot(),
    NKDatetimeModule,
  ],
  declarations: [
    FooterComponent,
    FeedbackComponent,
    SlideComponent,
    ContactDetailComponent,
    PageComponent,
    LinkwebComponent,
    LibraryComponent,
    ReceiveComponent,
    ContactComponent,
    MenuComponent,
    PagephanmemComponent,
    QuanlyfileComponent,
    ReceiveEmailComponent,
    SendmailuserComponent,
    UsermailComponent,
    ListuserComponent,
    SendmailhistoryComponent,
  ],
})
export class UtilityModule {}
