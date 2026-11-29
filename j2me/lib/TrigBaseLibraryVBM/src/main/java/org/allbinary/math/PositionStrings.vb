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

    Public Class PositionStrings
        Public f_X As String
        Public f_Y As String
        Public f_X_LABEL As String
        Public f_Y_LABEL As String
        Public f_Z_LABEL As String
        Public f_DX_LABEL As String
        Public f_DY_LABEL As String
        Public f_DZ_LABEL As String
        Public Shared f_instance As PositionStrings

        Shared Sub New()
            PositionStrings.f_instance = New PositionStrings()
        End Sub

        Public Sub New()
            Me.jfields_PositionStrings()
        End Sub

        Private Sub jfields_PositionStrings()
            Me.f_X = "x"
            Me.f_Y = "y"
            Me.f_X_LABEL = "x: "
            Me.f_Y_LABEL = "y: "
            Me.f_Z_LABEL = "z: "
            Me.f_DX_LABEL = "dx: "
            Me.f_DY_LABEL = "dy: "
            Me.f_DZ_LABEL = "dz: "
        End Sub
    

        Public Shared Overloads Function getInstance() As PositionStrings
        Return PositionStrings.f_instance
        End Function
    End Class

End Namespace

