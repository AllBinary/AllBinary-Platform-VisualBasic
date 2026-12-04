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

    Public Class TitleAnimation
        Inherits SpecialAnimation
        Public f_systemWrapper As ABSystemWrapper
        Public f_deltaX As Single
        Public f_deltaY As Single
        Public f_deltaZ As Single
        Public f_basicColorArray As BasicColor()
        Public f_dxArray As Integer()
        Public f_dyArray As Integer()
        Public f_widthP As Integer
        Public f_animationInterfaceArray As IndexedAnimation()
        Public f_sizeP As Integer
        Public f_y As Integer
        Public f_lastFrameStartTime As Long
        Public f_displayInfoSingleton As DisplayInfoSingleton
        Public f_CLEAR_COLOR As BasicColor

        Private Sub jfields_TitleAnimation()
            Me.f_systemWrapper = ABSystemWrapper.getInstance()
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
            Me.f_CLEAR_COLOR = BasicColorFactory.getInstance().f_CLEAR_COLOR
        End Sub
    

        Public Shared Overloads Function createAnimation(ByVal animationInterfaceArray As IndexedAnimation(), ByVal basicColorArray As BasicColor(), ByVal dxArray As Integer(), ByVal dyArray As Integer(), ByVal y As Integer, ByVal width As Integer) As TitleAnimation
        Return New TitleAnimation(animationInterfaceArray, basicColorArray, dxArray, dyArray, y, width, New IndexedAnimationBehavior(1, 250))
        End Function
    

        Public Sub New(ByVal animationInterfaceArray As IndexedAnimation(), ByVal basicColorArray As BasicColor(), ByVal dxArray As Integer(), ByVal dyArray As Integer(), ByVal y As Integer, ByVal width As Integer, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
            Me.jfields_TitleAnimation()
        
        Me.f_lastFrameStartTime = Me.f_systemWrapper.currentTimeMillis()
        Me.f_animationInterfaceArray = animationInterfaceArray
        Me.f_sizeP = Me.f_animationInterfaceArray.Length
        Me.f_basicColorArray = basicColorArray
        Me.f_dxArray = dxArray
        Me.f_dyArray = dyArray
        Me.f_y = y
        Me.f_widthP = width
        Me.reset()
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        Dim currentTime As Long = Me.f_systemWrapper.currentTimeMillis()
        Dim totalTimeElapsed As Long = currentTime - Me.f_lastFrameStartTime
        Dim indexedAnimationBehavior_ As IndexedAnimationBehavior = CType(Me.getAnimationBehavior(), IndexedAnimationBehavior)
        If totalTimeElapsed > indexedAnimationBehavior_.f_frameDelayTime Then
            Me.previousFrame()
            Me.f_lastFrameStartTime = currentTime
        End If
        If Me.f_animationInterfaceArray(0).getFrame() = 0 Then
            indexedAnimationBehavior_.f_loopIndex += 1
        End If
        End Sub
    

        Public Overloads Overrides Function isComplete() As Boolean
        Dim indexedAnimationBehavior_ As IndexedAnimationBehavior = CType(Me.getAnimationBehavior(), IndexedAnimationBehavior)
        If ((indexedAnimationBehavior_.f_loopTotal = (-1)) OrElse (indexedAnimationBehavior_.f_loopIndex < indexedAnimationBehavior_.f_loopTotal)) OrElse (Me.getFrame() <> 0) Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Return Me.f_animationInterfaceArray(0).getSize()
        End Function
    

        Public Overloads Overrides Function getFrame() As Integer
        Return Me.f_animationInterfaceArray(0).getFrame()
        End Function
    

        Public Overloads Overrides Sub setFrame(ByVal frame As Integer)
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_sizeP
            Me.f_animationInterfaceArray(index).setFrame(frame)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub setLastFrame()
        Me.setFrame(Me.getSize() - 1)
        End Sub
    

        Public Overloads Overrides Sub reset()
        Me.setLastFrame()
        Dim indexedAnimationBehavior_ As IndexedAnimationBehavior = (CType(Me.getAnimationBehavior(), IndexedAnimationBehavior))
        indexedAnimationBehavior_.reset()
        End Sub
    

        Public Overloads Overrides Sub previousFrame()
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_sizeP
            Me.f_animationInterfaceArray(index).previousFrame()
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub paintFrameXY(ByVal graphics_ As Graphics, ByVal frame As Integer, ByVal x As Integer, ByVal y As Integer)
        Me.setFrame(frame)
        Me.paintXY(graphics_, x, y)
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal ax As Integer, ByVal ay As Integer)
        Dim x As Integer = 0
        If Me.f_widthP <> JInteger.f_MIN_VALUE Then
            x = ((Me.f_displayInfoSingleton.getLastWidth() - Me.f_widthP) \ 2)
        End If
        Dim deltaX As Integer = 0
        Dim deltaY As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_sizeP
            deltaX = Me.f_dxArray(index) + x
            deltaY = Me.f_dyArray(index) + Me.f_y
            If Not JR.same(Me.f_basicColorArray(index), Me.f_CLEAR_COLOR) Then
                Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.f_basicColorArray(index))
            End If
            Me.f_animationInterfaceArray(index).paintXY(graphics_, deltaX, deltaY)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        End Sub
    End Class

End Namespace

