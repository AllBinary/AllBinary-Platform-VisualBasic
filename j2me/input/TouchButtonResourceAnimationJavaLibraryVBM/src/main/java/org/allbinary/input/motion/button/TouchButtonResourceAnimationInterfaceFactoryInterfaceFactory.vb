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
    

        Public Overloads Overrides Sub initImageCache(ByVal imageCache As ImageCache, ByVal level As Integer)
        If Me.isInitialized() Then
            Return
        End If
        Dim portion As Integer = 140
        Dim loadingString As String = JR.toString(New StringMaker().append(JR.toString(Me)).append(" Loading: "))
        Dim index As Integer = 0
        Dim progressCanvas As ProgressCanvas = ProgressCanvasFactory.getInstance()
        progressCanvas.addPortion(portion, loadingString, JR.postInc(index))
        Dim touchButtonBlankResource As TouchButtonResource = TouchButtonBlankResource.getInstance()
        Dim touchButtonGenericActionResource As TouchButtonResource = TouchButtonGenericActionResource.getInstance()
        Dim touchButtonStartResource As TouchButtonResource = TouchButtonStartResource.getInstance()
        Dim touchButtonUpResource As TouchButtonResource = TouchButtonUpResource.getInstance()
        Dim touchButtonDownResource As TouchButtonResource = TouchButtonDownResource.getInstance()
        Dim touchButtonTurnLeftResource As TouchButtonResource = TouchButtonTurnLeftResource.getInstance()
        Dim touchButtonTurnRightResource As TouchButtonResource = TouchButtonTurnRightResource.getInstance()
        Dim touchButtonStrafeLeftResource As TouchButtonResource = TouchButtonStrafeLeftResource.getInstance()
        Dim touchButtonStrafeRightResource As TouchButtonResource = TouchButtonStrafeRightResource.getInstance()
        Dim touchButtonBlankResourceImage As Image = imageCache.getWithKey(touchButtonBlankResource.f_RESOURCE)
        Dim touchButtonGenericActionResourceImage As Image = imageCache.getWithKey(touchButtonGenericActionResource.f_RESOURCE)
        Dim touchButtonStartResourceImage As Image = imageCache.getWithKey(touchButtonStartResource.f_RESOURCE)
        Dim touchButtonUpResourceImage As Image = imageCache.getWithKey(touchButtonUpResource.f_RESOURCE)
        Dim touchButtonDownResourceImage As Image = imageCache.getWithKey(touchButtonDownResource.f_RESOURCE)
        Dim touchButtonTurnLeftResourceImage As Image = imageCache.getWithKey(touchButtonTurnLeftResource.f_RESOURCE)
        Dim touchButtonTurnRightResourceImage As Image = imageCache.getWithKey(touchButtonTurnRightResource.f_RESOURCE)
        Dim touchButtonStrafeLeftResourceImage As Image = imageCache.getWithKey(touchButtonStrafeLeftResource.f_RESOURCE)
        Dim touchButtonStrafeRightResourceImage As Image = imageCache.getWithKey(touchButtonStrafeRightResource.f_RESOURCE)
        Dim nullAnimationFactory As NullAnimationFactory = NullAnimationFactory.getFactoryInstance()
        If OperatingSystemFactory.getInstance().getOperatingSystemInstance().isOverScan() Then
            imageCache.getWithKey(TouchButtonStartResource.getInstance().f_HINT)
        End If
        progressCanvas.addPortion(portion, loadingString, JR.postInc(index))
        Dim imageCompleteUtil As ImageCompleteUtil = ImageCompleteUtil.getInstance()
        progressCanvas.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil.waitForImage(touchButtonBlankResourceImage, touchButtonBlankResource.f_RESOURCE)
        Me.add(touchButtonBlankResource.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonBlankResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonBlankResource.f_HINT, nullAnimationFactory)
        progressCanvas.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil.waitForImage(touchButtonGenericActionResourceImage, touchButtonGenericActionResource.f_RESOURCE)
        Me.add(touchButtonGenericActionResource.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonGenericActionResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonGenericActionResource.f_HINT, nullAnimationFactory)
        progressCanvas.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil.waitForImage(touchButtonStartResourceImage, touchButtonStartResource.f_RESOURCE)
        Me.add(touchButtonStartResource.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonStartResourceImage, AnimationBehaviorFactory.getInstance()))
        progressCanvas.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil.waitForImage(touchButtonUpResourceImage, touchButtonUpResource.f_RESOURCE)
        Me.add(touchButtonUpResource.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonUpResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonUpResource.f_HINT, nullAnimationFactory)
        progressCanvas.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil.waitForImage(touchButtonDownResourceImage, touchButtonDownResource.f_RESOURCE)
        Me.add(touchButtonDownResource.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonDownResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonDownResource.f_HINT, nullAnimationFactory)
        progressCanvas.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil.waitForImage(touchButtonTurnLeftResourceImage, touchButtonTurnLeftResource.f_RESOURCE)
        Me.add(touchButtonTurnLeftResource.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonTurnLeftResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonTurnLeftResource.f_HINT, nullAnimationFactory)
        progressCanvas.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil.waitForImage(touchButtonTurnRightResourceImage, touchButtonTurnRightResource.f_RESOURCE)
        Me.add(touchButtonTurnRightResource.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonTurnRightResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonTurnRightResource.f_HINT, nullAnimationFactory)
        progressCanvas.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil.waitForImage(touchButtonStrafeLeftResourceImage, touchButtonStrafeLeftResource.f_RESOURCE)
        Me.add(touchButtonStrafeLeftResource.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonStrafeLeftResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonStrafeLeftResource.f_HINT, nullAnimationFactory)
        progressCanvas.addPortion(portion, loadingString, JR.postInc(index))
        imageCompleteUtil.waitForImage(touchButtonStrafeRightResourceImage, touchButtonStrafeRightResource.f_RESOURCE)
        Me.add(touchButtonStrafeRightResource.f_RESOURCE, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonStrafeRightResourceImage, AnimationBehaviorFactory.getInstance()))
        Me.add(touchButtonStrafeRightResource.f_HINT, nullAnimationFactory)
        If OperatingSystemFactory.getInstance().getOperatingSystemInstance().isOverScan() Then
            Dim touchButtonStartHintResource As Image = imageCache.getWithKey(TouchButtonStartResource.getInstance().f_HINT)
            Me.add(touchButtonStartResource.f_HINT, OneRowSpriteIndexedAnimationFactory.createFactory(touchButtonStartHintResource, AnimationBehaviorFactory.getInstance()))
        Else
            Me.add(touchButtonStartResource.f_HINT, nullAnimationFactory)
        End If
        MyBase.init(level)
        End Sub
    

        Public Overloads Overrides Function isLoadingLevel(ByVal level As Integer) As Boolean
        Dim resourceLoadingLevelFactory As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
        If level = resourceLoadingLevelFactory.f_LOAD_TOUCH.getLevel() Then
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

