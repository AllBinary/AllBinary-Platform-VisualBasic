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

    Public Class HealthHudWidget
        Inherits BasicHud
        Implements PaintableInterface, HealthListenerInterface
        Public f_healthScale As Integer
        Public f_animationInterface As Animation
        Public f_healthInterface As Health
        Public f_max As Integer
        Public f_xArray As Integer()
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_slowBeatTimeDelayHelper As TimeDelayHelper
        Public f_mediumBeatTimeDelayHelper As TimeDelayHelper
        Public f_fastBeatTimeDelayHelper As TimeDelayHelper

        Private Sub jfields_HealthHudWidget()
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
            Me.f_timeDelayHelper = NoTimeDelayHelper.f_SINGLETON
            Me.f_slowBeatTimeDelayHelper = New TimeDelayHelper(1280)
            Me.f_mediumBeatTimeDelayHelper = New TimeDelayHelper(640)
            Me.f_fastBeatTimeDelayHelper = New TimeDelayHelper(320)
        End Sub
    

        Public Sub New(ByVal animationInterface_ As Animation, ByVal healthInterface_ As Health, ByVal location As Integer, ByVal direction As Integer)
            MyBase.New(location, direction, 2, BasicColorFactory.getInstance().f_WHITE)
            Me.jfields_HealthHudWidget()
        
        Me.f_animationInterface = animationInterface_
        Me.f_healthInterface = healthInterface_
        Me.f_healthInterface.addListener(Me)
        Me.f_healthScale = (Me.f_healthInterface.getMaxHealth() \ 6) + 1
        Me.onHealthChange()
        Me.f_updateMaxWidth = healthInterface_.getMaxHealth() * 16
        Me.f_updateMaxHeight = 16
        Me.f_xArray = New Integer((30) - 1) {}
        Me.update()
        End Sub
    

        Public Overloads Sub update()
        If Me.f_xArray IsNot Nothing Then
            If True Then
            Dim index As Integer = 0
            Do While index < Me.f_xArray.Length
                Me.f_xArray(index) = Me.getX() + (index * 16)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        End Sub
    

        Public Overloads Overrides Sub setX(ByVal x As Integer)
        MyBase.setX(x)
        Me.update()
        End Sub
    

        Public Overridable Overloads Sub onHealthChange()
        Me.f_max = (Me.f_healthInterface.getHealth() \ Me.f_healthScale)
        Me.f_timeDelayHelper = NoTimeDelayHelper.f_SINGLETON
        If (Me.f_max <= 1) AndAlso Me.f_healthInterface.isAlive() Then
            Me.f_max = 1
            If (Me.f_healthScale - Me.f_healthInterface.getHealth()) > ((Me.f_healthScale * 2) \ 3) Then
                Me.f_timeDelayHelper = Me.f_slowBeatTimeDelayHelper
            ElseIf (Me.f_healthScale - Me.f_healthInterface.getHealth()) > (Me.f_healthScale \ 3) Then
                Me.f_timeDelayHelper = Me.f_mediumBeatTimeDelayHelper
            Else
                Me.f_timeDelayHelper = Me.f_fastBeatTimeDelayHelper
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_max
            If Me.f_timeDelayHelper.isTime(Me.f_gameTickTimeDelayHelper.f_startTime) Then
                Me.f_animationInterface.paintXY(graphics_, Me.f_xArray(index), Me.getY())
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub

        Private Sub jimpl_HealthListenerInterface_onHealthChange_1() Implements HealthListenerInterface.onHealthChange
            Me.onHealthChange()
        End Sub
    End Class

End Namespace

