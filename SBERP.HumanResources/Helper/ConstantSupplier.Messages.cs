namespace SBERP.HumanResources.Helper
{
    /// <summary>
    /// API messages that were literal strings in the services (Arabic localization, Phase 3). Each name is the
    /// MessageCode the clients receive; the English text below is the same as Resources/Messages.resx and the
    /// Arabic is in Resources/Messages.ar.resx (see HrMessages).
    /// </summary>
    public static partial class ConstantSupplier
    {
        #region Messages — converted literals
        public const string CYCLE_CODE_DUPLICATE           = "Cycle code already exists.";
        public const string INVALID_CYCLE_ID               = "Invalid cycle id";
        public const string CYCLE_NOT_FOUND                = "Cycle not found";
        public const string COMPETENCY_CODE_DUPLICATE      = "Competency code already exists.";
        public const string INVALID_COMPETENCY_ID          = "Invalid competency id";
        public const string COMPETENCY_NOT_FOUND           = "Competency not found";
        public const string INVALID_EMPLOYEE_ID            = "Invalid employee id";
        public const string INVALID_REGISTRATION_ID        = "Invalid registration id";
        public const string DATE_RANGE_MAX_62_DAYS         = "Choose a date range of at most 62 days.";
        public const string INVALID_DEVICE_ID              = "Invalid device id";
        public const string DEVICE_INVALID_IP              = "Invalid IP address.";
        public const string DEVICE_NOT_FOUND               = "Device not found";
        public const string INVALID_ZONE_ID                = "Invalid zone id";
        public const string ZONE_INVALID_IP_RANGE          = "Invalid IP range. Use addresses like 192.168.1.0/24, separated by commas.";
        public const string ZONE_RULE_REQUIRED             = "Enter at least one IP range, Wi-Fi BSSID or GPS position with radius.";
        public const string ZONE_NOT_FOUND                 = "Zone not found";
        public const string INVALID_COMPANY_ID             = "Invalid company id.";
        public const string INVALID_BRANCH_ID              = "Invalid branch id.";
        public const string BRANCH_NOT_FOUND               = "Branch not found.";
        public const string BRANCH_FETCH_ONE_SUCCESS       = "Branch fetched successfully.";
        public const string COMPANY_ID_REQUIRED            = "A valid CompanyId is required.";
        public const string COMPANY_NOT_ACTIVE             = "Selected company does not exist or is inactive.";
        public const string BRANCH_UPDATE_SUCCESS          = "Branch updated successfully.";
        public const string BRANCH_CREATE_SUCCESS          = "Branch created successfully.";
        public const string BRANCH_HAS_DEPENDENTS          = "Cannot remove a branch that still has active departments or employees.";
        public const string BRANCH_DELETE_SUCCESS          = "Branch removed successfully.";
        public const string COMPANY_NOT_FOUND              = "Company not found.";
        public const string COMPANY_FETCH_ONE_SUCCESS      = "Company fetched successfully.";
        public const string COMPANY_UPDATE_SUCCESS         = "Company updated successfully.";
        public const string COMPANY_CREATE_SUCCESS         = "Company created successfully.";
        public const string COMPANY_HAS_DEPENDENTS         = "Cannot remove a company that still has active branches, departments, or employees.";
        public const string COMPANY_DELETE_SUCCESS         = "Company removed successfully.";
        public const string INVALID_DEPARTMENT_ID          = "Invalid department id";
        public const string INVALID_ID_FOR_UPDATE          = "Invalid id for update";
        public const string DESIGNATION_FETCH_SUCCESS      = "Designations fetched successfully.";
        public const string INVALID_DESIGNATION_ID         = "Invalid designation id";
        public const string DESIGNATION_IN_USE_INACTIVATED = "Designation in use — inactivated instead of removed.";
        public const string EMPLOYEE_INITIAL_DATA_FETCH    = "Employee initial data fetched.";
        public const string INVALID_EMPLOYEE_ID_FOR_UPDATE = "Invalid employee id for update";
        public const string INVALID_GOAL_ID                = "Invalid goal id";
        public const string GOAL_NOT_FOUND                 = "Goal not found";
        public const string INVALID_REVIEW_ID              = "Invalid review id";
        public const string REVIEW_NOT_FOUND               = "Review not found";
        public const string HRSET_DAY_CUTOFF_INVALID       = "Day cut-off time must be HH:mm, e.g. 04:00.";
        public const string HRSET_UNKNOWN_TIME_ZONE        = "Unknown time zone. Use e.g. Asia/Dubai or Arabian Standard Time.";
        public const string INVALID_JOB_POSTING_ID         = "Invalid job posting id";
        public const string INVALID_REQUISITION_ID         = "Invalid requisition id";
        public const string INVALID_APPLICATION_ID         = "Invalid application id";
        public const string INVALID_INTERVIEW_ID           = "Invalid interview id";
        public const string INTERVIEW_NOT_FOUND            = "Interview not found";
        public const string INVALID_OFFER_ID               = "Invalid offer id";
        public const string INVALID_CANDIDATE_ID           = "Invalid candidate id";
        public const string INVALID_LEAVE_TYPE_ID          = "Invalid leave type id";
        public const string LEAVE_TYPE_CODE_DUPLICATE      = "Leave type code already exists.";
        public const string LEAVE_TYPE_NOT_FOUND           = "Leave type not found";
        public const string POLICY_CODE_DUPLICATE          = "Policy code already exists.";
        public const string INVALID_POLICY_ID              = "Invalid policy id";
        public const string POLICY_NOT_FOUND               = "Policy not found";
        public const string INVALID_ONBOARDING_ID          = "Invalid onboarding id";
        public const string INVALID_TASK_ID                = "Invalid task id";
        public const string TASK_NOT_FOUND                 = "Task not found";
        public const string INVALID_COST_CENTER_ID         = "Invalid cost center id";
        public const string COSTCENTER_SELF_PARENT         = "A cost center cannot be its own parent.";
        public const string COSTCENTER_IN_USE              = "Cost center is still used by employees, positions or child cost centers.";
        public const string JOBGRADE_MIN_EXCEEDS_MAX       = "Reference minimum salary cannot exceed the maximum.";
        public const string JOBGRADE_IN_USE                = "Job grade is still assigned to employees or positions.";
        public const string CALENDAR_DUPLICATE             = "A holiday calendar with the same name already exists.";
        public const string CALENDAR_IN_USE                = "Calendar is assigned to one or more branches; reassign them first.";
        public const string INVALID_CALENDAR_ID            = "Invalid calendar id";
        public const string HOLIDAY_DATE_EXISTS            = "That date is already a holiday in this calendar.";
        public const string TIME_RANGE_INVALID             = "To-time must be after from-time.";
        public const string INVALID_REQUEST_ID             = "Invalid request id";
        public const string OVERTIME_NOT_FOUND             = "Overtime request not found";
        public const string ONLY_PENDING_EDITABLE          = "Only pending requests can be edited.";
        public const string REGULARIZATION_NOT_FOUND       = "Regularization not found";
        public const string COMPONENT_CODE_DUPLICATE       = "Component code already exists.";
        public const string INVALID_COMPONENT_ID           = "Invalid component id";
        public const string COMPONENT_NOT_FOUND            = "Component not found";
        public const string INVALID_STRUCTURE_ID           = "Invalid structure id";
        public const string STRUCTURE_NOT_FOUND            = "Structure not found";
        public const string INVALID_RUN_ID                 = "Invalid run id";
        public const string INVALID_PAYSLIP_ID             = "Invalid payslip id";
        public const string PAYSLIP_NOT_FOUND              = "Payslip not found";
        public const string LOAN_INSTALLMENT_INVALID       = "Installment amount and count must be positive.";
        public const string INVALID_LOAN_ID                = "Invalid loan id";
        public const string LOAN_NOT_FOUND                 = "Loan not found";
        public const string LOAN_HAS_RECOVERIES            = "Loan already has recoveries; can't edit terms.";
        public const string POSITION_HEADCOUNT_MIN         = "Budgeted headcount must be at least 1.";
        public const string POSITION_MIN_EXCEEDS_MAX       = "Minimum salary cannot exceed maximum salary.";
        public const string POSITION_SELF_REPORT           = "A position cannot report to itself.";
        public const string INVALID_POSITION_ID            = "Invalid position id";
        public const string POSITION_OCCUPIED              = "Position is occupied; release its holders before removing.";
        public const string POSITION_FILL_DELTA_INVALID    = "Delta must be +1 (assign) or -1 (release).";
        public const string INVALID_SEPARATION_ID          = "Invalid separation id";
        public const string SEPARATION_NOT_FOUND           = "Separation not found";
        public const string SEPARATION_NOT_EDITABLE        = "This separation has progressed past Pending and can't be edited.";
        public const string SEPARATION_NOT_REMOVABLE       = "This separation has progressed and can't be removed; cancel it instead.";
        public const string INVALID_CLEARANCE_ID           = "Invalid clearance id";
        public const string INVALID_EXIT_INTERVIEW_ID      = "Invalid exit interview id";
        public const string EXIT_INTERVIEW_NOT_FOUND       = "Exit interview not found";
        public const string SHIFT_CODE_DUPLICATE           = "Shift code already exists.";
        public const string INVALID_SHIFT_ID               = "Invalid shift id";
        public const string SHIFT_NOT_FOUND                = "Shift not found";
        public const string SHIFT_IN_USE                   = "Shift is assigned in a roster and can't be removed.";
        public const string INVALID_ROSTER_ID              = "Invalid roster id";
        public const string ROSTER_NOT_FOUND               = "Roster not found";
        public const string HEADCOUNT_BELOW_FILLED = "Budgeted headcount cannot be below the {0} seat(s) already filled.";
        #endregion

        #region Messages — stored procedure results (MessageCode column)
        public const string COMPANY_CODE_DUPLICATE               = "Duplicate company code.";
        public const string COMPANY_INACTIVATED_HAS_DEPENDENTS   = "Inactivated — still has active branches, departments, or employees.";
        public const string RECORD_REMOVED                       = "Removed.";
        public const string RECORD_INACTIVATED                   = "Inactivated.";
        public const string BRANCH_CODE_DUPLICATE                = "Duplicate branch code.";
        public const string BRANCH_INACTIVATED_HAS_DEPENDENTS    = "Inactivated — still has active departments or employees.";
        public const string DEPARTMENT_INACTIVATED_HAS_EMPLOYEES = "Inactivated — has employees.";
        public const string POSITION_FILLED_BELOW_ZERO           = "Filled count cannot go below zero.";
        public const string POSITION_HEADCOUNT_EXCEEDED          = "Assigning would exceed budgeted headcount.";
        public const string POSITION_STATUS_UPDATED              = "Position status updated.";
        public const string OFFER_NOT_ACCEPTED                   = "Offer must be Accepted before onboarding.";
        public const string OFFER_ALREADY_ONBOARDED              = "This offer has already been onboarded.";
        public const string ONBOARDING_NO_ACTIVE_COMPANY         = "No active company is configured — set one up in Organization Setup first.";
        public const string ONBOARDING_NO_VACANT_SEAT            = "The offered position has no vacant seat left (raise its budgeted headcount first).";
        public const string REQUEST_ALREADY_FINALISED            = "Request is already finalised.";
        public const string OVERTIME_STATUS_UPDATED              = "Overtime request updated.";
        public const string REGULARIZATION_STATUS_UPDATED        = "Regularization updated.";
        public const string LEAVE_DATE_RANGE_INVALID             = "To-date is before from-date.";
        public const string LEAVE_DURATION_INVALID               = "Invalid leave duration.";
        public const string LEAVE_OVERLAP                        = "Overlapping leave already exists for these dates.";
        public const string LEAVE_BALANCE_INSUFFICIENT           = "Insufficient leave balance.";
        public const string LEAVE_APPLIED_PENDING                = "Leave applied; pending approval.";
        public const string LEAVE_APP_NOT_FOUND                  = "Application not found.";
        public const string LEAVE_APP_FINALISED                  = "Application is already finalised.";
        public const string LEAVE_APP_ALREADY_APPROVED           = "Application is already approved.";
        public const string PAYROLL_WORKING_DAYS_INVALID         = "Working days must be greater than zero.";
        public const string PAYROLL_PERIOD_LOCKED                = "Payroll for this period is already approved or paid.";
        public const string PAYROLL_RUN_NOT_FOUND                = "Run not found.";
        public const string PAYROLL_RUN_CANCELLED                = "Run is cancelled.";
        public const string PAYROLL_RUN_PAID                     = "Run is already paid.";
        public const string PAYROLL_RUN_UPDATED                  = "Payroll run updated.";
        public const string REVIEW_RATINGS_SAVED                 = "Ratings saved.";
        public const string REVIEW_UPDATED                       = "Review updated.";
        public const string CYCLE_UPDATED                        = "Cycle updated.";
        public const string SEPARATION_APPROVE_BAD_STATE         = "Only a Draft or Pending separation can be approved.";
        public const string SEPARATION_APPROVED                  = "Separation approved; clearance checklist created.";
        public const string CLEARANCE_NOT_FOUND                  = "Clearance line not found.";
        public const string CLEARANCE_UPDATED                    = "Clearance updated.";
        public const string SEPARATION_SETTLE_BAD_STATE          = "Separation must be In Clearance to settle.";
        public const string CLEARANCE_BLOCKED                    = "A clearance line is Blocked — resolve it before settling.";
        public const string CLEARANCE_INCOMPLETE                 = "All clearance lines must be Cleared before settling.";
        public const string SEPARATION_SETTLED                   = "Separation settled; offboarded event queued.";
        public const string SEPARATION_CANCEL_SETTLED            = "A settled separation can no longer be cancelled.";
        public const string SEPARATION_COMPLETE_BAD_STATE        = "Only a settled separation can be completed.";
        public const string SEPARATION_UPDATED                   = "Separation updated.";
        public const string POSITION_HEADCOUNT_UPDATED           = "Position headcount updated ({0}/{1}).";
        public const string LEAVE_ENTITLEMENTS_GRANTED           = "Entitlements granted for {0} policy(ies).";
        public const string PAYROLL_PROCESSED                    = "Payroll processed for {0} employee(s).";
        public const string REVIEWS_INITIATED                    = "Initiated {0} review(s).";
        public const string SP_ERROR                             = "The operation could not be completed. Please check the data and try again.";
        #endregion

        #region Messages — Arabic localization (optional Arabic fields, company language)
        public const string LOCALIZED_TEXT_INVALID               = "{0} must be at most {1} characters and cannot contain control characters.";
        public const string DEFAULT_LANGUAGE_INVALID             = "Default language must be 'en' or 'ar'.";
        public const string NAME_AR_DUPLICATE                    = "Another record already uses this Arabic name.";
        #endregion
    }
}
