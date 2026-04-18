using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentNamespace
{
    public class StudentInfo
    {
        private string studentID;
        private string lastName;
        private string firstName;


        public StudentInfo(string id, string lname, string fname)
        {
            this.studentID = id;
            this.lastName = lname;
            this.firstName = fname;
        }

        public string ID
        {
            get { return this.studentID; }
            set { this.studentID = value; }
        }

        public string lastname
        {
            get { return this.lastName; }
            set { this.lastName = value; }
        }
        public string firstname
        {
            get { return this.firstName; }
            set { this.firstName = value; }
        }
    }
}