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

    Public Class DownloadableItemValidation
        Inherits Validation
        Public f_logUtil As LogUtil
        Public f_downloadableItem As DownloadableItem

        Private Sub jfields_DownloadableItemValidation()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal downloadableItem_ As DownloadableItem)
            Me.jfields_DownloadableItemValidation()
        Me.f_downloadableItem = downloadableItem_
        End Sub
    

        Public Overloads Overrides Function isValid() As Object
        Try
            If ((Me.f_downloadableItem.getId() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getId()) < 1)) OrElse (JString.length(Me.f_downloadableItem.getId()) > AbSqlData.f_MAXNUM) Then
                Return False
            End If
            If (Me.f_downloadableItem.getId() IsNot Nothing) AndAlso (Not (StringValidationUtil.getInstance().isNumber(Me.f_downloadableItem.getId()))) Then
                Return False
            End If
            If ((Me.f_downloadableItem.getSystem() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getSystem()) < 1)) OrElse (JString.length(Me.f_downloadableItem.getSystem()) > AbSqlData.f_MAXSTRING) Then
                Return False
            End If
            If ((Me.f_downloadableItem.getPlatform() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getPlatform()) < 1)) OrElse (JString.length(Me.f_downloadableItem.getPlatform()) > AbSqlData.f_MAXSTRING) Then
                Return False
            End If
            If ((Me.f_downloadableItem.getSpecialName() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getSpecialName()) < 0)) OrElse (JString.length(Me.f_downloadableItem.getSpecialName()) > AbSqlData.f_MAXSTRING) Then
                Return False
            End If
            If ((Me.f_downloadableItem.getVersion() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getVersion()) < 1)) OrElse (JString.length(Me.f_downloadableItem.getVersion()) > AbSqlData.f_MAXSTRING) Then
                Return False
            End If
            If ((Me.f_downloadableItem.getChanges() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getChanges()) < 1)) OrElse (JString.length(Me.f_downloadableItem.getChanges()) > AbSqlData.f_MAXBLOB) Then
                Return False
            End If
            If Me.f_downloadableItem.getSize() Is Nothing Then
                Return False
            Else
                Dim size As String = JR.toString(Me.f_downloadableItem.getSize())
                If (JString.length(size) < 1) OrElse (JString.length(size) > AbSqlData.f_MAXNUM) Then
                    Return False
                End If
            End If
            If Me.f_downloadableItem.getValidTime() Is Nothing Then
                Return False
            Else
                Dim size As String = JR.toString(Me.f_downloadableItem.getValidTime())
                If (JString.length(size) < 1) OrElse (JString.length(size) > AbSqlData.f_MAXNUM) Then
                    Return False
                End If
            End If
            If Me.f_downloadableItem.getRetries() Is Nothing Then
                Return False
            Else
                Dim size As String = JString.toString(Me.f_downloadableItem.getRetries())
                If (JString.length(size) < 1) OrElse (JString.length(size) > AbSqlData.f_MAXNUM) Then
                    Return False
                End If
            End If
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to validate form", Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            If ((Me.f_downloadableItem.getId() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getId()) < 1)) OrElse (JString.length(Me.f_downloadableItem.getId()) > AbSqlData.f_MAXNUM) Then
                stringBuffer.append("Id is invalid. Must be number < ")
                stringBuffer.appendint(AbSqlData.f_MAXNUM)
                stringBuffer.append(" and > 0 digits.<br/>")
            End If
            If (Me.f_downloadableItem.getId() IsNot Nothing) AndAlso (Not (StringValidationUtil.getInstance().isNumber(Me.f_downloadableItem.getId()))) Then
                stringBuffer.append("Id is invalid. Must be > 0.<br/>")
            End If
            If ((Me.f_downloadableItem.getSystem() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getSystem()) < 1)) OrElse (JString.length(Me.f_downloadableItem.getSystem()) > AbSqlData.f_MAXSTRING) Then
                stringBuffer.append("System value is invalid. Must be < ")
                stringBuffer.appendint(AbSqlData.f_MAXSTRING)
                stringBuffer.append(" and > 0 characters long.<br/>")
            End If
            If ((Me.f_downloadableItem.getPlatform() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getPlatform()) < 1)) OrElse (JString.length(Me.f_downloadableItem.getPlatform()) > AbSqlData.f_MAXSTRING) Then
                stringBuffer.append("Platform value is invalid. Must be < ")
                stringBuffer.appendint(AbSqlData.f_MAXSTRING)
                stringBuffer.append(" and > 0 characters long.<br/>")
            End If
            If ((Me.f_downloadableItem.getSpecialName() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getSpecialName()) < 0)) OrElse (JString.length(Me.f_downloadableItem.getSpecialName()) > AbSqlData.f_MAXSTRING) Then
                stringBuffer.append("Special Name value is invalid. Must be < ")
                stringBuffer.appendint(AbSqlData.f_MAXSTRING)
                stringBuffer.append(" and > 0 characters long.<br/>")
            End If
            If ((Me.f_downloadableItem.getVersion() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getVersion()) < 1)) OrElse (JString.length(Me.f_downloadableItem.getVersion()) > AbSqlData.f_MAXSTRING) Then
                stringBuffer.append("Version value is invalid. Must be < ")
                stringBuffer.appendint(AbSqlData.f_MAXSTRING)
                stringBuffer.append(" and > 0 characters long.<br/>")
            End If
            If ((Me.f_downloadableItem.getChanges() Is Nothing) OrElse (JString.length(Me.f_downloadableItem.getChanges()) < 0)) OrElse (JString.length(Me.f_downloadableItem.getChanges()) > AbSqlData.f_MAXBLOB) Then
                stringBuffer.append("Changes value is invalid. Must be < ")
                stringBuffer.appendint(AbSqlData.f_MAXBLOB)
                stringBuffer.append(" and >= 0 characters long.<br/>")
            End If
            If Me.f_downloadableItem.getSize() Is Nothing Then
                stringBuffer.append("File Size is null")
            Else
                Dim size As String = JR.toString(Me.f_downloadableItem.getSize())
                If (JString.length(size) < 1) OrElse (JString.length(size) > AbSqlData.f_MAXNUM) Then
                    stringBuffer.append("File Size is invalid. Must be number < ")
                    stringBuffer.appendint(AbSqlData.f_MAXNUM)
                    stringBuffer.append(" and > 0 digits.<br/>")
                End If
            End If
            If Me.f_downloadableItem.getValidTime() Is Nothing Then
                stringBuffer.append("Valid Time is null")
            Else
                Dim size As String = JR.toString(Me.f_downloadableItem.getValidTime())
                If (JString.length(size) < 1) OrElse (JString.length(size) > AbSqlData.f_MAXNUM) Then
                    stringBuffer.append("Valid Time is invalid. Must be number < ")
                    stringBuffer.appendint(AbSqlData.f_MAXNUM)
                    stringBuffer.append(" and > 0 digits.<br/>")
                End If
            End If
            If Me.f_downloadableItem.getRetries() Is Nothing Then
                stringBuffer.append("Retries is null")
            Else
                Dim size As String = JString.toString(Me.f_downloadableItem.getRetries())
                If (JString.length(size) < 1) OrElse (JString.length(size) > AbSqlData.f_MAXNUM) Then
                    stringBuffer.append("Retries is invalid. Must be number < ")
                    stringBuffer.appendint(AbSqlData.f_MAXNUM)
                    stringBuffer.append(" and > 0 digits.<br/>")
                End If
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
    

        Public Overloads Overrides Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overloads Overrides Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    End Class

End Namespace

