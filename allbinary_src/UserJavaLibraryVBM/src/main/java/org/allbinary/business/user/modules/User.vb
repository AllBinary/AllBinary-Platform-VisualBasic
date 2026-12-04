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

    Public Class User
        Implements UserInterface
        Public f_logUtil As LogUtil
        Public f_userName As String
        Public f_prefixName As String
        Public f_firstName As String
        Public f_lastName As String
        Public f_middleName As String
        Public f_suffixName As String
        Public f_company As String
        Public f_positionAtCompany As String
        Public f_mainEmail As String
        Public f_secondaryEmail As String
        Public f_homePhone As String
        Public f_cellPhone As String
        Public f_workPhone As String
        Public f_otherContact As String
        Public f_electronicDevice As String
        Public f_fax As String
        Public f_role As UserRole
        Public f_encryption As String
        Public f_secret As String
        Public f_password As Password
        Public f_enable As String
        Public f_permissions As String
        Public f_userConfigurationInterface As UserConfigurationInterface

        Private Sub jfields_User()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_User()
        Me.f_userConfigurationInterface = UserConfigurationInterfaceFactory.getInstance()
        Me.f_password = New Password(StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Sub New(ByVal request As HttpServletRequest)
            Me.jfields_User()
        Me.getFormData(New RequestParams(request).toHashMap())
        Me.f_userConfigurationInterface = UserConfigurationInterfaceFactory.getInstance(Me.getRole())
        End Sub
    

        Public Sub New(ByVal userHashMap As HashMap)
            Me.jfields_User()
        Me.getFormData(userHashMap)
        Me.f_userConfigurationInterface = UserConfigurationInterfaceFactory.getInstance(Me.getRole())
        End Sub
    

        Public Overridable Overloads Sub getFormData(ByVal userHashMap As HashMap)
        Me.f_userName = New UserName(userHashMap).[get]()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim passwordString As String = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_PASSWORD), String))
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If stringValidationUtil_.isEmpty(Me.f_userName) AndAlso stringValidationUtil_.isEmpty(passwordString) Then
            Me.f_userName = stringUtil_.getNonNull(CType(userHashMap.[get](WeblisketSessionData.f_REMOVABLEUSERNAME), String))
            passwordString = stringUtil_.getNonNull(CType(userHashMap.[get](WeblisketSessionData.f_REMOVABLEPASSWORD), String))
        End If
        Dim encryption As String = stringUtil_.getNonNull(CType(userHashMap.[get](EntryData.getInstance().f_ENCRYPTION), String))
        Dim secret As String = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_SECRET), String))
        Me.f_password = New Password(passwordString)
        Me.f_prefixName = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_PREFIXNAME), String))
        Me.f_firstName = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_FIRSTNAME), String))
        Me.f_lastName = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_LASTNAME), String))
        Me.f_middleName = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_MIDDLENAME), String))
        Me.f_suffixName = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_SUFFIXNAME), String))
        Me.f_company = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_COMPANY), String))
        Me.f_positionAtCompany = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_POSITIONATCOMPANY), String))
        Me.f_mainEmail = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_MAINEMAIL), String))
        Me.f_secondaryEmail = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_SECONDARYEMAIL), String))
        Me.f_homePhone = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_HOMEPHONE), String))
        Me.f_cellPhone = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_CELLPHONE), String))
        Me.f_workPhone = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_WORKPHONE), String))
        Me.f_otherContact = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_OTHERCONTACT), String))
        Me.f_electronicDevice = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_ELECTRONICDEVICE), String))
        Me.f_fax = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_FAX), String))
        Me.f_role = UserRoleB.getRole(CType(userHashMap.[get](JString.toString(UserRoleData.f_NAME)), String))
        Me.f_permissions = stringUtil_.getNonNull(CType(userHashMap.[get](UserData.f_PERMISSIONS), String))
        If (Not (stringValidationUtil_.isEmpty(Me.f_permissions))) AndAlso (JString.compareTo(Me.f_permissions, StoreFrontData.getInstance().f_NAME) = 0) Then
        Me.f_permissions = stringUtil_.getNonNull(CType(userHashMap.[get](StoreFrontData.getInstance().f_NAME), String))
        ElseIf Me.f_permissions Is Nothing Then
            Me.f_permissions = "No Permissions"
        End If
        Me.f_enable = stringUtil_.getNonNull(CType(userHashMap.[get](EntryData.getInstance().f_ENABLE), String))
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Try
            Dim valid As Object = True
            If Not (UserName.getInstance().isValid(Me.f_userName).booleanValue()) Then
                valid = False
            End If
            If Not (Me.f_password.isValid().booleanValue()) Then
                valid = False
            End If
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            If Not (stringValidationUtil_.isValidRequired(Me.f_firstName, 1, UserData.f_MAXLEN)) Then
                valid = False
            End If
            If Not (stringValidationUtil_.isValidRequired(Me.f_lastName, 1, UserData.f_MAXLEN)) Then
                valid = False
            End If
            If (Not (stringValidationUtil_.isValidRequired(Me.f_mainEmail, 1, UserData.f_MAXLEN))) OrElse (JString.indexOf(Me.f_mainEmail, "@") = (-1)) Then
                valid = False
            End If
            Return valid
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VALIDATIONERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put("Failed to validate form", Me, commonStrings_.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Try
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(UserName.getValidationInfo(Me.f_userName))
            stringBuffer.append(Me.f_password.getValidationInfo())
            If Not (stringValidationUtil_.isValidRequired(Me.f_firstName, 1, UserData.f_MAXLEN)) Then
                stringBuffer.append("Please enter a valid First Name.<br />")
            End If
            If Not (stringValidationUtil_.isValidRequired(Me.f_lastName, 1, UserData.f_MAXLEN)) Then
                stringBuffer.append("Please enter a valid Last Name.<br />")
            End If
            If (Not (stringValidationUtil_.isValidRequired(Me.f_mainEmail, 1, UserData.f_MAXLEN))) OrElse (JString.indexOf(Me.f_mainEmail, "@") = (-1)) Then
                stringBuffer.append("Please enter a valid email address.<br />")
            End If
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Validating Form"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub setUserName(ByVal value As String)
        Me.f_userName = value
        End Sub
    

        Public Overridable Overloads Sub setPrefixName(ByVal value As String)
        Me.f_prefixName = value
        End Sub
    

        Public Overridable Overloads Sub setFirstName(ByVal value As String)
        Me.f_firstName = value
        End Sub
    

        Public Overridable Overloads Sub setLastName(ByVal value As String)
        Me.f_lastName = value
        End Sub
    

        Public Overridable Overloads Sub setMiddleName(ByVal value As String)
        Me.f_middleName = value
        End Sub
    

        Public Overridable Overloads Sub setSuffixName(ByVal value As String)
        Me.f_suffixName = value
        End Sub
    

        Public Overridable Overloads Sub setCompany(ByVal value As String)
        Me.f_company = value
        End Sub
    

        Public Overridable Overloads Sub setPositionAtCompany(ByVal value As String)
        Me.f_positionAtCompany = value
        End Sub
    

        Public Overridable Overloads Sub setMainEmail(ByVal value As String)
        Me.f_mainEmail = value
        End Sub
    

        Public Overridable Overloads Sub setSecondaryEmail(ByVal value As String)
        Me.f_secondaryEmail = value
        End Sub
    

        Public Overridable Overloads Sub setHomePhone(ByVal value As String)
        Me.f_homePhone = value
        End Sub
    

        Public Overridable Overloads Sub setCellPhone(ByVal value As String)
        Me.f_cellPhone = value
        End Sub
    

        Public Overridable Overloads Sub setWorkPhone(ByVal value As String)
        Me.f_workPhone = value
        End Sub
    

        Public Overridable Overloads Sub setOtherContact(ByVal value As String)
        Me.f_otherContact = value
        End Sub
    

        Public Overridable Overloads Sub setElectronicContact(ByVal value As String)
        Me.f_electronicDevice = value
        End Sub
    

        Public Overridable Overloads Sub setFax(ByVal value As String)
        Me.f_fax = value
        End Sub
    

        Public Overridable Overloads Sub setRole(ByVal role As UserRole)
        Me.f_role = role
        End Sub
    

        Public Overridable Overloads Sub setPermissions(ByVal value As String)
        Me.f_permissions = value
        End Sub
    

        Public Overridable Overloads Sub setEncryption(ByVal value As String)
        Me.f_encryption = value
        End Sub
    

        Public Overridable Overloads Sub setSecret(ByVal value As String)
        Me.f_secret = value
        End Sub
    

        Public Overridable Overloads Sub setPassword(ByVal value As String)
        Me.f_password.[set](value)
        End Sub
    

        Public Overridable Overloads Sub enable()
        Me.setEnable("Yes")
        End Sub
    

        Public Overridable Overloads Sub disable()
        Me.setEnable("No")
        End Sub
    

        Public Overridable Overloads Sub setEnable(ByVal enable As String)
        Me.f_enable = enable
        End Sub
    

        Public Overridable Overloads Function getUserName() As String
        Return Me.f_userName
        End Function
    

        Public Overridable Overloads Function getPrefixName() As String
        Return Me.f_prefixName
        End Function
    

        Public Overridable Overloads Function getFirstName() As String
        Return Me.f_firstName
        End Function
    

        Public Overridable Overloads Function getLastName() As String
        Return Me.f_lastName
        End Function
    

        Public Overridable Overloads Function getMiddleName() As String
        Return Me.f_middleName
        End Function
    

        Public Overridable Overloads Function getSuffixName() As String
        Return Me.f_suffixName
        End Function
    

        Public Overridable Overloads Function getCompany() As String
        Return Me.f_company
        End Function
    

        Public Overridable Overloads Function getPositionAtCompany() As String
        Return Me.f_positionAtCompany
        End Function
    

        Public Overridable Overloads Function getMainEmail() As String
        Return Me.f_mainEmail
        End Function
    

        Public Overridable Overloads Function getSecondaryEmail() As String
        Return Me.f_secondaryEmail
        End Function
    

        Public Overridable Overloads Function getHomePhone() As String
        Return Me.f_homePhone
        End Function
    

        Public Overridable Overloads Function getCellPhone() As String
        Return Me.f_cellPhone
        End Function
    

        Public Overridable Overloads Function getWorkPhone() As String
        Return Me.f_workPhone
        End Function
    

        Public Overridable Overloads Function getOtherContact() As String
        Return Me.f_otherContact
        End Function
    

        Public Overridable Overloads Function getElectronicContact() As String
        Return Me.f_electronicDevice
        End Function
    

        Public Overridable Overloads Function getFax() As String
        Return Me.f_fax
        End Function
    

        Public Overridable Overloads Function getRole() As UserRole
        Return Me.f_role
        End Function
    

        Public Overridable Overloads Function getPermissions() As String
        Return Me.f_permissions
        End Function
    

        Public Overridable Overloads Function getEncryption() As String
        Return Me.f_encryption
        End Function
    

        Public Overridable Overloads Function getSecret() As String
        Return Me.f_secret
        End Function
    

        Public Overridable Overloads Function getPassword() As String
        Return Me.f_password.[get]()
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim values As BasicArrayList = New BasicArrayListD()
        values.add(Me.f_userName)
        values.add(Me.f_prefixName)
        values.add(Me.f_firstName)
        values.add(Me.f_lastName)
        values.add(Me.f_middleName)
        values.add(Me.f_suffixName)
        values.add(Me.f_company)
        values.add(Me.f_positionAtCompany)
        values.add(Me.f_mainEmail)
        values.add(Me.f_secondaryEmail)
        values.add(Me.f_homePhone)
        values.add(Me.f_cellPhone)
        values.add(Me.f_workPhone)
        values.add(Me.f_otherContact)
        values.add(Me.f_electronicDevice)
        values.add(Me.f_fax)
        values.add(JR.toString(Me.getRole()))
        Dim userConfigurationDomDocumentMapping_ As UserConfigurationDomDocumentMapping = New UserConfigurationDomDocumentMapping(Me.getUserConfigurationInterface())
        values.add(userConfigurationDomDocumentMapping_.toDomDocumentString())
        values.add(Me.f_permissions)
        values.addAllList(Me.f_password.toVector(Me.f_secret))
        values.add(Me.f_enable)
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time_ As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        values.add(time_)
        values.add(time_)
        Return values
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim values As HashMap = StdUtil.getInstance().createHashMap()
        values.put(UserData.f_USERNAME, Me.f_userName)
        values.put(UserData.f_PREFIXNAME, Me.f_prefixName)
        values.put(UserData.f_FIRSTNAME, Me.f_firstName)
        values.put(UserData.f_LASTNAME, Me.f_lastName)
        values.put(UserData.f_MIDDLENAME, Me.f_middleName)
        values.put(UserData.f_SUFFIXNAME, Me.f_suffixName)
        values.put(UserData.f_COMPANY, Me.f_company)
        values.put(UserData.f_POSITIONATCOMPANY, Me.f_positionAtCompany)
        values.put(UserData.f_MAINEMAIL, Me.f_mainEmail)
        values.put(UserData.f_SECONDARYEMAIL, Me.f_secondaryEmail)
        values.put(UserData.f_HOMEPHONE, Me.f_homePhone)
        values.put(UserData.f_CELLPHONE, Me.f_cellPhone)
        values.put(UserData.f_WORKPHONE, Me.f_workPhone)
        values.put(UserData.f_OTHERCONTACT, Me.f_otherContact)
        values.put(UserData.f_ELECTRONICDEVICE, Me.f_electronicDevice)
        values.put(UserData.f_FAX, Me.f_fax)
        If Me.getRole() IsNot Nothing Then
            values.put(JString.toString(UserRoleData.f_NAME), JR.toString(Me.getRole()))
        End If
        Dim userConfigurationDomDocumentMapping_ As UserConfigurationDomDocumentMapping = New UserConfigurationDomDocumentMapping(Me.getUserConfigurationInterface())
        values.put(UserData.f_CONFIGURATION, userConfigurationDomDocumentMapping_.toDomDocumentString())
        values.put(UserData.f_PERMISSIONS, Me.f_permissions)
        values.putAll(Me.f_password.toHashMap(Me.f_secret))
        values.put(EntryData.getInstance().f_ENABLE, Me.f_enable)
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time_ As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        values.put(EntryData.getInstance().f_LASTMODIFIED, time_)
        Return values
        End Function
    

        Public Overridable Overloads Function toPasswordHashMap() As HashMap
        Return Me.f_password.toHashMap(Me.f_secret)
        End Function
    

        Public Overridable Overloads Sub validateSession(ByVal weblisketSession As WeblisketSessionInterface)
        weblisketSession.setAuthenticated()
        weblisketSession.setRole(Me.getRole())
        weblisketSession.setUserName(Me.getUserName())
        End Sub
    

        Public Overridable Overloads Sub updateSession(ByVal weblisketSession As WeblisketSessionInterface)
        End Sub
    

        Public Overridable Overloads Function isSessionValid() As Object
        Return True
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(Me.f_userName)
        End Function
    

        Public Overridable Overloads Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getUserConfigurationInterface() As UserConfigurationInterface
        Return Me.f_userConfigurationInterface
        End Function
    

        Public Overridable Overloads Sub setUserConfigurationInterface(ByVal userConfigurationInterface_ As UserConfigurationInterface)
        Me.f_userConfigurationInterface = userConfigurationInterface_
        End Sub

        Private Sub jimpl_UserInterface_setUserName_1(ByVal jp0 As String) Implements UserInterface.setUserName
            Me.setUserName(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setPrefixName_2(ByVal jp0 As String) Implements UserInterface.setPrefixName
            Me.setPrefixName(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setFirstName_3(ByVal jp0 As String) Implements UserInterface.setFirstName
            Me.setFirstName(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setLastName_4(ByVal jp0 As String) Implements UserInterface.setLastName
            Me.setLastName(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setMiddleName_5(ByVal jp0 As String) Implements UserInterface.setMiddleName
            Me.setMiddleName(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setSuffixName_6(ByVal jp0 As String) Implements UserInterface.setSuffixName
            Me.setSuffixName(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setCompany_7(ByVal jp0 As String) Implements UserInterface.setCompany
            Me.setCompany(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setPositionAtCompany_8(ByVal jp0 As String) Implements UserInterface.setPositionAtCompany
            Me.setPositionAtCompany(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setMainEmail_9(ByVal jp0 As String) Implements UserInterface.setMainEmail
            Me.setMainEmail(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setSecondaryEmail_10(ByVal jp0 As String) Implements UserInterface.setSecondaryEmail
            Me.setSecondaryEmail(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setHomePhone_11(ByVal jp0 As String) Implements UserInterface.setHomePhone
            Me.setHomePhone(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setCellPhone_12(ByVal jp0 As String) Implements UserInterface.setCellPhone
            Me.setCellPhone(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setWorkPhone_13(ByVal jp0 As String) Implements UserInterface.setWorkPhone
            Me.setWorkPhone(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setOtherContact_14(ByVal jp0 As String) Implements UserInterface.setOtherContact
            Me.setOtherContact(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setElectronicContact_15(ByVal jp0 As String) Implements UserInterface.setElectronicContact
            Me.setElectronicContact(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setFax_16(ByVal jp0 As String) Implements UserInterface.setFax
            Me.setFax(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setRole_17(ByVal jp0 As UserRole) Implements UserInterface.setRole
            Me.setRole(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setEncryption_18(ByVal jp0 As String) Implements UserInterface.setEncryption
            Me.setEncryption(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setSecret_19(ByVal jp0 As String) Implements UserInterface.setSecret
            Me.setSecret(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setPassword_20(ByVal jp0 As String) Implements UserInterface.setPassword
            Me.setPassword(jp0)
        End Sub

        Private Sub jimpl_UserInterface_setPermissions_21(ByVal jp0 As String) Implements UserInterface.setPermissions
            Me.setPermissions(jp0)
        End Sub

        Private Sub jimpl_UserInterface_enable_22() Implements UserInterface.enable
            Me.enable()
        End Sub

        Private Sub jimpl_UserInterface_setEnable_23(ByVal jp0 As String) Implements UserInterface.setEnable
            Me.setEnable(jp0)
        End Sub

        Private Function jimpl_UserInterface_getUserName_24() As String Implements UserInterface.getUserName
            Return Me.getUserName()
        End Function

        Private Function jimpl_UserInterface_getPrefixName_25() As String Implements UserInterface.getPrefixName
            Return Me.getPrefixName()
        End Function

        Private Function jimpl_UserInterface_getFirstName_26() As String Implements UserInterface.getFirstName
            Return Me.getFirstName()
        End Function

        Private Function jimpl_UserInterface_getLastName_27() As String Implements UserInterface.getLastName
            Return Me.getLastName()
        End Function

        Private Function jimpl_UserInterface_getMiddleName_28() As String Implements UserInterface.getMiddleName
            Return Me.getMiddleName()
        End Function

        Private Function jimpl_UserInterface_getSuffixName_29() As String Implements UserInterface.getSuffixName
            Return Me.getSuffixName()
        End Function

        Private Function jimpl_UserInterface_getCompany_30() As String Implements UserInterface.getCompany
            Return Me.getCompany()
        End Function

        Private Function jimpl_UserInterface_getPositionAtCompany_31() As String Implements UserInterface.getPositionAtCompany
            Return Me.getPositionAtCompany()
        End Function

        Private Function jimpl_UserInterface_getMainEmail_32() As String Implements UserInterface.getMainEmail
            Return Me.getMainEmail()
        End Function

        Private Function jimpl_UserInterface_getSecondaryEmail_33() As String Implements UserInterface.getSecondaryEmail
            Return Me.getSecondaryEmail()
        End Function

        Private Function jimpl_UserInterface_getHomePhone_34() As String Implements UserInterface.getHomePhone
            Return Me.getHomePhone()
        End Function

        Private Function jimpl_UserInterface_getCellPhone_35() As String Implements UserInterface.getCellPhone
            Return Me.getCellPhone()
        End Function

        Private Function jimpl_UserInterface_getWorkPhone_36() As String Implements UserInterface.getWorkPhone
            Return Me.getWorkPhone()
        End Function

        Private Function jimpl_UserInterface_getOtherContact_37() As String Implements UserInterface.getOtherContact
            Return Me.getOtherContact()
        End Function

        Private Function jimpl_UserInterface_getElectronicContact_38() As String Implements UserInterface.getElectronicContact
            Return Me.getElectronicContact()
        End Function

        Private Function jimpl_UserInterface_getFax_39() As String Implements UserInterface.getFax
            Return Me.getFax()
        End Function

        Private Function jimpl_UserInterface_getRole_40() As UserRole Implements UserInterface.getRole
            Return Me.getRole()
        End Function

        Private Function jimpl_UserInterface_getEncryption_41() As String Implements UserInterface.getEncryption
            Return Me.getEncryption()
        End Function

        Private Function jimpl_UserInterface_getSecret_42() As String Implements UserInterface.getSecret
            Return Me.getSecret()
        End Function

        Private Function jimpl_UserInterface_getPassword_43() As String Implements UserInterface.getPassword
            Return Me.getPassword()
        End Function

        Private Function jimpl_UserInterface_getPermissions_44() As String Implements UserInterface.getPermissions
            Return Me.getPermissions()
        End Function

        Private Function jimpl_UserInterface_getUserConfigurationInterface_45() As UserConfigurationInterface Implements UserInterface.getUserConfigurationInterface
            Return Me.getUserConfigurationInterface()
        End Function

        Private Sub jimpl_UserInterface_setUserConfigurationInterface_46(ByVal jp0 As UserConfigurationInterface) Implements UserInterface.setUserConfigurationInterface
            Me.setUserConfigurationInterface(jp0)
        End Sub

        Private Function jimpl_UserInterface_toPasswordHashMap_47() As HashMap Implements UserInterface.toPasswordHashMap
            Return Me.toPasswordHashMap()
        End Function

        Private Sub jimpl_UserInterface_validateSession_48(ByVal jp0 As WeblisketSessionInterface) Implements UserInterface.validateSession
            Me.validateSession(jp0)
        End Sub

        Private Sub jimpl_UserInterface_updateSession_49(ByVal jp0 As WeblisketSessionInterface) Implements UserInterface.updateSession
            Me.updateSession(jp0)
        End Sub

        Private Function jimpl_UserInterface_isSessionValid_50() As Object Implements UserInterface.isSessionValid
            Return Me.isSessionValid()
        End Function

        Private Function jimpl_TableMappingInterface_getKey_1() As Object Implements TableMappingInterface.getKey
            Return Me.getKey()
        End Function

        Private Function jimpl_TableMappingInterface_toVector_2() As BasicArrayList Implements TableMappingInterface.toVector
            Return Me.toVector()
        End Function

        Private Function jimpl_TableMappingInterface_toHashMap_3() As HashMap Implements TableMappingInterface.toHashMap
            Return Me.toHashMap()
        End Function

        Private Function jimpl_ValidationInterface_isValid_1() As Object Implements ValidationInterface.isValid
            Return Me.isValid()
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoNode_2(ByVal jp0 As Document) As Node Implements ValidationInterface.toValidationInfoNode
            Return Me.toValidationInfoNode(jp0)
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoDoc_3() As Document Implements ValidationInterface.toValidationInfoDoc
            Return Me.toValidationInfoDoc()
        End Function

        Private Function jimpl_ValidationInterface_validationInfo_4() As String Implements ValidationInterface.validationInfo
            Return Me.validationInfo()
        End Function
    End Class

End Namespace

