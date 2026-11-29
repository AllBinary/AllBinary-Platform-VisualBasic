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

    Public Class OverScanColorFillPaintable
        Inherits ColorFillPaintable
    

        Public Sub New(ByVal basicColor As BasicColor)
            MyBase.New(basicColor)
        
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics As Graphics)
        graphics.setColor(Me.f_colorP)
        graphics.fillRect(-(graphics.getClipX()), -(graphics.getClipY()), Me.f_displayInfoSingleton.getLastWidth() + (graphics.getClipX() * 2), Me.f_displayInfoSingleton.getLastHeight() + (graphics.getClipY() * 2))
        End Sub
    End Class

End Namespace

