import { Component, HostListener, OnInit, ViewChild, inject, ChangeDetectionStrategy } from '@angular/core';
import { Member } from '../../_models/member';
import { AccountService } from '../../_services/account.service';
import { MembersService } from '../../_services/members.service';
import { TabsModule } from 'ngx-bootstrap/tabs';
import { FormsModule, NgForm } from '@angular/forms';
import { Notifications } from '../../notifications';
import { PhotoEditorComponent } from "../photo-editor/photo-editor.component";
import { TimeagoModule } from 'ngx-timeago';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-member-edit',
  imports: [TabsModule, FormsModule, PhotoEditorComponent,DatePipe,TimeagoModule],
  templateUrl: './member-edit.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './member-edit.component.css'
})
export class MemberEditComponent implements OnInit {
@ViewChild('editForm') editForm? : NgForm;
@HostListener('window:beforeunload',['$event']) notify($event:any) {
  if (this.editForm?.dirty){
    $event.returnValue = true;
  }

}
  member?: Member;
  private accountService = inject(AccountService);

  private memberService = inject(MembersService);

  private notifications = inject(Notifications);
  
  ngOnInit(): void {
    this.loadMember()
      
  }


  loadMember(){
    const user = this.accountService.currentUser();
    if(!user) return;

    this.memberService.getMember(user.username).subscribe({
      next: member => this.member = member
    })
  }


  updateMember(){
    this.memberService.updateMember(this.editForm?.value).subscribe({
      next: _ =>{
        this.notifications.success("Profile updated successfully")
    this.editForm?.reset(this.member);

      }
    })
    
  }

onMemberChange(event: Member){
  this.member = event;
}



}
