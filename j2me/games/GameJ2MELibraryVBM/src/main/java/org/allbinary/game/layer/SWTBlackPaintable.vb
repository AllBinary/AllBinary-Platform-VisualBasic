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

    Public Class SWTBlackPaintable
        Inherits Paintable
        Public f_basicSetColorUtil As BasicColorSetUtil
        Public f_BLACK As BasicColor

        Public Sub New()
            Me.jfields_SWTBlackPaintable()
        End Sub

        Private Sub jfields_SWTBlackPaintable()
            Me.f_basicSetColorUtil = BasicColorSetUtil.getInstance()
            Me.f_BLACK = BasicColorFactory.getInstance().f_BLACK
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.f_BLACK)
        End Sub
    End Class

End Namespace

