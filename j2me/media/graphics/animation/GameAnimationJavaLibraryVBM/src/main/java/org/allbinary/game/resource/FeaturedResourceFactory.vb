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

    Public Class FeaturedResourceFactory
        Public f_logUtil As LogUtil
        Public f_list As BasicArrayList
        Public f_commonStrings As CommonStrings
        Public f_ANIMATION_FEATURES As String
        Public f_IMAGE_LABEL As String
        Public f_IMAGE_GRAPHICS_ARRAY As String
        Public f_IMAGE_GRAPHICS_ROTATION As String
        Public f_SPRITE_QUARTER As String
        Public f_SPRITE_FULL As String
        Public f_IS_LOADING_LEVEL_LABEL As String
        Public f_IS_FEATURE As String
        Public f_GAME_FEATURE_CONTROLLED As String

        Private Sub jfields_FeaturedResourceFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_list = New BasicArrayListD()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_ANIMATION_FEATURES = "Animation Features: Vector: "
            Me.f_IMAGE_LABEL = " Image: "
            Me.f_IMAGE_GRAPHICS_ARRAY = "Image Array: "
            Me.f_IMAGE_GRAPHICS_ROTATION = "Image Rotate: "
            Me.f_SPRITE_QUARTER = " Sprite Quarter: "
            Me.f_SPRITE_FULL = " Sprite Full: "
            Me.f_IS_LOADING_LEVEL_LABEL = " isLoadingLevel "
            Me.f_IS_FEATURE = " isFeature: "
            Me.f_GAME_FEATURE_CONTROLLED = "GameFeatureControlledInterface: "
        End Sub
    

        Public Sub New()
            Me.jfields_FeaturedResourceFactory()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal level As Integer)
        Dim size As Integer = Me.f_list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim featureInterface As GameFeatureControlledInterface = CType(Me.f_list.f_objectArray(index), GameFeatureControlledInterface)
            Dim isLoadingLevel As Boolean = featureInterface.isLoadingLevel(level)
            Dim isFeature As Boolean = featureInterface.isFeature()
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_GAME_FEATURE_CONTROLLED).append(JR.toString(featureInterface)).append(Me.f_IS_LOADING_LEVEL_LABEL).append(ResourceLoadingLevelFactory.getInstance().getLevelString(level)).append(CommonSeps.getInstance().f_COLON_SEP).appendboolean(isLoadingLevel).append(Me.f_IS_FEATURE).appendboolean(isFeature)), Me, Me.f_commonStrings.f_INIT)
            If isLoadingLevel AndAlso isFeature Then
                featureInterface.init(level)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim features_ As Features = Features.getInstance()
        Dim graphicsFeatureFactory_ As GraphicsFeatureFactory = GraphicsFeatureFactory.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_ANIMATION_FEATURES)
        stringBuffer.appendboolean(features_.isFeature(graphicsFeatureFactory_.f_VECTOR_GRAPHICS))
        stringBuffer.append(Me.f_IMAGE_LABEL)
        stringBuffer.appendboolean(features_.isFeature(graphicsFeatureFactory_.f_IMAGE_GRAPHICS))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_INIT)
        If features_.isFeature(graphicsFeatureFactory_.f_IMAGE_GRAPHICS) Then
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append(Me.f_IMAGE_GRAPHICS_ARRAY)
            stringBuffer.appendboolean(features_.isFeature(graphicsFeatureFactory_.f_IMAGE_TO_ARRAY_GRAPHICS))
            stringBuffer.append(Me.f_IMAGE_GRAPHICS_ROTATION)
            stringBuffer.appendboolean(features_.isFeature(graphicsFeatureFactory_.f_IMAGE_TO_ARRAY_GRAPHICS))
            stringBuffer.append(Me.f_SPRITE_QUARTER)
            stringBuffer.appendboolean(features_.isFeature(graphicsFeatureFactory_.f_SPRITE_QUARTER_ROTATION_GRAPHICS))
            stringBuffer.append(Me.f_SPRITE_FULL)
            stringBuffer.appendboolean(features_.isFeature(graphicsFeatureFactory_.f_SPRITE_FULL_GRAPHICS))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_INIT)
        End If
        End Sub
    

        Public Overridable Overloads Sub clear()
        Me.f_list.clear()
        End Sub
    

        Public Overridable Overloads Sub add(ByVal featureInterface As GameFeatureControlledInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START_LABEL).append(StringUtil.getInstance().toString(featureInterface))), Me, Me.f_commonStrings.f_ADD)
        Me.f_list.add(featureInterface)
        End Sub
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_list
        End Function
    End Class

End Namespace

