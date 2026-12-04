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

    Public Class PaymentProcessTag
        Inherits StoreValidationTransformTag
        Public f_logUtil As LogUtil

        Private Sub jfields_PaymentProcessTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_PaymentProcessTag()
        End Sub
    

        Public Overridable Overloads Function process() As String
        Try
            Dim anyType As Object = New PaymentProcessHelperFactory().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim helperClass As String = JR.getClass(anyType)
            Dim method_ As Method = helperClass.getMethod(Me.f_commonStrings.f_PROCESS, Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LICENSINGERROR) Then
                Me.f_logUtil.put("LicensingException", Me, Me.f_commonStrings.f_PROCESS, e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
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
            If ((JString.compareTo(Me.getCommand(), GLOBALS2.f_AUTHORIZEORDEREVALBODYONERROR) = 0) OrElse (JString.compareTo(Me.getCommand(), GLOBALS2.f_AUTHORIZEORDERANDEVALBODY) = 0)) OrElse (JString.compareTo(Me.getCommand(), GLOBALS2.f_AUTHORIZEFORMEVALBODYONERROR) = 0) Then
                Me.f_pageContext.getOut().print(JR.str(Me.process()) & "<br />")
                If JString.compareTo(Me.getCommand(), GLOBALS2.f_AUTHORIZEORDEREVALBODYONERROR) = 0 Then
                Return Me.f_SKIP_BODY
                Else
                Return Me.f_EVAL_BODY_INCLUDE
                End If
            Else
                Throw JR.toThrow(New JException("No Such Payment Processing Command"))
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return PaymentProcessTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

