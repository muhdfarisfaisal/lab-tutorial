Discount Eligibility Requirements

R1.
The system shall provide a discount API.

R2.
The API accepts the customer's age.

R3.
Customers aged 60 years or older shall receive
a 20% discount.

R4.
Customers younger than 60 shall receive
no discount.

R5.
Age must not be negative.

R6.
Age greater than 120 shall be considered invalid.

R7.
Invalid age input shall return an appropriate
validation error.

R8.
The API response shall include:

- age
- discount

R9.
Discount shall be represented as:
20% = 0.20
No discount = 0
