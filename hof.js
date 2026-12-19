// const departments = [
//   [
//     { name: "Ahmed", salary: 5000 },
//     { name: "Mohamed", salary: 4000 },
//   ],
//   [
//     { name: "Fathy", salary: 3000 },
//     { name: "Omar", salary: 2000 },
//   ],
// ];

// const settings = { bouns: 1000, multiplayer: 1.5, prefix: "EMP" };

// function processDepartmen(department, deptIndex, departments) {
//   return department.map(processEmployee, this);
// }
// function processEmployee(employee, index, department) {
//   return {
//     name: employee.name,
//     salary: (employee.salary + this.bouns) * this.multiplayer,
//     code: `${this.prefix} - ${index + 1}`,
//     department: departments.length,
//   };
// }

// const result = departments.map(processDepartmen, settings);
// console.log(result);

// - تضيف Bonus لكل مادة.
// - تحسب الدرجة النهائية لكل طالب.
// - تحسب المتوسط.
// - تحدد اسم المدرسة ورقم الطالب.

const schools = [
  {
    name: "School A",
    students: [
      { name: "Ahmed", grades: [80, 90, 70] },
      { name: "Mona", grades: [90, 85, 95] },
    ],
  },
  {
    name: "School B",
    students: [
      { name: "Ali", grades: [70, 75, 80] },
      { name: "Sara", grades: [95, 90, 85] },
    ],
  },
];

const config = {
  bonus: 5,
  maxGrade: 100,
  prefix: "STU",
};

function processSchool(school, schoolIndex, schools) {
  return school.map(processStudent, this);
}

function processStudent(student, index, prefix) {
  return {
    name: student.name,
    grades:
      (student.grades + this.bonus).reduce((sum, grade) => sum + grade) /
      grades.length,
    code: `${this.prefix} - ${index + 1}`,
  };
}

const result1 = schools.map(processSchool, config);
console.log(result1);
