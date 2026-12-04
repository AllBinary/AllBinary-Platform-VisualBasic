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

    Public Class UserName
        Public f_logUtil As LogUtil
        Public f_userName As String
        Public Shared f_instance As UserName

        Shared Sub New()
            UserName.f_instance = New UserName()
        End Sub

        Private Sub jfields_UserName()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As UserName
        Return UserName.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_UserName()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_UserName()
        Me.f_userName = CType(hashMap.[get](UserData.f_USERNAME), String)
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Try
            Return Me.isValid(Me.f_userName)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to validate form", Me, "isUserNameValid()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function [get]() As String
        Return Me.f_userName
        End Function
    

        Public Overridable Overloads Function isValid(ByVal aUserName As String) As Object
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            Dim booleanFactory_ As BooleanFactory = BooleanFactory.getInstance()
            Dim valid As Object = booleanFactory_.f_TRUE
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VALIDATION) Then
                Me.f_logUtil.putF("UserName: " & JR.str(aUserName), Me, commonStrings_.f_IS_VALID)
            End If
            If Not (StringValidationUtil.getInstance().isValidRequired(aUserName, 5, UserData.f_MAXLEN)) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VALIDATION) Then
                    Me.f_logUtil.putF("UserName is invalid", Me, commonStrings_.f_IS_VALID)
                End If
                valid = booleanFactory_.f_FALSE
            End If
            Return valid
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to validate form", Me, commonStrings_.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function getValidationInfo(ByVal aUserName As String) As String
        If Not (StringValidationUtil.getInstance().isValidRequired(aUserName, 5, UserData.f_MAXLEN)) Then
            Return "Please enter a User Name with more than 5 characters.<br/>"
        End If
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    End Class

End Namespace

