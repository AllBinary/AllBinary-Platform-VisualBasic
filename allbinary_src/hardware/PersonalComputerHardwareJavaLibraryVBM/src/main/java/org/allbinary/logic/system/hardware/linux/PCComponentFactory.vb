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

    Public Class PCComponentFactory
        Public f_logUtil As LogUtil
        Public f_componentFactory As ComponentFactory
        Public Shared f_instance As PCComponentFactory

        Shared Sub New()
            PCComponentFactory.f_instance = New PCComponentFactory()
        End Sub

        Private Sub jfields_PCComponentFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_componentFactory = ComponentFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As PCComponentFactory
        Return PCComponentFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_PCComponentFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal component_ As String, ByVal componentData As String) As HardwareComponentInterface
        Try
            If component_ IsNot Nothing Then
                If JString.compareTo(component_, JR.toString(Me.f_componentFactory.f_ETHERNET)) = 0 Then
                    Return CType(New Ethernet(componentData), HardwareComponentInterface)
                ElseIf JString.compareTo(component_, JR.toString(Me.f_componentFactory.f_BRIDGE)) = 0 Then
                    Return CType(New Bridge(componentData), HardwareComponentInterface)
                ElseIf JString.compareTo(component_, JR.toString(Me.f_componentFactory.f_IDE)) = 0 Then
                    Return CType(New HardDriveController(componentData), HardwareComponentInterface)
                ElseIf JString.compareTo(component_, JR.toString(Me.f_componentFactory.f_MULTIMEDIA)) = 0 Then
                    Return CType(New Media(componentData), HardwareComponentInterface)
                ElseIf JString.compareTo(component_, JR.toString(Me.f_componentFactory.f_SCSI)) = 0 Then
                    Return CType(New HardDriveController(componentData), HardwareComponentInterface)
                ElseIf JString.compareTo(component_, JR.toString(Me.f_componentFactory.f_USB)) = 0 Then
                    Return CType(New Usb(componentData), HardwareComponentInterface)
                ElseIf JString.compareTo(component_, JR.toString(Me.f_componentFactory.f_VGA)) = 0 Then
                    Return CType(New Video(componentData), HardwareComponentInterface)
                ElseIf JString.compareTo(component_, JR.toString(Me.f_componentFactory.f_PCI)) = 0 Then
                    Return CType(New PCI(componentData), HardwareComponentInterface)
                End If
            End If
            Return CType(New Unknown(componentData), HardwareComponentInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_FACTORYERROR) Then
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Return New Unknown(commonStrings_.f_EXCEPTION)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getComponentType(ByVal component_ As String) As String
        If JString.indexOf(component_, JR.toString(Me.f_componentFactory.f_ETHERNET)) >= 0 Then
            Return JR.toString(Me.f_componentFactory.f_ETHERNET)
        ElseIf JString.indexOf(component_, JR.toString(Me.f_componentFactory.f_BRIDGE)) >= 0 Then
            Return JR.toString(Me.f_componentFactory.f_BRIDGE)
        ElseIf JString.indexOf(component_, JR.toString(Me.f_componentFactory.f_IDE)) >= 0 Then
            Return JR.toString(Me.f_componentFactory.f_IDE)
        ElseIf JString.indexOf(component_, JR.toString(Me.f_componentFactory.f_MULTIMEDIA)) >= 0 Then
            Return JR.toString(Me.f_componentFactory.f_MULTIMEDIA)
        ElseIf JString.indexOf(component_, JR.toString(Me.f_componentFactory.f_SCSI)) >= 0 Then
            Return JR.toString(Me.f_componentFactory.f_SCSI)
        ElseIf JString.indexOf(component_, JR.toString(Me.f_componentFactory.f_USB)) >= 0 Then
            Return JR.toString(Me.f_componentFactory.f_USB)
        ElseIf JString.indexOf(component_, JR.toString(Me.f_componentFactory.f_VGA)) >= 0 Then
            Return JR.toString(Me.f_componentFactory.f_VGA)
        ElseIf JString.compareTo(component_, JR.toString(Me.f_componentFactory.f_PCI)) = 0 Then
            Return JR.toString(Me.f_componentFactory.f_PCI)
        End If
        Return JR.toString(Me.f_componentFactory.f_UNKNOWN)
        End Function
    End Class

End Namespace

