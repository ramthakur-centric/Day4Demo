
## Day6 Work
## Original Problem Statement & Baseline Results
- Added `PrimeController` with an endpoint to check if a number is prime.
- Endpoint: `GET /prime/isprime/{number}` returns whether the provided number is prime.
- Security compliance: User input is validated, and the entered number must be greater than 1 and not exceed 90,000. Returns clear error messages for invalid input. This prevents abuse and ensures safe, predictable API behavior.

- Prompt: "//Copilot: Create a Controller and Add method to that to check if the provided number is Prime or not"
- Prompt: "Optimize this method to achive the security compliances; PrimeNumber to check will be an user input; Entered number should not be greated that 90,000;"
- Prompt: "//Add a unit test file for this method and add the unit test to that"
- Prompt: "//It looks like some of the edge cases are missing, add edge cases."
- Prompt: "//Copilot: Create a Controller and Add method to that to check if the provided number is Prime or not"
- Prompt: "Optimize this method to achive the security compliances; PrimeNumber to check will be an user input; Entered number should not be greated that 90,000;"


- Added `AuthController` with a `/auth/login` endpoint for user login.
- The login method now uses SHA256 hashing for password comparison, avoiding plain text and hardcoded credentials.
- Returns a dummy JWT token on successful login (replace with real token logic in production).
- Prompt: "//Copilot : add API endpoint for user login which I will call from my UI later"
- Prompt: "This method is not secure, make the changes accordingly to this login method"
- Prompt: "based on above suggestion , modify the method"
- Prompt: "Please use SHA256/SHA512"
	- Prompt: "//copilot: Add the unit test which cover the login mthod, keep in mind the edge cases as well"
	- Unit tests for AuthController cover correct credentials, wrong credentials, empty/null values, and other edge cases.

Test summary: total: 7, failed: 0, succeeded: 7, skipped: 0

- Added `AuthController` with a `/auth/login` endpoint for user login.
- The login method now uses SHA256 hashing for password comparison, avoiding plain text and hardcoded credentials.
- Returns a dummy JWT token on successful login (replace with real token logic in production).
- Prompt: "//Copilot : add API endpoint for user login which I will call from my UI later"
- Prompt: "This method is not secure, make the changes accordingly to this login method"
- Prompt: "based on above suggestion , modify the method"
- Prompt: "Please use SHA256/SHA512"


### Test Output
- All unit tests for PrimeController now pass, including edge cases:
  - The test for 89999 was corrected to expect `false` (not prime).
- Tests cover valid primes, non-primes, negative numbers, zero, large valid/invalid values, and boundary/invalid input (e.g., numbers <= 1 and > 90,000).
- Example output:
```
Test summary: total: 15, failed: 0, succeeded: 15, skipped: 0



#Day 4
# Code Review Summary

## Original Problem Statement & Baseline Results
- The project contained a controller with blocking IO and a highly inefficient CalculateTotal method (unnecessary loops, redundant operations, and junk data creation).
- The original CalculateTotal method performed 1000 redundant iterations per input and built a junk string by concatenating 10,000 times, resulting in poor performance and high resource usage.
- Initially no unit test was there.

## Decision
- Refactored blocking IO and inefficient logic in controllers.
- Improved performance and readability.
- Added unit tests and linter configuration.
- Optimized CalculateTotal method:
	- Removed unnecessary loops and redundant operations
	- Used LINQ for efficient total calculation
	- Used `new string('x', 10000)` for junk data
	- Added input validation for best practices

## Copilot Prompts Used & Raw Suggestions
- Prompt: "//Copilot: Optimize CalculateTotal method using best practices"
- Describe the blocking IO issue in .NET controller.
- Analyze and optimize the CalculateTotal method.
- Set up basic tests, linter config, and workflow documentation.
- Link project to GitHub and prepare for PR.
- Copilot: Optimize CalculateTotal method using best practices

## Test Output
- All unit tests for CalculateTotalController passed successfully.
- Tests demonstrate identical output for sample inputs and handle empty arrays.
-
Test summary: total: 4, failed: 0, succeeded: 4, skipped: 0, duration: 12.4s
Build succeeded with 5 warning(s)
