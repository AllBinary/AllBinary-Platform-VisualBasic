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

    Public Class OrientationData
        Public f_ORIENTATION_SENSOR_INPUT As String
        Public f_ORIENTATION_TYPE As String
        Public Shared f_SINGLETON As OrientationData

        Shared Sub New()
            OrientationData.f_SINGLETON = New OrientationData()
        End Sub

        Private Sub jfields_OrientationData()
            Me.f_ORIENTATION_SENSOR_INPUT = "Orientation Sensor Input"
            Me.f_ORIENTATION_TYPE = "Orientation Type"
        End Sub
    

        Public Sub New()
            Me.jfields_OrientationData()
        End Sub
    

        Public Shared Overloads Function getInstance() As OrientationData
        Return OrientationData.f_SINGLETON
        End Function
    End Class

End Namespace

