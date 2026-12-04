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

    Public Class XmlValidationTransformTag
        Inherits TransformTag
        Public f_logUtil As LogUtil

        Private Sub jfields_XmlValidationTransformTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_XmlValidationTransformTag()
        End Sub
    

        Public Overloads Function isValid() As Boolean
        Try
            Dim helperClass As String = JR.getClass(Me.getHelper())
            Dim method_ As Method = helperClass.getMethod(Me.f_commonStrings.f_IS_VALID, Nothing)
            Dim result As Object = CObj(method_.invoke(Me.getHelper(), Nothing))
            Return JR.booleanValue(result)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            Me.setHelper()
            If Me.isValid() Then
                MyBase.doStartTag()
                Return Me.f_EVAL_BODY_INCLUDE
            Else
                MyBase.doStartTag()
                Return Me.f_SKIP_BODY
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return XmlValidationTransformTag.f_SKIP_BODY
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return XmlValidationTransformTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

