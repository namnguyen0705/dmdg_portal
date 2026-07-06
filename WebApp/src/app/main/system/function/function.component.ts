import { Component, OnInit, ViewChild, ViewChildren } from '@angular/core';
import { DataService } from '../../../core/services/data.service';
import { NgForm } from '@angular/forms';
import { NotificationService } from '../../../core/services/notification.service';
import { UtilityService } from '../../../core/services/utility.service';
import { MessageContstants } from '../../../core/common/message.constants';
import { ModalDirective } from 'ngx-bootstrap/modal';
import { AuthenService } from '../../../core/services/authen.service';
import { FocusDirective } from '../../../core/common/focus';
import { Subscription } from 'rxjs';

@Component({
    selector: 'app-function',
    templateUrl: './function.component.html',
    styleUrls: ['./function.component.css']
})
export class FunctionComponent implements OnInit {

    @ViewChild('modalAddEdit') public modalAddEdit: ModalDirective;
    @ViewChild('permissionModal') public permissionModal: ModalDirective;

    public _functionHierachy: any[];
    public _functions: any[];
    public entity: any;
    public filter: string = '';
    public functionId: string;
    public _permission: any[];
    public editFlg: boolean = false;
    busy: Subscription;
    @ViewChildren(FocusDirective) inputs;
    public chucnang: any = {};
    public allRoles: any[];
    public IdRole: string = "";
    public IdKhachSan: string = null;

    constructor(private _dataService: DataService,
        private notificationService: NotificationService,
        private utilityService: UtilityService, public _authenService: AuthenService) {
        if (_authenService.checkAccess('FUNCTION') == false) {
            utilityService.navigateToError();
        }
    }

    ngOnInit() {
        this.loadData();
        this.loadRoles();
    }

    FocusInput(Name: string) {
        this.inputs.toArray().some(myInput =>
            myInput.focusIf(Name));
    }

    public showPermission() {
        this.busy = this._dataService.get('/api/appRole/getAllPermission?functionId=' + this.chucnang.IdFunction + '&idrole=' + this.IdRole).subscribe((response: any[]) => {
            this.functionId = this.chucnang.IdFunction;
            this._permission = response;
            this.permissionModal.show();
        }, error => this._dataService.handleError(error));

    }

    public savePermission(valid: boolean, _permission: any[]) {
        if (valid) {
            var data = {
                Permissions: this._permission,
                FunctionId: this.functionId,
                IdRole: this.IdRole
            }
            this._dataService.post('/api/appRole/savePermission', JSON.stringify(data)).subscribe((response: any) => {
                this.notificationService.printSuccessMessage(response);
                this.permissionModal.hide();
                this.loadData();
            }, error => this._dataService.handleError(error));
        }
    }

    public showAddModal() {
        this.entity = {};
        this.entity.Status = true;
        this.entity.ParentId = '';
        this.modalAddEdit.show();
        this.entity.Color = '#371f07';
        this.editFlg = false;
    }

    public showEditModal() {
        if(this.chucnang != null){
            this.busy = this._dataService.get('/api/function/detail/' + this.chucnang.IdFunction)
            .subscribe((response: any) => {
                this.entity = response;
                this.editFlg = true;
                this.modalAddEdit.show();
            }, error => this._dataService.handleError(error));
        }
    }

    onShow(event) {
        if (this.editFlg) {
            this.FocusInput("name");
        }
        else {
            this.FocusInput("id");
        }
    }

    //Load data
    public loadData() {
        this.busy = this._dataService.get('/api/function/getall?idRole=' + this.IdRole)
            .subscribe((response: any[]) => {
                // console.log(response);
                this._functions = [];
                this._functions = this.BuildTree(response);
                //console.log(this._functions);
                if (this._functions.length > 0) {
                    this._functions[0].Checked = true;
                    this.chucnang = this._functions[0];
                }
            }, error => this._dataService.handleError(error));

    }

