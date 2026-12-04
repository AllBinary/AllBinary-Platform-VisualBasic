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

    Public Class GameCanvasPaintHelper
        Inherits ProcessPaintable
        Public f_gameCanvas As AllBinaryGameCanvas
    

        Public Sub New(ByVal gameCanvas As AllBinaryGameCanvas)
        Me.f_gameCanvas = gameCanvas
        End Sub
    

        Public Overloads Overrides Sub process()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_gameCanvas.draw(graphics_)
        End Sub
    End Class

End Namespace

