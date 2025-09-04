# CIS API 

![alt text](<images/image project.png>)

The CIS API manages topics, ideas, and votes within the system. 
It extends the functionalities of the legacy system, allowing collaboration among authenticated users and adding new operations beyond user CRUD.

![alt text](<images/image cis.png>)

### OBJECTIVE 
- Implement create, edit, read, and delete operations for topics, ideas, and votes.
- Allow authenticated users to interact with the system's entities.
- Integrate with the Users API for authentication and access control.
- Offer advanced queries (by user, by topic, by idea).


### SCOPE
- Topics: create, edit, delete, list.
- Ideas: create, edit, delete, list by topic/user.
- Votes: vote on ideas, cancel votes, check votes.
- Users API Integration: all operations require prior authentication.
- Migration to NoSQL: future adaptation of the API to MongoDB.


### TECHNOLOGIES USED 
- API: RESTful
- Language: C#
- Database: MySQL (RDBMS) -> MongoDB (NoSQL)
- Version Control: Git/GitLab
- Methodology: SCRUM 
