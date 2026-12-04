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

    Public Class AnimationDamageFloaters
        Inherits DamageFloaters
        Public f_logUtil As LogUtil
        Public f_layerInterface As AllBinaryLayer
        Public f_animationInterfaceArray As IndexedAnimation()
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_dx As Integer
        Public f_dy As Integer

        Private Sub jfields_AnimationDamageFloaters()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal layerInterface_ As AllBinaryLayer, ByVal animationInterfaceArray As IndexedAnimation(), ByVal dx As Integer, ByVal dy As Integer)
            Me.jfields_AnimationDamageFloaters()
        Me.f_animationInterfaceArray = animationInterfaceArray
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length - 1
        Do While index >= 0
            Me.f_animationInterfaceArray(index).setFrame(Me.f_animationInterfaceArray(index).getSize() - 1)
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Me.f_layerInterface = layerInterface_
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(Me.f_animationInterfaceArray.Length)
        Me.f_dx = dx
        Me.f_dy = dy
        End Sub
    

        Public Overloads Overrides Sub add(ByVal damage As Integer)
        Dim i As Integer = Me.f_circularIndexUtil.getIndex()
        Me.f_animationInterfaceArray(i).setFrame(0)
        Me.f_circularIndexUtil.[next]()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Try
            Dim viewPosition_ As ViewPositionBase = Me.f_layerInterface.getViewPosition()
            Dim x As Integer = viewPosition_.getX()
            Dim y As Integer = viewPosition_.getY()
            If True Then
            Dim index As Integer = 0
            Do While index < Me.f_animationInterfaceArray.Length
                Dim animationInterface_ As IndexedAnimation = Me.f_animationInterfaceArray(index)
                If animationInterface_.getFrame() < (animationInterface_.getAnimationSize() - 1) Then
                    Dim delta As Integer = animationInterface_.getFrame() * 20
                    animationInterface_.paintXY(graphics_, x + Me.f_dx, (y - delta) + Me.f_dy)
                    animationInterface_.nextFrame()
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Dim canvasStrings_ As CanvasStrings = CanvasStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, canvasStrings_.f_PAINT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

