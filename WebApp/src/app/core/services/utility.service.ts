import { Injectable } from "@angular/core";
import { Router } from "@angular/router";
import { Http } from "@angular/http";
import { UrlConstants } from "../common/url.constants";
import { AuthenService } from "./authen.service";
import createNumberMask from "text-mask-addons/dist/createNumberMask";

@Injectable()
export class UtilityService {
  private _router: Router;

  constructor(
    router: Router,
    private http: Http,
    private authenService: AuthenService
  ) {
    this._router = router;
  }

  convertDateTime(date: Date) {
    var _formattedDate = new Date(date.toString());
    return _formattedDate.toDateString();
  }

  navigate(path: string) {
    this._router.navigate([path]);
  }
  navigateToLogin() {
    this._router.navigate([UrlConstants.LOGIN]);
  }

  navigateToError() {
    this._router.navigate([UrlConstants.ERROR]);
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
    let childs = arr.filter((x) => x.ParentId == list.ID);
    //list.data.expanded = true;
    list.children = childs;
    for (var i = 0; i < childs.length; i++) {
      this.Tree(arr, childs[i]);
    }
  }

  Unflatten = (arr: any[]): any[] => {
    let map = {};
    let roots: any[] = [];
    for (var i = 0; i < arr.length; i += 1) {
      let node = arr[i];
      node.children = [];
      map[node.ID] = i; // use map to look-up the parents
      if (node.ParentId !== null) {
        arr[map[node.ParentId]].children.push(node);
      } else {
        roots.push(node);
      }
    }
    return roots;
  };

  public dateOptions: any = {
    locale: {
      format: "DD/MM/YYYY",
      separator: " - ",
      applyLabel: "Đồng ý",
      cancelLabel: "Hủy",
      fromLabel: "Từ",
      toLabel: "Tới",
      customRangeLabel: "Tùy chọn",
      weekLabel: "T",
      daysOfWeek: ["CN", "T2", "T3", "T4", "T5", "T6", "T7"],
      monthNames: [
        "Tháng 1",
        "Tháng 2",
        "Tháng 3",
        "Tháng 4",
        "Tháng 5",
        "Tháng 6",
        "Tháng 7",
        "Tháng 8",
        "Tháng 9",
        "Tháng 10",
        "Tháng 11",
        "Tháng 12",
      ],
      firstDay: 1,
    },
    autoApply: true,
    alwaysShowCalendars: true,
    showDropdowns: true,
    singleDatePicker: true,
  };

  datepickerOpts = {
    startDate: new Date(1920, 1, 1),
    endDate: new Date(2030, 1, 1),
    autoclose: true,
    todayHighlight: true,
    assumeNearbyYear: true,
    format: "dd/mm/yyyy",
    icon: "fa fa-calendar",
    language: "vi",
    placeholder: "Chọn ngày",
    // orientation: 'bottom',
    enableOnReadonly: false,
  };

  datepickerOptsTuNgay = {
    startDate: new Date(1920, 1, 1),
    endDate: new Date(2030, 1, 1),
    autoclose: true,
    todayHighlight: true,
    assumeNearbyYear: true,
    format: "dd/mm/yyyy",
    icon: "fa fa-calendar",
    language: "vi",
    placeholder: "Từ ngày",
    // orientation: 'bottom',
    enableOnReadonly: false,
  };

  datepickerOptsDenNgay = {
    startDate: new Date(1920, 1, 1),
    endDate: new Date(2030, 1, 1),
    autoclose: true,
    todayHighlight: true,
    assumeNearbyYear: true,
    format: "dd/mm/yyyy",
    icon: "fa fa-calendar",
    language: "vi",
    placeholder: "Đến ngày",
    // orientation: 'bottom',
    enableOnReadonly: false,
  };

  datepickerOption = (startDate: Date, endDate: Date): any => {
    let _startDate = new Date(2010, 1, 1);
    let _endDate = new Date(2030, 1, 1);
    if (startDate != null) {
      _startDate = startDate;
    }
    if (endDate != null) {
      _endDate = endDate;
    }
    return {
      startDate: _startDate,
      endDate: _endDate,
      autoclose: true,
      todayHighlight: true,
      assumeNearbyYear: true,
      format: "dd/mm/yyyy",
      icon: "fa fa-calendar",
      language: "vi",
      placeholder: "Chọn ngày",
      //orientation: 'bottom',
      enableOnReadonly: false,
    };
  };

  timepicker = {
    showMeridian: false,
    placeholder: "Giờ",
    minuteStep: 5,
  };

  filesCongVan = (file: String): any[] => {
    let filearray = null;
    if (file.length > 0) {
      filearray = file.split("|");
    }
    return filearray;
  };

