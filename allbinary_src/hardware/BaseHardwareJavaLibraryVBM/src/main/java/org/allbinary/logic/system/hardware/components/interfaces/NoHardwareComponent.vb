' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NoHardwareComponent
        Implements HardwareComponentInterface
        Public Shared f_instance As NoHardwareComponent

        Shared Sub New()
            NoHardwareComponent.f_instance = New NoHardwareComponent()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As NoHardwareComponent
        Return NoHardwareComponent.f_instance
        End Function
    

        Public Overridable Overloads Function compareTo(ByVal componentInterface As HardwareComponentInterface) As Boolean
        If JR.same(Me, componentInterface) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overrides Function ToString() As String
        Return StringUtil.getInstance().f_NULL_STRING
        End Function

        Private Function jimpl_HardwareComponentInterface_compareTo_1(ByVal jp0 As HardwareComponentInterface) As Boolean Implements HardwareComponentInterface.compareTo
            Return Me.compareTo(jp0)
        End Function
    End Class

End Namespace

