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

    Public Class SimultaneousCompoundIndexedAnimation
        Inherits IndexedAnimation
        Public f_animationInterfaceArray As Animation()
    

        Public Sub New(ByVal animationInterfaceArray As Animation(), ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
        
        Me.f_animationInterfaceArray = animationInterfaceArray
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal frameIndex As Integer)
        Dim indexedAnimation_ As IndexedAnimation = Nothing
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            indexedAnimation_ = CType(Me.f_animationInterfaceArray(index), IndexedAnimation)
            indexedAnimation_.setFrame(frameIndex)
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Dim indexedAnimation_ As IndexedAnimation = CType(Me.f_animationInterfaceArray(0), IndexedAnimation)
        Return indexedAnimation_.getFrame()
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Dim indexedAnimation_ As IndexedAnimation = CType(Me.f_animationInterfaceArray(0), IndexedAnimation)
        Return indexedAnimation_.getSize()
        End Function
    

        Public Overloads Overrides Sub previousFrame()
        Dim indexedAnimation_ As IndexedAnimation = Nothing
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            indexedAnimation_ = CType(Me.f_animationInterfaceArray(index), IndexedAnimation)
            indexedAnimation_.previousFrame()
        jcontinue2:
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overloads Overrides Sub nextFrame()
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).nextFrame()
        jcontinue3:
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Dim size As Integer = Me.f_animationInterfaceArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_animationInterfaceArray(index).paintXY(graphics_, x, y)
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        End Sub
    

        Public Overloads Overrides Sub paintThreedXYZ(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Dim size As Integer = Me.f_animationInterfaceArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_animationInterfaceArray(index).paintThreedXYZ(graphics_, x, y, z)
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        End Sub
    

        Public Overridable Overloads Function getAnimationInterfaceArray() As Animation()
        Return Me.f_animationInterfaceArray
        End Function
    

        Public Overridable Overloads Sub setAnimationInterfaceArray(ByVal animationInterfaceArray As Animation())
        Me.f_animationInterfaceArray = animationInterfaceArray
        End Sub
    End Class

End Namespace

