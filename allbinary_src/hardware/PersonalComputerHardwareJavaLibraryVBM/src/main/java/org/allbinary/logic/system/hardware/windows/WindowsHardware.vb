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

    Public Class WindowsHardware
        Implements HardwareInterface
        Public f_componentInterfaceVector As BasicArrayList
        Public f_videoInterfaceVector As BasicArrayList
        Public f_hardDriveControllerInterfaceVector As BasicArrayList
        Public f_cpuInterfaceVector As BasicArrayList
        Public f_usbInterfaceVector As BasicArrayList
        Public f_ethernetInterfaceVector As BasicArrayList
        Public f_multimediaInterfaceVector As BasicArrayList
        Public f_fireWireInterfaceVector As BasicArrayList
        Public f_bridgeInterfaceVector As BasicArrayList
        Public f_hardDriveInterfaceVector As BasicArrayList
        Public f_macInterfaceVector As BasicArrayList
        Public f_monitorInterfaceVector As BasicArrayList
        Public f_NAME As String
        Public f_MINHARDWARE As Integer
        Public f_componentFactory As ComponentFactory

        Private Sub jfields_WindowsHardware()
            Me.f_NAME = "Windows Hardware Profile"
            Me.f_MINHARDWARE = 0
            Me.f_componentFactory = ComponentFactory.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_WindowsHardware()
        Try
            Me.f_componentInterfaceVector = New BasicArrayListD()
            Me.f_videoInterfaceVector = New BasicArrayListD()
            Me.f_hardDriveControllerInterfaceVector = New BasicArrayListD()
            Me.f_cpuInterfaceVector = New BasicArrayListD()
            Me.f_usbInterfaceVector = New BasicArrayListD()
            Me.f_ethernetInterfaceVector = New BasicArrayListD()
            Me.f_multimediaInterfaceVector = New BasicArrayListD()
            Me.f_fireWireInterfaceVector = New BasicArrayListD()
            Me.f_bridgeInterfaceVector = New BasicArrayListD()
            Me.f_hardDriveInterfaceVector = New BasicArrayListD()
            Me.f_macInterfaceVector = New BasicArrayListD()
            Me.f_monitorInterfaceVector = New BasicArrayListD()
            If Me.f_componentInterfaceVector.size() < Me.f_MINHARDWARE Then
            Throw JR.toThrow(New JException("Not Enough Data For A Valid License On Windows"))
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function getComponentType(ByVal component_ As String) As String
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
        Else
        Return Nothing
        End If
        End Function
    

        Public Overridable Overloads Function getMultimedia(ByVal index As Integer) As MediaInterface
        Return CType(Me.f_multimediaInterfaceVector.[get](index), MediaInterface)
        End Function
    

        Public Overridable Overloads Function getBridge(ByVal index As Integer) As BridgeInterface
        Return CType(Me.f_bridgeInterfaceVector.[get](index), BridgeInterface)
        End Function
    

        Public Overridable Overloads Function getCpu(ByVal index As Integer) As CpuInterface
        Return CType(Me.f_cpuInterfaceVector.[get](index), CpuInterface)
        End Function
    

        Public Overridable Overloads Function getEthernet(ByVal index As Integer) As EthernetInterface
        Return CType(Me.f_ethernetInterfaceVector.[get](index), EthernetInterface)
        End Function
    

        Public Overridable Overloads Function getFireWire(ByVal index As Integer) As FireWireInterface
        Return CType(Me.f_fireWireInterfaceVector.[get](index), FireWireInterface)
        End Function
    

        Public Overridable Overloads Function getHardDriveController(ByVal index As Integer) As HardDriveControllerInterface
        Return CType(Me.f_hardDriveControllerInterfaceVector.[get](index), HardDriveControllerInterface)
        End Function
    

        Public Overridable Overloads Function getHardDrive(ByVal index As Integer) As HardDriveInterface
        Return CType(Me.f_hardDriveInterfaceVector.[get](index), HardDriveInterface)
        End Function
    

        Public Overridable Overloads Function getMachineAccessControlAddress(ByVal index As Integer) As MachineAccessControlAddressInterface
        Return CType(Me.f_macInterfaceVector.[get](index), MachineAccessControlAddressInterface)
        End Function
    

        Public Overridable Overloads Function getMonitor(ByVal index As Integer) As MonitorInterface
        Return CType(Me.f_monitorInterfaceVector.[get](index), MonitorInterface)
        End Function
    

        Public Overridable Overloads Function getUsb(ByVal index As Integer) As UsbInterface
        Return CType(Me.f_usbInterfaceVector.[get](index), UsbInterface)
        End Function
    

        Public Overridable Overloads Function getVideo(ByVal index As Integer) As VideoInterface
        Return CType(Me.f_videoInterfaceVector.[get](index), VideoInterface)
        End Function
    

        Public Overridable Overloads Function getComponent(ByVal index As Integer) As HardwareComponentInterface
        Return CType(Me.f_componentInterfaceVector.[get](index), HardwareComponentInterface)
        End Function
    

        Public Overrides Function ToString() As String
        Dim hardwareBuffer As StringMaker = New StringMaker()
        Dim size As Integer = Me.f_componentInterfaceVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim componentInterface As HardwareComponentInterface = CType(Me.f_componentInterfaceVector.[get](index), HardwareComponentInterface)
            hardwareBuffer.append(JR.toString(componentInterface))
            hardwareBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return JR.toString(hardwareBuffer)
        End Function
    

        Public Overridable Overloads Function compareTo(ByVal hardwareInterface_ As HardwareInterface) As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function difference(ByVal hardwareInterface_ As HardwareInterface) As ABHashtable
        Return StdUtil.getInstance().f_NULL_TABLE
        End Function

        Private Function jimpl_HardwareInterface_getComponent_1(ByVal jp0 As Integer) As HardwareComponentInterface Implements HardwareInterface.getComponent
            Return Me.getComponent(jp0)
        End Function

        Private Function jimpl_HardwareInterface_compareTo_2(ByVal jp0 As HardwareInterface) As Boolean Implements HardwareInterface.compareTo
            Return Me.compareTo(jp0)
        End Function

        Private Function jimpl_HardwareInterface_difference_3(ByVal jp0 As HardwareInterface) As ABHashtable Implements HardwareInterface.difference
            Return Me.difference(jp0)
        End Function
    End Class

End Namespace

