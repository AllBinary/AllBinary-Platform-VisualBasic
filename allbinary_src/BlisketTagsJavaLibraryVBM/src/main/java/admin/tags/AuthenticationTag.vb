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

    Public Class AuthenticationTag
        Inherits CustomTagSupport
        Public f_logUtil As LogUtil
        Public f_command As String
        Public f_userName As String
        Public f_password As String
        Public f_newPassword As String
        Public f_roles As BasicArrayList
        Public f_propertiesHashMap As HashMap

        Private Sub jfields_AuthenticationTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_AuthenticationTag()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Me.f_userName = stringUtil_.f_EMPTY_STRING
        Me.f_password = stringUtil_.f_EMPTY_STRING
        End Sub
    

        Public Overridable Overloads Sub setCommand(ByVal command As String)
        Me.f_command = command
        End Sub
    

        Public Overridable Overloads Sub setUserName(ByVal userName As String)
        Me.f_userName = userName
        End Sub
    

        Public Overridable Overloads Sub setPassword(ByVal value As String)
        Me.f_password = value
        End Sub
    

        Public Overridable Overloads Sub setNewPassword(ByVal value As String)
        Me.f_newPassword = value
        End Sub
    

        Public Overridable Overloads Sub setRoles(ByVal values As BasicArrayList)
        Me.f_roles = values
        End Sub
    

        Public Overloads Function changePassword() As Boolean
        Try
            Dim anyType As Object = New AuthenticationRequestHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("changePassword", Nothing)
            Dim result As Object = CObj(method_.invoke(anyType, Nothing))
            Return JR.booleanValue(result)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "changePassword()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function newPassword() As Boolean
        Try
            Dim anyType As Object = New AuthenticationRequestHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("newPassword", Nothing)
            Dim result As Object = CObj(method_.invoke(anyType, Nothing))
            Return JR.booleanValue(result)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            Throw JR.toThrow(e)
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "newPassword()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function invalidateSession() As Integer
        Try
            Dim anyType As Object = New AuthenticationHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("invalidateSession", Nothing)
            Dim resultInteger As Object = CObj(method_.invoke(anyType, Nothing))
            Return JR.intValue(resultInteger)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is LicensingException Then
                Dim e As LicensingException = jt3
            Throw JR.toThrow(e)
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "invalidateSession()", e)
            End If
            Return TagSupport.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function isSessionOld() As Boolean
        Try
            Dim anyType As Object = New AuthenticationHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim helperClass As String = JR.getClass(anyType)
            Dim method_ As Method = helperClass.getMethod("isSessionOld", Nothing)
            Dim resultBoolean As Object = CObj(method_.invoke(anyType, Nothing))
            Return JR.booleanValue(resultBoolean)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is LicensingException Then
                Dim e As LicensingException = jt4
            Throw JR.toThrow(e)
            ElseIf TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "isSessionOld()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function isRoleValid() As Boolean
        Try
            Dim anyType As Object = New AuthenticationRequestHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim methodParams As String() = New String() {JR.getClass(Me.f_userName), JR.getClass(Me.f_password), JR.getClass(Me.f_roles)}
            Dim method_ As Method = addressHelperClass.getMethod("isRoleValid", methodParams)
            Dim methodArgs As Object() = New Object() {Me.f_userName, Me.f_password, Me.f_roles}
            Dim resultBoolean As Object = CObj(method_.invoke(anyType, methodArgs))
            Return JR.booleanValue(resultBoolean)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is LicensingException Then
                Dim e As LicensingException = jt5
            Throw JR.toThrow(e)
            ElseIf TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "isRoleValid()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function validRole() As String
        Try
            Dim anyType As Object = New AuthenticationHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("validRole", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is LicensingException Then
                Dim e As LicensingException = jt6
            Throw JR.toThrow(e)
            ElseIf TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Dim [error] As String = "Failed to set valid role"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "validRole()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function invalidRole() As String
        Try
            Dim anyType As Object = New AuthenticationHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("invalidRole", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is LicensingException Then
                Dim e As LicensingException = jt7
            Throw JR.toThrow(e)
            ElseIf TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Dim [error] As String = "Failed to set role invalid"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "invalidRole()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function isAuthenticationSessionValid() As Boolean
        Try
            Dim anyType As Object = New AuthenticationHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim methodParams As String() = New String() {JR.getClass(Me.f_roles)}
            Dim method_ As Method = addressHelperClass.getMethod("isAuthenticationSessionValid", methodParams)
            Dim methodArgs As Object() = New Object() {Me.f_roles}
            Dim resultBoolean As Object = CObj(method_.invoke(anyType, methodArgs))
            Return JR.booleanValue(resultBoolean)
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is LicensingException Then
                Dim e As LicensingException = jt8
            Throw JR.toThrow(e)
            ElseIf TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "isAuthenticationSessionValid()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function processIfNewLogin() As Boolean
        Try
            Dim anyType As Object = New AuthenticationHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim helperClass As String = JR.getClass(anyType)
            Dim methodParams As String() = New String() {JR.getClass(Me.f_userName), JR.getClass(Me.f_password)}
            Dim method_ As Method = helperClass.getMethod("processIfNewLogin", methodParams)
            Dim methodArgs As Object() = New Object() {Me.f_userName, Me.f_password}
            Dim resultBoolean As Object = CObj(method_.invoke(anyType, methodArgs))
            Return JR.booleanValue(resultBoolean)
        Catch jex9 As System.Exception
            Dim jt9 As Object = JR.throwable(jex9)
            If TypeOf jt9 Is LicensingException Then
                Dim e As LicensingException = jt9
            Throw JR.toThrow(e)
            ElseIf TypeOf jt9 Is JException Then
                Dim e As JException = jt9
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "processIfNewLogin()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function processInvalidation() As Boolean
        Try
            Dim anyType As Object = New AuthenticationHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("processInvalidation", Nothing)
            Dim resultBoolean As Object = CObj(method_.invoke(anyType, Nothing))
            Return JR.booleanValue(resultBoolean)
        Catch jex10 As System.Exception
            Dim jt10 As Object = JR.throwable(jex10)
            If TypeOf jt10 Is LicensingException Then
                Dim e As LicensingException = jt10
            Throw JR.toThrow(e)
            ElseIf TypeOf jt10 Is JException Then
                Dim e As JException = jt10
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "isSetToInvalidate()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function doStartTag() As Integer
        Try
            Dim stringUtil_ As StringUtil = StringUtil.getInstance()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                Dim request As HttpServletRequest = CType(Me.f_pageContext.getRequest(), HttpServletRequest)
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append(" Request URI: ")
                stringBuffer.append(request.getRequestURI())
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_tagStrings.f_DO_START_TAG)
            End If
            If Me.f_command IsNot Nothing Then
                Me.f_propertiesHashMap = StdUtil.getInstance().createHashMap()
                If JString.compareTo(Me.f_command, GLOBALS2.f_NEWPASSWORD) = 0 Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                        Me.f_logUtil.putF("New Password", Me, Me.f_tagStrings.f_DO_START_TAG)
                    End If
                    If Not (Me.newPassword()) Then
                        Me.f_pageContext.getOut().print("New Password Request Failed.<p/>")
                        Return AuthenticationTag.f_EVAL_BODY_INCLUDE
                    Else
                        Me.f_pageContext.getOut().print("New Password Was Sent.<p/>")
                        Return AuthenticationTag.f_SKIP_BODY
                    End If
                ElseIf JString.compareTo(Me.f_command, GLOBALS2.f_CHANGEPASSWORD) = 0 Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                        Me.f_logUtil.putF("Change Password", Me, Me.f_tagStrings.f_DO_START_TAG)
                    End If
                    If Not (Me.changePassword()) Then
                        Me.f_pageContext.getOut().print("Password Change Attempt Failed.<p/>")
                        Return AuthenticationTag.f_EVAL_BODY_INCLUDE
                    Else
                        Me.f_pageContext.getOut().print("Password Changed Successfully.<p/>")
                        Return AuthenticationTag.f_SKIP_BODY
                    End If
                ElseIf JString.compareTo(Me.f_command, WeblisketSessionData.f_INVALIDATESESSION) = 0 Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                        Me.f_logUtil.putF("INVALIDATESESSION", Me, Me.f_tagStrings.f_DO_START_TAG)
                    End If
                    Return Me.invalidateSession()
                Else
                    If Me.isSessionOld() Then
                        If Me.processInvalidation() Then
                            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                                Me.f_logUtil.putF("Processing Invalidation", Me, Me.f_tagStrings.f_DO_START_TAG)
                            End If
                            Me.f_pageContext.getOut().print("Please login again.<p>")
                            If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                                Return TagSupport.f_SKIP_BODY
                            Else
                                Return TagSupport.f_EVAL_BODY_INCLUDE
                            End If
                        Else
                            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                                Me.f_logUtil.putF("Preparing session for invalidation", Me, Me.f_tagStrings.f_DO_START_TAG)
                            End If
                            If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                                Return TagSupport.f_SKIP_BODY
                            Else
                                Return TagSupport.f_EVAL_BODY_INCLUDE
                            End If
                        End If
                    End If
                    If ((((Me.f_userName Is Nothing) OrElse (JString.compareTo(Me.f_userName, stringUtil_.f_EMPTY_STRING) = 0)) AndAlso ((Me.f_password Is Nothing) OrElse (JString.compareTo(Me.f_password, stringUtil_.f_EMPTY_STRING) = 0))) AndAlso (Me.f_roles IsNot Nothing)) AndAlso Me.isAuthenticationSessionValid() Then
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                            Me.f_logUtil.putF("Authenticated session is valid", Me, Me.f_tagStrings.f_DO_START_TAG)
                        End If
                        If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                            Return TagSupport.f_EVAL_BODY_INCLUDE
                        Else
                            Return TagSupport.f_SKIP_BODY
                        End If
                    End If
                    If ((Me.f_userName IsNot Nothing) AndAlso (Me.f_password IsNot Nothing)) AndAlso Me.processIfNewLogin() Then
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                            Me.f_logUtil.putF("Processing new login.", Me, Me.f_tagStrings.f_DO_START_TAG)
                        End If
                        If Me.isRoleValid() Then
                            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                                Me.f_logUtil.putF("Role is valid - Processing new login", Me, Me.f_tagStrings.f_DO_START_TAG)
                            End If
                            Me.f_pageContext.getOut().print(Me.validRole())
                            If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                                Return AuthenticationTag.f_EVAL_BODY_INCLUDE
                            Else
                                Return AuthenticationTag.f_SKIP_BODY
                            End If
                        Else
                            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                                Me.f_logUtil.putF("Role is not valid - Processing new login", Me, Me.f_tagStrings.f_DO_START_TAG)
                            End If
                            Me.f_pageContext.getOut().print(Me.invalidRole())
                            If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                                Return AuthenticationTag.f_SKIP_BODY
                            Else
                                Return AuthenticationTag.f_EVAL_BODY_INCLUDE
                            End If
                        End If
                    Else
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                            Me.f_logUtil.putF("Invalid Login", Me, Me.f_tagStrings.f_DO_START_TAG)
                        End If
                        If (((Me.f_userName IsNot Nothing) AndAlso (JString.compareTo(Me.f_userName, stringUtil_.f_EMPTY_STRING) <> 0)) AndAlso (Me.f_password IsNot Nothing)) AndAlso (JString.compareTo(Me.f_password, stringUtil_.f_EMPTY_STRING) <> 0) Then
                            Me.f_pageContext.getOut().print("Sorry your username and/or password is invalid.<p/>")
                        End If
                    End If
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Major authentication error - userName: ").append(Me.f_userName).append(" Password: ").append(Me.f_password).append(" Command: ").append(Me.f_command)), Me, Me.f_tagStrings.f_DO_START_TAG)
                    End If
                    If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                        Return TagSupport.f_SKIP_BODY
                    Else
                        Return TagSupport.f_EVAL_BODY_INCLUDE
                    End If
                End If
            End If
            Return AuthenticationTag.f_SKIP_BODY
        Catch jex11 As System.Exception
            Dim jt11 As Object = JR.throwable(jex11)
            If TypeOf jt11 Is LicensingException Then
                Dim e As LicensingException = jt11
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return AuthenticationTag.f_SKIP_BODY
            ElseIf TypeOf jt11 Is JException Then
                Dim e As JException = jt11
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return AuthenticationTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

