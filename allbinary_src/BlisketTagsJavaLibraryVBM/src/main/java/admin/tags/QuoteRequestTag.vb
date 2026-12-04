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

    Public Class QuoteRequestTag
        Inherits TableTag
        Public f_logUtil As LogUtil
        Public f_storeName As String

        Private Sub jfields_QuoteRequestTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_QuoteRequestTag()
        Me.setTagHelperFactory(New QuoteHelperFactory())
        Me.setTagRequestHelperFactory(New QuoteRequestHelperFactory())
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal storeName As String)
        Me.f_storeName = storeName
        End Sub
    

        Public Overloads Function email() As String
        Try
            Dim anyType As Object = New QuoteHelperFactory().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim helperClass As String = JR.getClass(anyType)
            Dim method_ As Method = helperClass.getMethod("email", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to send QuoteRequest emails"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "sendEmail()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If Me.getCommand() IsNot Nothing Then
                Me.getPropertiesHashMap().put(StoreFrontData.getInstance().f_NAME, Me.f_storeName)
                If JString.compareTo(Me.getCommand(), "EMAIL") = 0 Then
                    Me.email()
                    Return Me.f_EVAL_BODY_INCLUDE
                Else
                    Return MyBase.doStartTag()
                End If
            End If
            Return QuoteRequestTag.f_SKIP_BODY
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return QuoteRequestTag.f_SKIP_BODY
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return QuoteRequestTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

