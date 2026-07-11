import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { Observable } from 'rxjs';

import { Student } from '../models/student';

@Injectable({
  providedIn: 'root'
})
export class StudentService {

  api="https://localhost:7073/api/Student";

  http=inject(HttpClient);

  getStudents():Observable<Student[]>{

    return this.http.get<Student[]>(this.api);

  }

  getStudent(id:number){

    return this.http.get<Student>(`${this.api}/${id}`);

  }

  addStudent(student:Student){

    return this.http.post(this.api,student);

  }

  updateStudent(id:number,student:Student){

    return this.http.put(`${this.api}/${id}`,student);

  }

  deleteStudent(id:number){

    return this.http.delete(`${this.api}/${id}`);

  }

}