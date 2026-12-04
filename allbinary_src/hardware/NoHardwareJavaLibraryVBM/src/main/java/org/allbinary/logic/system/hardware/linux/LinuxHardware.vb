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

    Public Class LinuxHardware
        Implements HardwareInterface
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getMultimedia(ByVal index As Integer) As MediaInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getBridge(ByVal index As Integer) As BridgeInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCpu(ByVal index As Integer) As CpuInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getEthernet(ByVal index As Integer) As EthernetInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getFireWire(ByVal index As Integer) As FireWireInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getHardDriveController(ByVal index As Integer) As HardDriveControllerInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getHardDrive(ByVal index As Integer) As HardDriveInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getMachineAccessControlAddress(ByVal index As Integer) As MachineAccessControlAddressInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getMonitor(ByVal index As Integer) As MonitorInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getUsb(ByVal index As Integer) As UsbInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getVideo(ByVal index As Integer) As VideoInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getComponent(ByVal index As Integer) As HardwareComponentInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overrides Function ToString() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function compareTo(ByVal hardwareInterface_ As HardwareInterface) As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function difference(ByVal hardwareInterface_ As HardwareInterface) As ABHashtable
        Return StdUtil.getInstance().f_NULL_TABLE
        End Function
    

        Public Overridable Overloads Function isNextHardware(ByVal nextLine As String) As Boolean
        Return False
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

