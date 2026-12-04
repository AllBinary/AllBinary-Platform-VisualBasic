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

    Public Class Password
        Public f_logUtil As LogUtil
        Public f_password As String

        Private Sub jfields_Password()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal password_ As String)
            Me.jfields_Password()
        Me.f_password = password_
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal value As String)
        Me.f_password = value
        End Sub
    

        Public Overridable Overloads Function [get]() As String
        Return Me.f_password
        End Function
    

        Public Overridable Overloads Function isValid() As Object
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            Dim valid As Object = True
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VALIDATION) Then
                Me.f_logUtil.putF("Password: " & JR.str(Me.f_password), Me, commonStrings_.f_IS_VALID)
            End If
            If Not (StringValidationUtil.getInstance().isValidRequired(Me.f_password, 6, UserData.f_MAXLEN)) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VALIDATION) Then
                    Me.f_logUtil.putF("Password is invalid", Me, commonStrings_.f_IS_VALID)
                End If
                valid = False
            End If
            Return valid
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VALIDATIONERROR) Then
                Me.f_logUtil.put("Failed to validate form", "Password", commonStrings_.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getValidationInfo() As String
        If Not (StringValidationUtil.getInstance().isValidRequired(Me.f_password, 6, UserData.f_MAXLEN)) Then
            Return "Please enter a Password with more than 6 characters.<br />"
        End If
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Return stringUtil_.f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function toVector(ByVal secret As String) As BasicArrayList
        Me.f_password = StringUtil.getInstance().getNonNull(Me.f_password)
        Dim random_ As Integer = New Random().nextInt(SuperCrypt.f_KEYMAX)
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        vector_.add(JR.toString(JR.boxInteger(random_)))
        vector_.add(secret)
        vector_.add(New SuperCrypt(random_).encrypt(Me.f_password))
        Return vector_
        End Function
    

        Public Overridable Overloads Function toHashMap(ByVal secret As String) As HashMap
        Me.f_password = StringUtil.getInstance().getNonNull(Me.f_password)
        Dim values As HashMap = StdUtil.getInstance().createHashMap()
        Dim random_ As Integer = New Random().nextInt(SuperCrypt.f_KEYMAX)
        values.put(EntryData.getInstance().f_ENCRYPTION, JR.toString(JR.boxInteger(random_)))
        values.put(UserData.f_SECRET, secret)
        values.put(UserData.f_PASSWORD, New SuperCrypt(random_).encrypt(Me.f_password))
        Return values
        End Function
    End Class

End Namespace

