import { Component, OnInit, ViewChild, Output, EventEmitter, ViewChildren } from '@angular/core';
import { Subscription } from 'rxjs';
import { ModalDirective } from 'ngx-bootstrap/modal';
import { FocusDirective } from '../../../core/common/focus';
import { DataService } from '../../../core/services/data.service';
import { AuthenService } from '../../../core/services/authen.service';
import { NotificationService } from '../../../core/services/notification.service';
import { NgForm } from '@angular/forms';
import { MessageContstants } from '../../../core/common/message.constants';

@Component({
  selector: 'modal-phan-mem',
  templateUrl: './modal-phan-mem.component.html',
  styleUrls: ['./modal-phan-mem.component.css']
})
export class ModalPhanMemComponent implements OnInit {

  @ViewChild('modalAddEdit') public modalAddEdit: ModalDirective;
  public entityPhanMem: any;
  public flagXem: boolean = false;
  public flagSave: boolean = false;
  public busy: Subscription;

  @Output() SaveSuccess: EventEmitter<any> = new EventEmitter();
  @Output() CloseModal: EventEmitter<any> = new EventEmitter;
  @ViewChildren(FocusDirective) inputs;


  constructor(private _dataService: DataService, private _notificationService: NotificationService, public _authenService: AuthenService) { }

  ngOnInit() {

  }

  FocusInput(Name: string) {
    this.inputs.toArray().some(myInput =>
      myInput.focusIf(Name));
  }

  onShow() {
    this.FocusInput("ten");
  }

  AddPhanMem() {
    this.ThemMoi();
    this.modalAddEdit.show();
  }

  EditPhanMem(id: string, flag: boolean) {
    this.busy = this._dataService.get('/api/phanmem/getbyid/' + id)
      .subscribe((response: any) => {
        this.entityPhanMem = response;
        this.flagXem = flag;
        this.flagSave = false;
        this.modalAddEdit.show();
      }, error => this._dataService.handleError(error));
  }

  ThemMoi() {
    this.entityPhanMem = {};
    this.entityPhanMem.Status = true;
    this.flagXem = false;
    this.flagSave = false;
  }

  saveChange(form: NgForm, flagThemMoi: boolean) {
    if (form.valid) {
      this.flagSave = true;
      if (this.entityPhanMem.Id == undefined) {
        this.busy = this._dataService.post('/api/phanmem/add', JSON.stringify(this.entityPhanMem))
          .subscribe((response: any) => {
            form.resetForm();
            if (flagThemMoi) {
              setTimeout(() => {
                this.ThemMoi();
              }, 50);
              this.FocusInput("ma");
            }
            else {
              this.modalAddEdit.hide();
            }
            this._notificationService.printSuccessMessage(MessageContstants.CREATED_OK_MSG);
            this.SaveSuccess.emit(response);
          }, error => {
            this.flagSave = false;
            this._dataService.handleError(error);
          });
      }
      else {
        this.busy = this._dataService.put('/api/phanmem/update', JSON.stringify(this.entityPhanMem))
          .subscribe((response: any) => {
            form.resetForm();
            if (flagThemMoi) {
              setTimeout(() => {
                this.ThemMoi();
              }, 50);
              this.FocusInput("ma");
            }
            else {
              this.modalAddEdit.hide();
            }
            this._notificationService.printSuccessMessage(MessageContstants.UPDATED_OK_MSG);
            this.SaveSuccess.emit(response);
          }, error => {
            this.flagSave = false;
            this._dataService.handleError(error);
          });
      }
    }
  }

  OnHidden() {
    this.CloseModal.emit();
  }

}
