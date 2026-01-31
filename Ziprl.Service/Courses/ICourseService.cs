using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zirpl.Models.Courses;

namespace Ziprl.Service.Courses
{
    public interface ICourseService
    {
        // ici on va crer les differents methodes qu'on aurra besoin 

        //Courses
        bool DoesCourseExists(int id);
        int GetCourseCount();
        int AddCourse(Course contact);
        void DeleteCourse(int id);
        Course? GetCourse(int id);
        void UpdateCourse(Course contact);
        Course[] GetCourseList(int skip, int take, string search);

        //Students

        bool DoesStudentExistsInCourse(int courseId, int studentId);
        int GetStudentCount(int courseId);
        int AddStudentToCourse(int courseId, Student student);
        void DeleteStudentFromCourse(int courseId, int studentId);
        Student? GetStudentInCourse(int courseId, int studentId);
        void UpdateStudentInCourse(int coursId, Student student);
        Student[] GetStudentsInCourseList(int courseId, int skip , int take);
        void SetStudentIdentificationImage(int  courseId, int studentId, byte[] image ,string fileName);

    }
}
