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

    Public Class LivesHudWidget
        Inherits BasicHud
        Implements PaintableInterface
        Public f_lifeInterface As Life
        Public f_xArray As Integer()
        Public f_animationInterface As Animation
    

        Public Sub New(ByVal animationInterface_ As Animation, ByVal lifeInterface_ As Life, ByVal location As Integer, ByVal direction As Integer)
            MyBase.New(location, direction, 2, BasicColorFactory.getInstance().f_WHITE)
        
        Me.f_lifeInterface = lifeInterface_
        Dim size As Integer = CInt(Me.getLifeInterface().getMaxlives())
        Me.f_xArray = New Integer((size) - 1) {}
        Me.f_animationInterface = animationInterface_
        Me.f_updateMaxWidth = CInt(Me.f_lifeInterface.getMaxlives()) * 16
        Me.f_updateMaxHeight = 16
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
        MyBase.updateMeasurement(graphics_)
        Dim maxLives As Integer = CInt(Me.getLifeInterface().getMaxlives())
        If True Then
        Dim index As Integer = 0
        Do While index < maxLives
            Me.f_xArray(index) = Me.getX() + (index * 16)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub onDisplayChangeEvent(ByVal displayChangeEvent_ As DisplayChangeEvent)
        MyBase.onDisplayChangeEvent(displayChangeEvent_)
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overloads Overrides Sub setX(ByVal x As Integer)
        MyBase.setX(x)
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        If True Then
        Dim index As Integer = CInt(Me.getLifeInterface().[get]())
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterface.paintXY(graphics_, Me.f_xArray(index), Me.getY())
        jcontinue2:
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Function getLifeInterface() As Life
        Return Me.f_lifeInterface
        End Function

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub
    End Class

End Namespace

