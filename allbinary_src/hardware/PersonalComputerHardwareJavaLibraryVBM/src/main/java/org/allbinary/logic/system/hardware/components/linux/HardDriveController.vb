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

    Public Class HardDriveController
        Implements HardwareComponentInterface, HardDriveControllerInterface
        Public f_data As String
    

        Public Sub New(ByVal data As String)
        Me.f_data = data
        End Sub
    

        Public Overridable Overloads Function compareTo(ByVal componentInterface As HardwareComponentInterface) As Boolean
        Return True
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.f_data
        End Function

        Private Function jimpl_HardwareComponentInterface_compareTo_1(ByVal jp0 As HardwareComponentInterface) As Boolean Implements HardwareComponentInterface.compareTo
            Return Me.compareTo(jp0)
        End Function
    End Class

End Namespace

