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
import { SystemConstants } from "../../core/common/system.constants";
import { FocusDirective } from "../../core/common/focus";
import { AuthenService } from "../../core/services/authen.service";
import { NgForm } from "@angular/forms";
import { Subscription } from "rxjs";

@Component({
  selector: "modalvideo",
  templateUrl: "./modalvideo.component.html",
  styleUrls: ["./modalvideo.component.css"],
})
export class ModalvideoComponent implements OnInit {
  public baseFolder: string = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @Output() SaveCompoleteVideo: EventEmitter<any> = new EventEmitter();
  @Output() OnHidden: EventEmitter<any> = new EventEmitter();
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public busy: Subscription;
  public hasBaseDropZoneOver: boolean = false;
  public entity: any;
  public aligns

  @ViewChildren(FocusDirective) inputs;
  constructor(
    public _authenService: AuthenService
  ) { }

  ngOnInit() {

  }

  FocusInput(Name: string) {

  }
  showModal() {
    this.aligns = [
      { id: 0, text: "Giữa" },
      { id: 1, text: "Trái" },
      { id: 2, text: "Phải" },
    ];
    this.entity = {};
    this.modalAddEdit.show();
  }

  onShow() { }

  handler() {

  }

  SaveChaged() {
    this.SaveCompoleteVideo.emit(this.entity);
    this.modalAddEdit.hide();
  }


}
