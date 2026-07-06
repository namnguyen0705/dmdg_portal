import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from './header.component';
import { BusyModule } from 'angular2-busy';
import { FormsModule } from '@angular/forms';
import { ModalModule } from 'ngx-bootstrap/modal';
import { AngularDraggableModule } from 'angular2-draggable';
import { UtilityService } from '../../core/services/utility.service';
import { AuthenService } from '../../core/services/authen.service';
import { DataService } from '../../core/services/data.service';
import { SelectService } from '../../core/services/common/select.service';
import { SignalrService } from '../../core/services/signalr.service';
import { NotificationService } from '../../core/services/notification.service';
import { NgSelect2Module } from 'ng-select2';
import { RouterModule } from '@angular/router';
import { PaginationModule } from 'ngx-bootstrap/pagination';

@NgModule({
    imports: [
        CommonModule,
        BusyModule,
        FormsModule,
        RouterModule,
        ModalModule.forRoot(),
        AngularDraggableModule,
        NgSelect2Module,
        PaginationModule
    ],
    declarations: [HeaderComponent],
    providers: [UtilityService, AuthenService, DataService, NotificationService, SelectService, SignalrService],
    exports: [HeaderComponent]
})
export class HeaderModule { }
