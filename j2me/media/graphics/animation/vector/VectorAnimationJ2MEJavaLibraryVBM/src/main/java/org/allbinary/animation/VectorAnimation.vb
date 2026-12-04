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

    Public Class VectorAnimation
        Inherits IndexedAnimation
        Implements VectorAnimationInterface
        Public f_currentPoints As Integer()()()
        Public f_circularIndexUtil As CircularIndexUtil

        Private Sub jfields_VectorAnimation()
            Me.f_currentPoints = NullUtil.getInstance().f_NULL_INT_ARRAY_ARRAY_ARRAY
            Me.f_circularIndexUtil = CircularIndexUtil.createInstance(0)
        End Sub
    

        Public Shared Overloads Function createVectorAnimation(ByVal currentPoints2 As Integer()(), ByVal basicColor_ As BasicColor, ByVal animationBehavior_ As AnimationBehavior) As VectorAnimation
        Dim currentPoints As Integer()()() = JR.newArray3(Of Integer)(1, currentPoints2.Length, 2)
        Dim size As Integer = currentPoints2.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            currentPoints(0)(index)(0) = currentPoints2(index)(0)
            currentPoints(0)(index)(1) = currentPoints2(index)(1)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return New VectorAnimation(currentPoints, basicColor_, animationBehavior_)
        End Function
    

        Public Sub New(ByVal currentPoints As Integer()()(), ByVal basicColor_ As BasicColor, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
            Me.jfields_VectorAnimation()
        
        Me.setPoints(currentPoints)
        Me.setBasicColorP(basicColor_)
        End Sub
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Dim changed As Boolean = False
        If (Me.getBasicColorP() Is Nothing) OrElse (Me.getBasicColorP().intValue() <> basicColor_.intValue()) Then
            changed = True
        End If
        MyBase.setBasicColorP(basicColor_)
        If changed Then
            Me.updateModifiers()
        End If
        End Sub
    

        Public Overloads Overrides Sub changeBasicColor(ByVal basicColor_ As BasicColor)
        Dim changed As Boolean = False
        If (Me.getChangeBasicColor() Is Nothing) OrElse (Me.getChangeBasicColor().intValue() <> basicColor_.intValue()) Then
            changed = True
        End If
        MyBase.changeBasicColor(basicColor_)
        If changed Then
            Me.updateModifiers()
        End If
        End Sub
    

        Public Overloads Overrides Sub setAlpha(ByVal alpha As Integer)
        Dim changed As Boolean = False
        If Me.f_alphaP <> alpha Then
            changed = True
        End If
        MyBase.setAlpha(alpha)
        If changed Then
            Me.updateModifiers()
        End If
        End Sub
    

        Public Overloads Overrides Sub setScale(ByVal scaleX As Single, ByVal scaleY As Single)
        End Sub
    

        Public Overloads Overrides Sub setMaxScale(ByVal maxScaleX As Single, ByVal maxScaleY As Single)
        End Sub
    

        Public Overloads Sub updateModifiers()
        End Sub
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return Me.getSize()
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Return Me.f_currentPoints.Length
        End Function
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overloads Overrides Sub nextFrame()
        Me.f_circularIndexUtil.[next]()
        End Sub
    

        Public Overloads Overrides Sub previousFrame()
        Me.f_circularIndexUtil.previous()
        End Sub
    

        Public Overridable Overloads Sub paintVectors(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Try
            Dim nextPointX As Integer = 0
            Dim nextPointY As Integer = 0
            Dim nextPoint As Integer() = Nothing
            Dim point As Integer() = Nothing
            Dim currentPointsFrame As Integer()() = Me.f_currentPoints(Me.f_circularIndexUtil.getIndex())
            Dim size As Integer = currentPointsFrame.Length
            Dim index As Integer = size - 2
            Do While (JR.preDec(index)) >= 0
                nextPoint = currentPointsFrame(index)
                point = currentPointsFrame(index + 1)
                nextPointX = nextPoint(0)
                nextPointY = nextPoint(1)
                If nextPointX <> 1000 Then
                    graphics_.drawLine(point(0) + x, point(1) + y, nextPointX + x, nextPointY + y)
                Else
                    index -= 1
                End If
            jcontinue2:
            Loop
            jbreak2:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "paintVectors", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.f_basicColor)
        Me.paintVectors(graphics_, x, y)
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Return Me.f_circularIndexUtil.getIndex()
        End Function
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        Me.f_circularIndexUtil.setIndex(index)
        End Sub
    

        Public Overridable Overloads Function getPoints(ByVal frame As Integer) As Integer()()
        Return Me.f_currentPoints(frame)
        End Function
    

        Public Overridable Overloads Sub setPoints(ByVal currentPoints As Integer()()())
        Me.f_currentPoints = currentPoints
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(currentPoints.Length)
        End Sub
    

        Public Overloads Overrides Function getBasicColorP() As BasicColor
        Return MyBase.getBasicColorP()
        End Function

        Private Function jimpl_VectorAnimationInterface_getPoints_1(ByVal jp0 As Integer) As Integer()() Implements VectorAnimationInterface.getPoints
            Return Me.getPoints(jp0)
        End Function

        Private Sub jimpl_IndexedAnimationInterface_reset_1() Implements IndexedAnimationInterface.reset
            Me.reset()
        End Sub

        Private Sub jimpl_IndexedAnimationInterface_setFrame_2(ByVal jp0 As Integer) Implements IndexedAnimationInterface.setFrame
            Me.setFrame(jp0)
        End Sub

        Private Function jimpl_IndexedAnimationInterface_getFrame_3() As Integer Implements IndexedAnimationInterface.getFrame
            Return Me.getFrame()
        End Function

        Private Function jimpl_ColorCompositeInterface_getBasicColorP_1() As BasicColor Implements ColorCompositeInterface.getBasicColorP
            Return Me.getBasicColorP()
        End Function

        Private Function jimpl_SequentialAnimationInterface_getSize_1() As Integer Implements SequentialAnimationInterface.getSize
            Return Me.getSize()
        End Function

        Private Sub jimpl_SequentialAnimationInterface_previousFrame_2() Implements SequentialAnimationInterface.previousFrame
            Me.previousFrame()
        End Sub

        Private Sub jimpl_BasicColorCompositeSetterInterface_setBasicColorP_1(ByVal jp0 As BasicColor) Implements BasicColorCompositeSetterInterface.setBasicColorP
            Me.setBasicColorP(jp0)
        End Sub

        Private Sub jimpl_AnimationInterface_nextFrame_1() Implements AnimationInterface.nextFrame
            Me.nextFrame()
        End Sub

        Private Sub jimpl_AnimationInterface_paintThreedXYZ_2(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements AnimationInterface.paintThreedXYZ
            Me.paintThreedXYZ(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_SequenceInterface_setSequence_1(ByVal jp0 As Integer()) Implements SequenceInterface.setSequence
            Me.setSequence(jp0)
        End Sub

        Private Function jimpl_SequenceInterface_getSequence_2() As Integer() Implements SequenceInterface.getSequence
            Return Me.getSequence()
        End Function

        Private Sub jimpl_LocationPaintableInterface_paintXY_1(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements LocationPaintableInterface.paintXY
            Me.paintXY(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

