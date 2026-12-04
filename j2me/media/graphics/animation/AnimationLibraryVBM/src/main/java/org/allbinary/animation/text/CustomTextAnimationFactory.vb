' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class CustomTextAnimationFactory
        Implements AnimationInterfaceFactoryInterface
        Public f_logUtil As LogUtil
        Public f_animationBehaviorFactory As AnimationBehaviorFactory
        Public f_basicColor As BasicColor
        Public f_text As String
        Public f_initScaleHeight As Integer
        Public f_dx As Integer
        Public f_dy As Integer
        Public f_font As Font
        Public f_scaleProperties As ScaleProperties

        Private Sub jfields_CustomTextAnimationFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicColor = BasicColorFactory.getInstance().f_BLACK
            Me.f_dx = 0
            Me.f_dy = 0
        End Sub
    

        Public Shared Overloads Function createDXY(ByVal text As String, ByVal fontSize As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As CustomTextAnimationFactory
        Dim customTextAnimationFactory_ As CustomTextAnimationFactory = New CustomTextAnimationFactory(text, fontSize, animationBehaviorFactory_)
        customTextAnimationFactory_.f_dx = dx
        customTextAnimationFactory_.f_dy = dy
        Return customTextAnimationFactory_
        End Function
    

        Public Sub New(ByVal text As String, ByVal fontSize As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            Me.jfields_CustomTextAnimationFactory()
        Me.f_scaleProperties = New ScaleProperties()
        Me.f_text = text
        Me.f_scaleProperties.f_scaleHeight = (fontSize) - (fontSize \ 4)
        Me.f_initScaleHeight = Me.f_scaleProperties.f_scaleHeight
        Me.f_animationBehaviorFactory = animationBehaviorFactory_
        Me.f_font = Font.getFont(Font.f_FACE_SYSTEM, Font.f_STYLE_PLAIN, Me.f_initScaleHeight)
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Dim customTextAnimation_ As CustomTextAnimation = Nothing
        If (Me.f_dx <> 0) OrElse (Me.f_dy <> 0) Then
            customTextAnimation_ = New AdjustCustomTextAnimation(Me.f_text, Me.f_scaleProperties.f_scaleHeight, Me.f_dx, Me.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            customTextAnimation_ = New CustomTextAnimation(Me.f_text, Me.f_scaleProperties.f_scaleHeight, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        customTextAnimation_.setBasicColorP(Me.f_basicColor)
        Return customTextAnimation_
        End Function
    

        Public Overridable Overloads Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        End Sub
    

        Public Overridable Overloads Function getWidth() As Integer
        Return Me.f_font.stringWidth(Me.f_text)
        End Function
    

        Public Overridable Overloads Function getHeight() As Integer
        Return Me.f_font.getHeight()
        End Function

        Private Function jimpl_AnimationInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Integer) As Animation Implements AnimationInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function

        Private Sub jimpl_AnimationInterfaceFactoryInterface_setInitialScale_2(ByVal jp0 As ScaleProperties) Implements AnimationInterfaceFactoryInterface.setInitialScale
            Me.setInitialScale(jp0)
        End Sub
    End Class

End Namespace

