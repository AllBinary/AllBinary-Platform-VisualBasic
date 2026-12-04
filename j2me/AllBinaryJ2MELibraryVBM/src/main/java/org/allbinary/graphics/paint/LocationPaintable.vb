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

    Public Class LocationPaintable
        Implements LocationPaintableInterface
        Public Shared f_instance As LocationPaintable

        Shared Sub New()
            LocationPaintable.f_instance = New LocationPaintable()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As LocationPaintable
        Return LocationPaintable.f_instance
        End Function
    

        Public Overridable Overloads Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        End Sub

        Private Sub jimpl_LocationPaintableInterface_paintXY_1(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements LocationPaintableInterface.paintXY
            Me.paintXY(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

