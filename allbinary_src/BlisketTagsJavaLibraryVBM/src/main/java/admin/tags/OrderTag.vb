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

    Public Class OrderTag
        Inherits CustomTagSupport
        Public f_logUtil As LogUtil
        Public f_command As String
        Public f_storeName As String
        Public f_propertiesHashMap As HashMap

        Private Sub jfields_OrderTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_OrderTag()
        End Sub
    

        Public Overridable Overloads Sub setCommand(ByVal command As String)
        Me.f_command = command
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal value As String)
        Me.f_storeName = value
        End Sub
    

        Public Overloads Function process() As String
        Try
            Dim anyType As Object = New OrderHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim helperClass As String = JR.getClass(anyType)
            Dim method_ As Method = helperClass.getMethod(Me.f_commonStrings.f_PROCESS, Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to Process Order: "
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_PROCESS, e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function setPaymentGateway() As Object
        Try
            Dim anyType As Object = New OrderHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("setPaymentGateway", Nothing)
            Dim result As Object = CObj(method_.invoke(anyType, Nothing))
            Return result
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            Throw JR.toThrow(e)
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to setPaymentGateway for Order"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setPaymentGateway()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function doStartTag() As Integer
        Try
            If Me.f_command IsNot Nothing Then
                Me.f_propertiesHashMap = StdUtil.getInstance().createHashMap()
                Me.f_propertiesHashMap.put(StoreFrontData.getInstance().f_NAME, Me.f_storeName)
                If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESS) = 0 Then
                    Me.process()
                ElseIf JString.compareTo(Me.f_command, JR.toString(PaymentGatewayData.f_NAME)) = 0 Then
                    If JR.same(Me.setPaymentGateway(), True) Then
                        Return TagSupport.f_EVAL_BODY_INCLUDE
                    End If
                End If
            End If
            Return TagSupport.f_SKIP_BODY
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is LicensingException Then
                Dim e As LicensingException = jt3
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return OrderTag.f_SKIP_BODY
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return OrderTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

