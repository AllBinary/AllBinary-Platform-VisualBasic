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

    Public Class BasicTextEmailTag
        Inherits CustomTagSupport
        Public f_logUtil As LogUtil
        Public f_subject As String
        Public f_body As String

        Private Sub jfields_BasicTextEmailTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BasicTextEmailTag()
        End Sub
    

        Public Overridable Overloads Sub setSubject(ByVal value As String)
        Me.f_subject = value
        End Sub
    

        Public Overridable Overloads Sub setBody(ByVal value As String)
        Me.f_body = value
        End Sub
    

        Public Overridable Overloads Function send() As String
        Try
            Dim propertiesHashMap As HashMap = StdUtil.getInstance().createHashMap()
            propertiesHashMap.put("Subject", Me.f_subject)
            propertiesHashMap.put("Body", Me.f_body)
            Dim anyType As Object = New BasicTextEmailHelperFactory().getInstance(propertiesHashMap, Me.f_pageContext)
            Dim method_ As Method = JR.getClass(anyType).getMethod("send", Nothing)
            method_.invoke(anyType, Nothing)
            Return "Email Sent"
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to Send Email."
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "send()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function doStartTag() As Integer
        Try
            Me.f_pageContext.getOut().print(Me.send())
            Return BasicTextEmailTag.f_SKIP_BODY
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return BasicTextEmailTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

