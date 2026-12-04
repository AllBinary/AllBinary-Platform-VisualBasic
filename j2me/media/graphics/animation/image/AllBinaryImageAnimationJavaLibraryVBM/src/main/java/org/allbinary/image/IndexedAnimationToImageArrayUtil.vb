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

    Public Class IndexedAnimationToImageArrayUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal width As Integer, ByVal height As Integer, ByVal sequentialAnimationInterface_ As IndexedAnimation) As Image()
        Dim size As Integer = sequentialAnimationInterface_.getAnimationSize()
        Dim imageArray As Image() = New Image((size) - 1) {}
        If True Then
        Dim index As Integer = 0
        Do While index < size
            sequentialAnimationInterface_.setFrame(index)
            imageArray(index) = AnimationFrameToImageUtil.getInstance().getInstanceWH(width, height, sequentialAnimationInterface_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return imageArray
        End Function
    End Class

End Namespace

