import { NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { NgSelect2Module } from "ng-select2";
import { CommentRoutingModule } from "./comment-routing.module";
import { CommentComponent } from "./comment.component";
import { FormsModule } from "@angular/forms";
import { BusyModule } from "angular2-busy";
import { ModalModule } from "ngx-bootstrap/modal";
import { PaginationModule } from "ngx-bootstrap/pagination";
import { FocusModule } from "../../core/common/forcus.module";
import { AngularDraggableModule } from "angular2-draggable";
import { NotificationService } from "../../core/services/notification.service";
import { DataService } from "../../core/services/data.service";
import { BsDropdownModule } from "ngx-bootstrap";

@NgModule({
  imports: [
    CommonModule,
    CommentRoutingModule,
    FormsModule,
    AngularDraggableModule,
    BusyModule,
    ModalModule.forRoot(),
    FocusModule,
    PaginationModule.forRoot(),
    NgSelect2Module,
    BsDropdownModule.forRoot(),
  ],
  declarations: [CommentComponent],
  providers: [DataService, NotificationService],
})
export class CommentModule {}
