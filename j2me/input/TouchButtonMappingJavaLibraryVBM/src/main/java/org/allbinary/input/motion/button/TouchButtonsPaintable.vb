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

    Public Class TouchButtonsPaintable
        Inherits Paintable
        Public f_foregroundBasicColor As BasicColor
        Public f_foregroundColor As Integer
        Public f_basicSetColorUtil As BasicColorSetUtil
        Public f_touchButtonFactory As TouchButtonFactory

        Private Sub jfields_TouchButtonsPaintable()
            Me.f_basicSetColorUtil = BasicColorSetUtil.getInstance()
            Me.f_touchButtonFactory = TouchButtonFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal basicColor_ As BasicColor)
            Me.jfields_TouchButtonsPaintable()
        Me.f_foregroundBasicColor = basicColor_
        Me.f_foregroundColor = basicColor_.intValue()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Dim list As BasicArrayList = Me.f_touchButtonFactory.getList()
        Me.f_basicSetColorUtil.setBasicColorP3(graphics_, Me.f_foregroundBasicColor, Me.f_foregroundColor)
        Dim touchButton_ As TouchButton = Nothing
        If True Then
        Dim index As Integer = list.size()
        Do While (JR.preDec(index)) >= 0
            touchButton_ = CType(list.f_objectArray(index), TouchButton)
            touchButton_.paint(graphics_)
        jcontinue1:
        Loop
        End If
        jbreak1:
        If True Then
        Dim index As Integer = list.size()
        Do While (JR.preDec(index)) >= 0
            touchButton_ = CType(list.f_objectArray(index), TouchButton)
            touchButton_.paintHint(graphics_)
        jcontinue2:
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

