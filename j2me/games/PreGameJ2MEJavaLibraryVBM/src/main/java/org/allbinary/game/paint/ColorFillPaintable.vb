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

    Public Class ColorFillPaintable
        Inherits ColorFillBasePaintable
        Public f_displayInfoSingleton As DisplayInfoSingleton

        Private Sub jfields_ColorFillPaintable()
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
        End Sub
    

        Public Sub New(ByVal basicColor_ As BasicColor)
            MyBase.New(basicColor_)
            Me.jfields_ColorFillPaintable()
        
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        graphics_.setColor(Me.f_colorP)
        graphics_.fillRect(0, 0, Me.f_displayInfoSingleton.getLastWidth(), Me.f_displayInfoSingleton.getLastHeight())
        End Sub
    End Class

End Namespace

