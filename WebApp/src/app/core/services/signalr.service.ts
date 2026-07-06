import { Injectable, EventEmitter } from '@angular/core';
import { SystemConstants } from './../common/system.constants';
import { AuthenService } from './authen.service';
declare var $: any;
@Injectable()
export class SignalrService {

  // Declare the variables  
  private proxy: any;
  private proxyName: string = 'dmdgxdhub';
  private connection: any;
  // create the Event Emitter  
  public announcementReceived: EventEmitter<any>;
  public publicNewReceived: EventEmitter<any>;


  public connectionEstablished: EventEmitter<Boolean>;
  public connectionExists: Boolean;

  constructor(private _authenService: AuthenService) {
    // Constructor initialization  
    this.connectionEstablished = new EventEmitter<Boolean>();
    this.announcementReceived = new EventEmitter<any>();
    this.publicNewReceived = new EventEmitter<any>();

    this.connectionExists = false;
    // create hub connection  
    this.connection = $.hubConnection(SystemConstants.BASE_API_APP);
    this.connection.cache = true;
    // this.connection = $.hubConnection('http://127.0.0.1:58584');
    this.connection.qs = { "token": _authenService.getLoggedInUser().tokenapp };
    this.connection.accessToken = _authenService.getLoggedInUser().tokenapp;
    // this.connection.headers = {
    //   'Content-Type': "application/json",
    //   "Authorization": 'Bearer ' + _authenService.getLoggedInUser().access_token
    // };
    // create new proxy as name already given in top 
    // console.log(_authenService.getLoggedInUser().access_token);
    this.proxy = this.connection.createHubProxy(this.proxyName);
    // register on server events  
    this.registerOnServerEvents();
    // call the connecion start method to start the connection to send and receive events. 
    // console.log(this.connection); 
    this.startConnection();
  }
  // check in the browser console for either signalr connected or not  
  private startConnection(): void {
    this.connection.start().done((data: any) => {
      // console.log('Now connected ' + data.transport.name + ', connection ID= ' + data.id);
      this.connectionEstablished.emit(true);
      this.connectionExists = true;
    }).fail((error: any) => {
      // console.log('Could not connect ' + error);
      this.connectionEstablished.emit(false);
    });
  }

  private registerOnServerEvents(): void {
    this.proxy.on('publicMoi', (publicNew: any) => {
      this.publicNewReceived.emit(publicNew);
    });
  }
}