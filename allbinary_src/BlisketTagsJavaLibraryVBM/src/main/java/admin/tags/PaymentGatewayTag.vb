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

    Public Class PaymentGatewayTag
        Inherits TableTag
        Public f_logUtil As LogUtil

        Private Sub jfields_PaymentGatewayTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_PaymentGatewayTag()
        Me.setTagHelperFactory(New PaymentGatewayHelperFactory())
        Me.setTagRequestHelperFactory(New PaymentGatewayHelperFactory())
        End Sub
    

        Public Overridable Overloads Function process() As String
        Try
            Dim anyType As Object = New PaymentGatewayHelperFactory().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim helperClass As String = JR.getClass(anyType)
            Dim method_ As Method = helperClass.getMethod(Me.f_commonStrings.f_PROCESS, Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Me.f_logUtil.put("LicensingException", Me, Me.f_commonStrings.f_PROCESS, e)
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_PROCESS, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If Me.isEnabled() Then
                If ((JString.compareTo(Me.getCommand(), GLOBALS2.f_AUTHORIZEORDEREVALBODYONERROR) = 0) OrElse (JString.compareTo(Me.getCommand(), GLOBALS2.f_AUTHORIZEORDERANDEVALBODY) = 0)) OrElse (JString.compareTo(Me.getCommand(), GLOBALS2.f_AUTHORIZEFORMEVALBODYONERROR) = 0) Then
                    Dim output As String = Me.process()
                    If True Then
                        Me.f_pageContext.getOut().print(JR.str(output) & "<br />")
                    End If
                    If JString.compareTo(Me.getCommand(), GLOBALS2.f_AUTHORIZEORDEREVALBODYONERROR) = 0 Then
                        Return Me.f_SKIP_BODY
                    Else
                        Return Me.f_EVAL_BODY_INCLUDE
                    End If
                Else
                    Return MyBase.doStartTag()
                End If
            End If
            Return PaymentGatewayTag.f_SKIP_BODY
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return PaymentGatewayTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

