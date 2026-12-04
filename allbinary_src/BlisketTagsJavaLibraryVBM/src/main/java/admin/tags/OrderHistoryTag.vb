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

    Public Class OrderHistoryTag
        Inherits TableTag
        Public f_logUtil As LogUtil
        Public f_status As String

        Private Sub jfields_OrderHistoryTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_OrderHistoryTag()
        Me.setTagHelperFactory(New OrderHistoryHelperFactory())
        Me.setTagRequestHelperFactory(New OrderHistoryRequestHelperFactory())
        End Sub
    

        Public Overridable Overloads Sub setStatus(ByVal value As String)
        Me.f_status = value
        End Sub
    

        Public Overloads Function setOrderStatus() As String
        Try
            Dim request As HttpServletRequest = CType(Me.f_pageContext.getRequest(), HttpServletRequest)
            Dim anyType As Object = New OrderHistoryRequestHelperFactory().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            If Me.f_status Is Nothing Then
                Dim helperClass As String = JR.getClass(anyType)
                Dim method_ As Method = helperClass.getMethod("setOrderStatus", Nothing)
                Dim result As String = CType(method_.invoke(anyType, Nothing), String)
                Return result
            Else
                Dim helperClass As String = JR.getClass(anyType)
                Dim methodParams As String() = New String() {JR.getClass(Me.f_status)}
                Dim method_ As Method = helperClass.getMethod("setOrderStatus", methodParams)
                Dim methodArgs As Object() = New Object() {Me.f_status}
                Dim result As String = CType(method_.invoke(anyType, methodArgs), String)
                Return result
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to set Order Status"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setOrderStatus()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If Me.isEnabled() Then
                If Me.getCommand() IsNot Nothing Then
                    Me.getPropertiesHashMap().put(OrderHistoryData.f_STATUS, Me.f_status)
                    If JString.compareTo(Me.getCommand(), OrderHistoryData.f_SETSTATUS) = 0 Then
                        Me.setOrderStatus()
                    Else
                        Return MyBase.doStartTag()
                    End If
                End If
            End If
            Return OrderHistoryTag.f_SKIP_BODY
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return OrderHistoryTag.f_SKIP_BODY
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return OrderHistoryTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

