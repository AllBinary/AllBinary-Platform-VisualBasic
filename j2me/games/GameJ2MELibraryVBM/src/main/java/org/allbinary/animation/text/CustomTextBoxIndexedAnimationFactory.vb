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

    Public Class CustomTextBoxIndexedAnimationFactory
        Implements AnimationInterfaceFactoryInterface
        Public f_logUtil As LogUtil
        Public f_scaleProperties As ScaleProperties
        Public f_maxLength As Integer

        Private Sub jfields_CustomTextBoxIndexedAnimationFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal fontSize As Integer, ByVal maxLength As Integer)
            Me.jfields_CustomTextBoxIndexedAnimationFactory()
        Me.f_scaleProperties = New ScaleProperties()
        Me.f_scaleProperties.f_scaleHeight = fontSize
        Me.f_maxLength = maxLength
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Dim abToGBUtil_ As ABToGBUtil = ABToGBUtil.getInstance()
        Dim abCanvas As AllBinaryGameCanvas = CType(abToGBUtil_.f_abCanvas, AllBinaryGameCanvas)
        Dim font_ As Font = Font.getFont(Font.f_FACE_SYSTEM, Font.f_STYLE_PLAIN, Me.f_scaleProperties.f_scaleHeight)
        Dim customTextBox_ As CustomTextBox = New CustomTextBox2(abCanvas.getCustomCommandListener(), StringUtil.getInstance().f_EMPTY_STRING, StringUtil.getInstance().f_EMPTY_STRING, Me.f_maxLength, TextField.f_ANY, font_, abCanvas.getLayerManager().getBackgroundBasicColor(), abCanvas.getLayerManager().getForegroundBasicColor())
        Return New CustomTextBoxIndexedAnimation(customTextBox_)
        End Function
    

        Public Overridable Overloads Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        Dim fontSize As Integer = Me.f_scaleProperties.f_scaleHeight
        Me.f_scaleProperties = scaleProperties_
        If Me.f_scaleProperties.f_scaleHeight < 6 Then
            Me.f_scaleProperties.f_scaleHeight = fontSize
        End If
        End Sub

        Private Function jimpl_AnimationInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Integer) As Animation Implements AnimationInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function

        Private Sub jimpl_AnimationInterfaceFactoryInterface_setInitialScale_2(ByVal jp0 As ScaleProperties) Implements AnimationInterfaceFactoryInterface.setInitialScale
            Me.setInitialScale(jp0)
        End Sub
    End Class

End Namespace

