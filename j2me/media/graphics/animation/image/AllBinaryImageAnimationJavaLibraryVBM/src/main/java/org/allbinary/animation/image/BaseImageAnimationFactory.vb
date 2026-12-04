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

    Public Class BaseImageAnimationFactory
        Implements AnimationInterfaceFactoryInterface
        Public f_animationFactoryImageScaleUtil As AnimationFactoryImageScaleUtil
        Public f_image As Image
        Public f_animationBehaviorFactory As AnimationBehaviorFactory
        Public f_sequenceArray As Integer()
        Public f_animationFactoryInitializationVisitor As AnimationFactoryInitializationVisitor
        Public f_scaleProperties As ScaleProperties

        Private Sub jfields_BaseImageAnimationFactory()
            Me.f_animationFactoryImageScaleUtil = AnimationFactoryImageScaleUtil.getInstance()
            Me.f_scaleProperties = ScaleProperties.f_instance
        End Sub
    

        Public Shared Overloads Function createFactoryBase(ByVal image_ As Image, ByVal sequenceArray As Integer(), ByVal width As Integer, ByVal height As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As BaseImageAnimationFactory
        Return New BaseImageAnimationFactory(image_, sequenceArray, width, height, 0, 0, animationBehaviorFactory_)
        End Function
    

        Public Sub New(ByVal image_ As Image, ByVal sequenceArray As Integer(), ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            Me.jfields_BaseImageAnimationFactory()
        Me.f_animationFactoryInitializationVisitor = New AnimationFactoryInitializationVisitor()
        Me.f_image = image_
        Me.f_animationFactoryInitializationVisitor.f_width = width
        Me.f_animationFactoryInitializationVisitor.f_height = height
        Me.f_animationBehaviorFactory = animationBehaviorFactory_
        Me.f_sequenceArray = sequenceArray
        Me.f_animationFactoryInitializationVisitor.f_dx = dx
        Me.f_animationFactoryInitializationVisitor.f_dy = dy
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Return NullAnimationFactory.getFactoryInstance().getInstance(instanceId)
        End Function
    

        Public Overridable Overloads Function getImage() As Image
        Return Me.f_image
        End Function
    

        Public Overridable Overloads Function getSequenceArray() As Integer()
        Return Me.f_sequenceArray
        End Function
    

        Public Overridable Overloads Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        Me.f_scaleProperties = scaleProperties_
        If Me.f_scaleProperties.f_shouldScale Then
            Me.f_scaleProperties.f_scaleWidth = JR.d2i((Me.f_animationFactoryInitializationVisitor.f_width * Me.f_scaleProperties.f_scaleX))
            Me.f_scaleProperties.f_scaleHeight = JR.d2i((Me.f_animationFactoryInitializationVisitor.f_height * Me.f_scaleProperties.f_scaleY))
        Else
        End If
        End Sub
    

        Public Overridable Overloads Function getAnimationFactoryInitializationVisitorP() As AnimationFactoryInitializationVisitor
        Return Me.f_animationFactoryInitializationVisitor
        End Function
    

        Public Overridable Overloads Function getScalePropertiesP() As ScaleProperties
        Return Me.f_scaleProperties
        End Function
    

        Public Overrides Function ToString() As String
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JR.objectToString(Me))
        stringBuffer.append(commonLabels_.f_HEIGHT_LABEL)
        stringBuffer.appendint(Me.f_image.getHeight())
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(JR.toString(Me.f_animationFactoryInitializationVisitor))
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_AnimationInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Integer) As Animation Implements AnimationInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function

        Private Sub jimpl_AnimationInterfaceFactoryInterface_setInitialScale_2(ByVal jp0 As ScaleProperties) Implements AnimationInterfaceFactoryInterface.setInitialScale
            Me.setInitialScale(jp0)
        End Sub
    End Class

End Namespace

