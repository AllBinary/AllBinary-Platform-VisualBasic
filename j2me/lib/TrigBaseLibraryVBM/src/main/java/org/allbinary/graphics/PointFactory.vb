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

    Public Class PointFactory
        Public f_ZERO_ZERO As GPoint
        Public Shared f_instance As PointFactory

        Shared Sub New()
            PointFactory.f_instance = New PointFactory()
        End Sub

        Private Sub jfields_PointFactory()
            Me.f_ZERO_ZERO = Me.createXYZ(0, 0, 0)
        End Sub
    

        Public Shared Overloads Function getInstance() As PointFactory
        Return PointFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Sub New()
            Me.jfields_PointFactory()
        End Sub
    

        Public Overridable Overloads Function createXY(ByVal x As Integer, ByVal y As Integer) As GPoint
        Return New GPoint(x, y, 0)
        End Function
    

        Public Overridable Overloads Function createXYZ(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer) As GPoint
        Return New GPoint(x, y, z)
        End Function
    End Class

End Namespace