    ChangedNhomQuyen(event){
        this.IdRole = event.value;
        this.IdKhachSan = event.data[0].IdKhachSan;
        // console.log(event);
        this.loadData();
    }

    ClickRow(event){
        this.chucnang = event;
        event.Checked = true;
    }

    BuildTree = (arr: any[]): any[] => {
        let roots: any[] = [];
        let parent = arr.filter(x => x.ParentId == null);
        for (var i = 0; i < parent.length; i++) {
            parent[i].expanded = true;
            parent[i].level = 0;
            roots.push(parent[i]);
            this.Tree(arr, parent[i], parent[i].level, roots);
        }
        //console.log(roots);
        return roots;
    }

    Tree(arr: any[], list: any, level: number, roots: any[]) {
        let childs = arr.filter(x => x.ParentId == list.IdFunction);
        if (childs.length > 0) {
            list.children = true;
            list.parentExpanded = true;
            for (var i = 0; i < childs.length; i++) {
                childs[i].expanded = true;
                childs[i].level = level + 25;
                roots.push(childs[i]);
                this.Tree(arr, childs[i], childs[i].level, roots);
            }
        }
    }

    Expanded(item) {
        item.parentExpanded = !item.parentExpanded;
        this.ExpandedBotton(this._functions, item.IdFunction, !item.parentExpanded)
    }

    ExpandedBotton(arr: any[], id: any, expanded: boolean) {
        let childs = arr.filter(x => x.ParentId == id);
        for (let child of childs) {
            child.expanded = !expanded;
            child.parentExpanded = true;
            this.ExpandedBotton(arr, child.IdFunction, expanded);
        }
        // console.log(childs);
    }

    loadRoles() {
        this.busy = this._dataService.get('/api/appRole/getlistall').subscribe((response: any[]) => {
          this.allRoles = [];
          this.allRoles.push({id: '', text: 'Chọn nhóm quyền...'});
        //   console.log(response);
          for (let role of response) {
            if(role.Name != 'Admin'){
                this.allRoles.push({ id: role.Id, text: role.Description, IdKhachSan: role.IdKhachSan });
            }
          }
          //console.log(response);
        }, error => this._dataService.handleError(error));
      }

    public saveChange(form: NgForm) {
        if (form.valid) {
            if (this.editFlg == false) {
                this.busy = this._dataService.post('/api/function/add', JSON.stringify(this.entity)).subscribe((response: any) => {
                    this.modalAddEdit.hide();
                    this.notificationService.printSuccessMessage(MessageContstants.CREATED_OK_MSG);
                    this.loadData();
                }, error => this._dataService.handleError(error));
            }
            else {
                this.busy = this._dataService.put('/api/function/update', JSON.stringify(this.entity)).subscribe((response: any) => {
                    this.modalAddEdit.hide();
                    this.notificationService.printSuccessMessage(MessageContstants.UPDATED_OK_MSG);
                    this.loadData();
                }, error => this._dataService.handleError(error));

            }
            form.resetForm();
        }

    }
    //Show edit form
    public showEdit(id: string) {
        this.busy = this._dataService.get('/api/function/detail/' + id).subscribe((response: any) => {
            this.entity = response;
            this.editFlg = true;
            if (this.entity.ParentId == null) {
                this.entity.ParentId = '';
            }
            this.modalAddEdit.show();
        }, error => this._dataService.handleError(error));
    }

    //Action delete
    public deleteConfirm(id: string): void {
        this.busy = this._dataService.delete('/api/function/delete', 'id', id).subscribe((response: any) => {
            this.notificationService.printSuccessMessage(MessageContstants.DELETED_OK_MSG);
            this.loadData();
        }, error => this._dataService.handleError(error));
    }
    //Click button delete turn on confirm
    public delete() {
        this.notificationService.printConfirmationDialog(MessageContstants.CONFIRM_DELETE_MSG, () => this.deleteConfirm(this.chucnang.IdFunction));
    }

}