  MakeSeoTitle(input: string) {
    if (input == undefined || input == "") return "";
    //Đổi chữ hoa thành chữ thường
    var slug = input.toLowerCase();

    //Đổi ký tự có dấu thành không dấu
    slug = slug.replace(/á|à|ả|ạ|ã|ă|ắ|ằ|ẳ|ẵ|ặ|â|ấ|ầ|ẩ|ẫ|ậ/gi, "a");
    slug = slug.replace(/é|è|ẻ|ẽ|ẹ|ê|ế|ề|ể|ễ|ệ/gi, "e");
    slug = slug.replace(/i|í|ì|ỉ|ĩ|ị/gi, "i");
    slug = slug.replace(/ó|ò|ỏ|õ|ọ|ô|ố|ồ|ổ|ỗ|ộ|ơ|ớ|ờ|ở|ỡ|ợ/gi, "o");
    slug = slug.replace(/ú|ù|ủ|ũ|ụ|ư|ứ|ừ|ử|ữ|ự/gi, "u");
    slug = slug.replace(/ý|ỳ|ỷ|ỹ|ỵ/gi, "y");
    slug = slug.replace(/đ/gi, "d");
    //Xóa các ký tự đặt biệt
    slug = slug.replace(
      /\`|\~|\!|\@|\#|\||\$|\%|\^|\&|\*|\(|\)|\+|\=|\,|\.|\/|\?|\>|\<|\'|\"|\:|\;|_/gi,
      ""
    );
    //Đổi khoảng trắng thành ký tự gạch ngang
    slug = slug.replace(/ /gi, "-");
    //Đổi nhiều ký tự gạch ngang liên tiếp thành 1 ký tự gạch ngang
    //Phòng trường hợp người nhập vào quá nhiều ký tự trắng
    slug = slug.replace(/\-\-\-\-\-/gi, "-");
    slug = slug.replace(/\-\-\-\-/gi, "-");
    slug = slug.replace(/\-\-\-/gi, "-");
    slug = slug.replace(/\-\-/gi, "-");
    //Xóa các ký tự gạch ngang ở đầu và cuối
    slug = "@" + slug + "@";
    slug = slug.replace(/\@\-|\-\@|\@/gi, "");

    return slug;
  }
  numberMask = createNumberMask({
    prefix: "",
    suffix: "",
    thousandsSeparatorSymbol: ".",
    decimalSymbol: ",",
    decimalLimit: 2,
    allowDecimal: true,
    allowNegative: true,
  });

  intMask = createNumberMask({
    prefix: "",
    suffix: "",
    thousandsSeparatorSymbol: ".",
    decimalSymbol: ",",
    decimalLimit: 2,
    allowDecimal: false,
    allowNegative: false,
  });
  UnMaskTienTe = (Decimal: string): number => {
    if (Decimal != null) {
      if (Decimal == "") {
        return null;
      }
      Decimal = Decimal.toString().replace(/[.]+/g, "");
      return parseFloat(Decimal.replace(/[,]+/g, "."));
    }
    return null;
  };

  MaskTienTe = (Decimal: number): string => {
    if (Decimal != null) {
      return Decimal.toString().replace(/[.]+/g, ",");
    }
  };

  ListTrangThai = (): any[] => {
    let listTrangThai = [];
    listTrangThai.push({ id: "SANSANG", text: "phong-sansang" });
    listTrangThai.push({ id: "NHANPHONG", text: "phong-nhanphong" });
    listTrangThai.push({ id: "SUACHUA", text: "phong-suachua" });
    listTrangThai.push({ id: "DONPHONGSS", text: "phong-don" });
    listTrangThai.push({ id: "DONPHONGNP", text: "phong-don" });
    listTrangThai.push({ id: "KHACHRANGOAI", text: "phong-rangoai" });
    listTrangThai.push({ id: "PHONGOLD", text: "phong-dango-cu" });
    return listTrangThai;
  };

  LoaiThoiGian = (): any[] => {
    let loaiThoiGian = [];
    loaiThoiGian.push({ id: "", text: "Loại thời gian" });
    loaiThoiGian.push({ id: "1", text: "Ngày ban hành" });
    loaiThoiGian.push({ id: "2", text: "Ngày gửi" });
    loaiThoiGian.push({ id: "3", text: "Ngày duyệt" });
    loaiThoiGian.push({ id: "4", text: "Ngày xuất bản" });
    return loaiThoiGian;
  };

  public ckConfig: any = {
    toolbar_Basic: [
      ["Source", "-"],
      [
        "Bold",
        "Italic",
        "Underline",
        "Strike",
        "-",
        "Subscript",
        "Superscript",
      ],
      ["NumberedList", "BulletedList", "-", "Outdent", "Indent", "Blockquote"],
      ["JustifyLeft", "JustifyCenter", "JustifyRight", "JustifyBlock"],
      ["Link", "Unlink", "Anchor"],
      ["Table", "HorizontalRule", "Smiley", "SpecialChar", "PageBreak"],
      ["Styles", "Format", "Font", "FontSize"],
    ],
    toolbar: "Basic",
    height: "130px",
    removePlugins: "elementspath",
  };
}
