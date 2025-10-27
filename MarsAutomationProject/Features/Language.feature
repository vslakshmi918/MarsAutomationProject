Feature: Manage Languages
  Each test is independent and handles its own data setup

  Background:
    Given I navigate to the login page
    And I login with email "subhavangalapudi@gmail.com" and password "Subha1982"
    And I am on the Home page

  Scenario: Add a single language
    When I click on the Add New button
    And I enter "Spanish" as the language name and "Basic" as the language level
    And I click on the Add button
    Then the language "Spanish" with level "Basic" should be listed in my languages

  Scenario Outline: Add multiple languages independently
    When I click on the Add New button
    And I enter "<Language>" as the language name and "<Level>" as the language level
    And I click on the Add button
    Then the language "<Language>" with level "<Level>" should be listed in my languages
    Examples:
      | Language | Level          |
      | English  | Basic          |
      | Tamil    | Fluent         |
      | French   | Conversational |

  Scenario Outline: Edit a language
    # Setup: Add the language first
    Given I have added language "<OriginalLanguage>" with level "<OriginalLevel>"
    # Test: Edit it
    When I edit the language "<OriginalLanguage>" to "<NewLanguage>" with level "<NewLevel>"
    Then the language "<NewLanguage>" with level "<NewLevel>" should be listed in my languages
    And the language "<OriginalLanguage>" should not be listed
    Examples:
      | OriginalLanguage | OriginalLevel | NewLanguage | NewLevel       |
      | English          | Basic         | English     | Conversational |
      | Tamil            | Fluent        | Tamil       | Basic          |
      | French           | Conversational| French      | Fluent         |

  Scenario Outline: Delete a language
    # Setup: Add the language first
    Given I have added language "<Language>" with level "<Level>"
    # Test: Delete it
    When I delete the language "<Language>"
    Then the language "<Language>" should not be listed in my languages
    Examples:
      | Language | Level  |
      | French   | Fluent |
      | Tamil    | Basic  |

  Scenario: Cannot add duplicate language
    # Setup: Add the language first
    Given I have added language "Spanish" with level "Basic"
    # Test: Try to add duplicate
    When I click on the Add New button
    And I enter "Spanish" as the language name and "Intermediate" as the language level
    And I click on the Add button
    Then I should see an error message "already exist"

  Scenario: Cannot add language without name
    When I click on the Add New button
    And I enter "" as the language name and "Intermediate" as the language level
    And I click on the Add button
    Then I should see an error message indicating language name is required