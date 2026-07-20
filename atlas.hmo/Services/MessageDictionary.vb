Public Class MessageDictionary

#Region "Common"
    Public Shared duplicate_validation_message As String = "Duplicate {0}."

    Public Shared invalid_validation_message As String = "Invalid {0}"

    Public Shared invalidEmail_validation_message As String = "Invalid {0} format."
    Public Shared Cancellation_validation_message As String = "Cancellation date is already uploaded in {0}"

#End Region



#Region "Enrollment"

    Public Shared memberType_validation_message As String = "Invalid {0}, should be 'Principal' or 'Dependent' only."




#End Region

#Region "Amendment"

    Public Shared blank_validation_message As String = "{0} cannot be set to blank."

    Public Shared uniqueId_validation_message As String = "Updating {0} is applicable for Principal only"
#End Region
#Region "PayrollInput"

    Public Shared percentageSharing_message As String = "Invalid Percentage Sharing Employee Paid before promotion value, Must have '%' sign."
    Public Shared termsOfInitial As String = "Invalid Terms value, Must be numeric value."
#End Region


End Class
