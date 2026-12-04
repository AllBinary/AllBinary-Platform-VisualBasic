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

    Public Class NoHardware
        Implements HardwareInterface
        Public Shared f_instance As HardwareInterface

        Shared Sub New()
            NoHardware.f_instance = New NoHardware()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As HardwareInterface
        Return NoHardware.f_instance
        End Function
    

        Public Overridable Overloads Function getComponent(ByVal index As Integer) As HardwareComponentInterface
        Return NoHardwareComponent.getInstance()
        End Function
    

        Public Overrides Function ToString() As String
        Return "No Hardware"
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

