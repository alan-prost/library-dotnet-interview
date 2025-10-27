## Welcome!

This repository contains a solution to a tech challenge described in the below section.  

## Problem domain 

This is designed to demonstrate practical skills around building and hosting Web APIs for Library Management Systems. 

There are multiple endpoints in the API which solves different challenges. 

* Librarian endpoint - This endpoint will return a JSON object in the format 
```
{
  "name": "Sarah Johnson", 
  "employeeId": "EMP-2024-001",
  "accessLevel": "Senior Librarian",
  "token": "lib-12345-67890-abcdef-ghijk"
}
```

* Book Search endpoint - This endpoint will need to accept query string parameters called "searchType" and "query" which will take in the following strings : 
  - "title" - Search books by title containing the query string
  - "author" - Search books by author containing the query string
  - "category" - Search books by category containing the query string
  - "available" - Return only available books (query parameter ignored)
  - "overdue" - Return books that are currently overdue (query parameter ignored)
  - "popular" - Return books sorted by popularity based on loan history (query parameter ignored)

It needs to call the "books" resource to get a list of available books and the "members" resource to get member loan information. 
Response will be in the same data structure as the "books" response (only filtered/sorted correctly). 

* Overdue Books endpoint - This endpoint returns all books that are currently overdue based on member loan data.

* Checkout endpoint - This endpoint proxies book checkout requests to an external library management service.

## What we expect from you 

* You are not required to produce any code yourself or make modifications to the shared code. 
* You will however need to spend a **maximum of 30 mins** to familiarise yourself with the code before attending the first interview. 
* The code will be used as a reference in our technical interview. 
* The technical interview will not be limited to the code shared.
