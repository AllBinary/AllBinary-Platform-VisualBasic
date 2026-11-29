' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class UserData
        Public Shared f_MAXLEN As Integer
        Public Const f_NAME As String = "USER_NAME"
        Public Const f_USERNAME As String = "CUSTOMER_USER_NAME"
        Public Const f_PASSWORD As String = "CUSTOMER_PASSWORD"
        Public Const f_PREFIXNAME As String = "CUSTOMER_PREFIX_NAME"
        Public Const f_FIRSTNAME As String = "CUSTOMER_FIRST_NAME"
        Public Const f_LASTNAME As String = "CUSTOMER_LAST_NAME"
        Public Const f_MIDDLENAME As String = "CUSTOMER_MIDDLE_NAME"
        Public Const f_SUFFIXNAME As String = "CUSTOMER_SUFFIX_NAME"
        Public Const f_COMPANY As String = "CUSTOMER_COMPANY"
        Public Const f_POSITIONATCOMPANY As String = "CUSTOMER_POSITION_AT_COMPANY"
        Public Const f_MAINEMAIL As String = "CUSTOMER_MAIN_EMAIL"
        Public Const f_SECONDARYEMAIL As String = "CUSTOMER_SECONDARY_EMAIL"
        Public Const f_HOMEPHONE As String = "CUSTOMER_HOME_PHONE"
        Public Const f_CELLPHONE As String = "CUSTOMER_CELL_PHONE"
        Public Const f_WORKPHONE As String = "CUSTOMER_WORK_PHONE"
        Public Const f_OTHERCONTACT As String = "CUSTOMER_OTHER_CONTACT"
        Public Const f_ELECTRONICDEVICE As String = "CUSTOMER_ELECTRONIC_DEVICE"
        Public Const f_FAX As String = "CUSTOMER_FAX"
        Public Const f_SECRET As String = "CUSTOMER_SECRET"
        Public Const f_PERMISSIONS As String = "CUSTOMER_PERMISSIONS"
        Public Const f_CONFIGURATION As String = "CUSTOMER_CONFIGURATION"

        Shared Sub New()
            UserData.f_MAXLEN = 250
        End Sub
    

        Public Sub New()
        End Sub
    End Class

End Namespace

