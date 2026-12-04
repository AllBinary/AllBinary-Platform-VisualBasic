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
    

        Public Sub New(ByVal basicColor_ As BasicColor)
            MyBase.New(basicColor_)
        
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        graphics_.setColor(Me.f_colorP)
        graphics_.fillRect(-(graphics_.getClipX()), -(graphics_.getClipY()), Me.f_displayInfoSingleton.getLastWidth() + (graphics_.getClipX() * 2), Me.f_displayInfoSingleton.getLastHeight() + (graphics_.getClipY() * 2))
        End Sub
    End Class

End Namespace

