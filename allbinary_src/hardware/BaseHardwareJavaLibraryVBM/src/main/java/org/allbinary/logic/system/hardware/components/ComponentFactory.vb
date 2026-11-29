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

    Public Class ComponentFactory
        Public f_VGA As Component
        Public f_IDE As Component
        Public f_SCSI As Component
        Public f_BRIDGE As Component
        Public f_ETHERNET As Component
        Public f_USB As Component
        Public f_MULTIMEDIA As Component
        Public f_PCI As Component
        Public f_RAID As Component
        Public f_SMBUS As Component
        Public f_PIC As Component
        Public f_Class As Component
        Public f_UNKNOWN As Component
        Public Shared f_instance As ComponentFactory

        Shared Sub New()
            ComponentFactory.f_instance = New ComponentFactory()
        End Sub

        Public Sub New()
            Me.jfields_ComponentFactory()
        End Sub

        Private Sub jfields_ComponentFactory()
            Me.f_VGA = New Component("VGA")
            Me.f_IDE = New Component("IDE")
            Me.f_SCSI = New Component("SCSI")
            Me.f_BRIDGE = New Component("bridge")
            Me.f_ETHERNET = New Component("Ethernet")
            Me.f_USB = New Component("USB")
            Me.f_MULTIMEDIA = New Component("Multimedia")
            Me.f_PCI = New Component("PCI")
            Me.f_RAID = New Component("RAID")
            Me.f_SMBUS = New Component("SMBus")
            Me.f_PIC = New Component("PIC")
            Me.f_Class = New Component("Class")
            Me.f_UNKNOWN = New Component(CommonStrings.getInstance().f_UNKNOWN)
        End Sub
    

        Public Shared Overloads Function getInstance() As ComponentFactory
        Return ComponentFactory.f_instance
        End Function
    End Class

End Namespace

