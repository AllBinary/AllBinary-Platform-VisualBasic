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

    Public Class DbWorkFlowFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As DbWorkFlowFactory

        Shared Sub New()
            DbWorkFlowFactory.f_instance = New DbWorkFlowFactory()
        End Sub

        Private Sub jfields_DbWorkFlowFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As DbWorkFlowFactory
        Return DbWorkFlowFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_DbWorkFlowFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal hashMap As HashMap) As WorkFlowInterface
        Try
            Dim className As String = CType(hashMap.[get](DynamicObjectData.f_NAME), String)
            Dim params As Object() = New Object((1) - 1) {}
            Dim classes As String() = New String((1) - 1) {}
            classes(0) = JR.getClass(hashMap)
            params(0) = CObj(hashMap)
            Dim anyType As Object = AbeFactory.getInstance().getInstance(abeClientInformation, className, classes, params)
            Return CType(New WorkFlowWrapper(anyType), WorkFlowInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "getInstance(HashMap)", e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "getInstance(HashMap)", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

