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

    Public Class TouchButtonResourceAnimationInterfaceFactoryInterfaceFactory
        Inherits BaseResourceAnimationInterfaceFactoryInterfaceFactory
    

        Public Shared Overloads Function createFactory() As TouchButtonResourceAnimationInterfaceFactoryInterfaceFactory
        Return New TouchButtonResourceAnimationInterfaceFactoryInterfaceFactory("TouchButton Animations")
        End Function
    

        Public Sub New(ByVal name As String)
            MyBase.New(name, StdUtil.getInstance().createHashtable(), StdUtil.getInstance().createHashtable(), StdUtil.getInstance().createHashtable())
        
        End Sub
    

        Public Overloads Overrides Sub init(ByVal level As Integer)
        Me.initImageCache(ImageCacheFactory.getInstance(), level)
        End Sub
    

        Public Overloads Overrides Sub initImageCache(ByVal imageCache_ As ImageCache, ByVal level As Integer)
        If Me.isInitialized() Then
            Return
        End If
        Dim portion As Integer = 140
        Dim loadingString As String = JR.toString(New StringMaker().append(JR.toString(Me)).append(" Loading: "))
        Dim index As Integer = 0
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        progressCanvas_.addPortion(portion, loadingString, JR.postInc(index))
        Dim touchButtonBlankResource_ As TouchButtonResource = TouchButtonBlankResource.getInstance()
        Dim touchButtonGenericActionResource_ As TouchButtonResource = TouchButtonGenericActionResource.getInstance()
        Dim touchButtonStartResource_ As TouchButtonResource = TouchButtonStartResource.getInstance()
        Dim touchButtonUpResource_ As TouchButtonResource = TouchButtonUpResource.getInstance()
        Dim touchButtonDownResource_ As TouchButtonResource = TouchButtonDownResource.getInstance()
        Dim touchButtonTurnLeftResource_ As TouchButtonResource = TouchButtonTurnLeftResource.getInstance()
        Dim touchButtonTurnRightResource_ As TouchButtonResource = TouchButtonTurnRightResource.getInstance()
        Dim touchButtonStrafeLeftResource_ As TouchButtonResource = TouchButtonStrafeLeftResource.getInstance()
        Dim touchButtonStrafeRightResource_ As TouchButtonResource = TouchButtonStrafeRightResource.getInstance()
        Dim touchButtonBlankResourceImage As Image = imageCache_.getWithKey(touchButtonBlankResource_.f_RESOURCE)
        Dim touchButtonGenericActionResourceImage As Image = imageCache_.getWithKey(touchButtonGenericActionResource_.f_RESOURCE)
        Dim touchButtonStartResourceImage As Image = imageCache_.getWithKey(touchButtonStartResource_.f_RESOURCE)
        Dim touchButtonUpResourceImage As Image = imageCache_.getWithKey(touchButtonUpResource_.f_RESOURCE)
        Dim touchButtonDownResourceImage As Image = imageCache_.getWithKey(touchButtonDownResource_.f_RESOURCE)
        Dim touchButtonTurnLeftResourceImage As Image = imageCache_.getWithKey(touchButtonTurnLeftResource_.f_RESOURCE)
        Dim touchButtonTurnRightResourceImage As Image = imageCache_.getWithKey(touchButtonTurnRightResource_.f_RESOURCE)
        Dim touchButtonStrafeLeftResourceImage As Image = imageCache_.getWithKey(touchButtonStrafeLeftResource_.f_RESOURCE)
        Dim touchButtonStrafeRightResourceImage As Image = imageCache_.getWithKey(touchButtonStrafeRightResource_.f_RESOURCE)
        Dim nullAnimationFactory_ As NullAnimationFactory = NullAnimationFactory.getFactoryInstance()
        If OperatingSystemFactory.getInstance().getOperatingSystemInstance().isOverScan() Then
            imageCache_.getWithKey(TouchButtonStartResource.getInstance().f_HINT)
        End If
        progressCanvas_.addPortion(portion, loadingString, JR.postInc(index))
        Dim imageCompleteUtil_ As ImageCompleteUtil = ImageCompleteUtil.getInstance()
        progressCanvas_.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil_.waitForImage(touchButtonBlankResourceImage, touchButtonBlankResource_.f_RESOURCE)
        Me.add(touchButtonBlankResource_.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonBlankResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonBlankResource_.f_HINT, nullAnimationFactory_)
        progressCanvas_.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil_.waitForImage(touchButtonGenericActionResourceImage, touchButtonGenericActionResource_.f_RESOURCE)
        Me.add(touchButtonGenericActionResource_.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonGenericActionResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonGenericActionResource_.f_HINT, nullAnimationFactory_)
        progressCanvas_.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil_.waitForImage(touchButtonStartResourceImage, touchButtonStartResource_.f_RESOURCE)
        Me.add(touchButtonStartResource_.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonStartResourceImage, AnimationBehaviorFactory.getInstance()))
        progressCanvas_.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil_.waitForImage(touchButtonUpResourceImage, touchButtonUpResource_.f_RESOURCE)
        Me.add(touchButtonUpResource_.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonUpResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonUpResource_.f_HINT, nullAnimationFactory_)
        progressCanvas_.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil_.waitForImage(touchButtonDownResourceImage, touchButtonDownResource_.f_RESOURCE)
        Me.add(touchButtonDownResource_.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonDownResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonDownResource_.f_HINT, nullAnimationFactory_)
        progressCanvas_.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil_.waitForImage(touchButtonTurnLeftResourceImage, touchButtonTurnLeftResource_.f_RESOURCE)
        Me.add(touchButtonTurnLeftResource_.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonTurnLeftResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonTurnLeftResource_.f_HINT, nullAnimationFactory_)
        progressCanvas_.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil_.waitForImage(touchButtonTurnRightResourceImage, touchButtonTurnRightResource_.f_RESOURCE)
        Me.add(touchButtonTurnRightResource_.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonTurnRightResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonTurnRightResource_.f_HINT, nullAnimationFactory_)
        progressCanvas_.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil_.waitForImage(touchButtonStrafeLeftResourceImage, touchButtonStrafeLeftResource_.f_RESOURCE)
        Me.add(touchButtonStrafeLeftResource_.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonStrafeLeftResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonStrafeLeftResource_.f_HINT, nullAnimationFactory_)
        progressCanvas_.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil_.waitForImage(touchButtonStrafeRightResourceImage, touchButtonStrafeRightResource_.f_RESOURCE)
        Me.add(touchButtonStrafeRightResource_.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonStrafeRightResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonStrafeRightResource_.f_HINT, nullAnimationFactory_)
        If OperatingSystemFactory.getInstance().getOperatingSystemInstance().isOverScan() Then
            Dim touchButtonStartHintResource As Image = imageCache_.getWithKey(TouchButtonStartResource.getInstance().f_HINT)
            Me.add(touchButtonStartResource_.f_HINT, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonStartHintResource, AnimationBehaviorFactory.getInstance()))
        Else
            Me.add(touchButtonStartResource_.f_HINT, nullAnimationFactory_)
        End If
        MyBase.init(level)
        End Sub
    

        Public Overloads Overrides Function isLoadingLevel(ByVal level As Integer) As Boolean
        Dim resourceLoadingLevelFactory_ As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
        If level = resourceLoadingLevelFactory_.f_LOAD_TOUCH.getLevel() Then
            Return True
        Else
            Return MyBase.isLoadingLevel(level)
        End If
        End Function
    

        Public Overloads Overrides Function isFeature() As Boolean
        If Not (Features.getInstance().isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL)) Then
            Return True
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

