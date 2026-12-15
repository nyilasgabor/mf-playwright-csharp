@issueReport
Feature: Ex28 - Submitting the issue report form
  The Digital Bank issue report form can only be submitted if the required fields are filled in,
  the privacy statement is accepted, and the user has completed the drag and drop validation.

  Background:
    Given I open the Digital Bank issue report page
    And the "Beküldés" button is disabled

  # Exercise 28/a – positive case
  @positive
  Scenario: Ex28a - The submit button becomes enabled after the required steps
    When I fill in the required fields
    And I accept the privacy statement
    And I complete the drag and drop validation
    Then the "Beküldés" button is enabled

  # Exercise 28/b – intentionally wrong locator: the test fails and a screenshot is taken
  @failing
  Scenario: Ex28b - A wrong locator fails the test and a screenshot is taken
    When I fill in the required fields
    And I accept the privacy statement
    And I complete the drag and drop validation using a wrong locator
    Then the "Beküldés" button is enabled
