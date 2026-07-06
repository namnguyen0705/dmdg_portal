export class CommonFunc{
    public static isEmptyCongViec(cv):boolean{
        for (const prop in cv) {
          if(prop == 'IdDinhMuc') continue;
          if(cv[prop]) return false;
        }
        return true;
      }
}