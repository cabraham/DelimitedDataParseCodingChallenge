The objective of the task is to implement a simple delimited file parser that parses Patient data.

## Requirements

In order to fulfill the requirements, please implement the following methods inside the PatientDataParser class: 

- ParseWithResults - that accepts a string[] and attempts to parse each line according to the business rules.  Results will include failure details.
- Parse - a convenience method that accepts a string[] method and returns only successfully parsed Patients

## Business Rules

- A MedicalRecordNumber must be greater than 0
- A VisitNumber must be 5 digits and greater than 0

## Assumptions

- Assume the only code-file you must modify is PatientDataParser.cs
- Assume that the first line in the string array is the header row and it will always be there.
- Assume that you do not have to worry about escaping characters.
- Assume that you do not have to worry about trimming a string.
- Assume that a valid dob will come in yyyy-MM-dd format.
- Assume the header row looks like this: "Firstname,Lastname,DateOfBirth,MedicalRecordNumber,VisitNumber,InsuranceProvider"


## Hints
Look at ParseFailureReason to understand the failure types we are trying to capture