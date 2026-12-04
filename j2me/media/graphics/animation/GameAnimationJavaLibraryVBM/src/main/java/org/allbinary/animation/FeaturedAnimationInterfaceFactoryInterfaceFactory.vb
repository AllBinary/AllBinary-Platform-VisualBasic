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

    Public Class FeaturedAnimationInterfaceFactoryInterfaceFactory
        Inherits FeaturedResourceFactory
        Public Shared f_INSTANCE As FeaturedAnimationInterfaceFactoryInterfaceFactory

        Shared Sub New()
            FeaturedAnimationInterfaceFactoryInterfaceFactory.f_INSTANCE = New FeaturedAnimationInterfaceFactoryInterfaceFactory()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As FeaturedAnimationInterfaceFactoryInterfaceFactory
        Return FeaturedAnimationInterfaceFactoryInterfaceFactory.f_INSTANCE
        End Function
    

        Public Overridable Overloads Function getRectangle(ByVal resource As String) As Rectangle
        Return Me.getRectangleXY(resource, 0, 0)
        End Function
    

        Public Overridable Overloads Function getRectangleXY(ByVal resource As String, ByVal x As Integer, ByVal y As Integer) As Rectangle
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        Dim list As BasicArrayList = Me.getList()
        Dim scale As Integer = GameConfigurationCentral.getInstance().f_SCALE.getValue().intValue()
        Dim size As Integer = Me.getList().size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim featureInterface As FeatureResourceAnimationInterfaceFactoryInterface = CType(list.f_objectArray(index), FeatureResourceAnimationInterfaceFactoryInterface)
            If featureInterface.isFeature() Then
                Dim rectangle_ As Rectangle = featureInterface.getRectangle(resource)
                If Not JR.same(rectangle_, RectangleFactory.f_SINGLETON) Then
                    Return New Rectangle(pointFactory_.createXY(x, y), ((rectangle_.getWidth() * scale) >> 1), ((rectangle_.getHeight() * scale) >> 1))
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Throw JR.toThrow(New JException(JR.toString(New StringMaker().append("No rectangle available for current feature selection or Resource: ").append(resource))))
        End Function
    

        Public Overridable Overloads Function getProcedural(ByVal resource As String) As ProceduralAnimationInterfaceFactoryInterface
        Return CType(Me.getBasicAnimationInterfaceFactoryInstance(resource), ProceduralAnimationInterfaceFactoryInterface)
        End Function
    

        Public Overridable Overloads Function [get](ByVal resource As String) As AnimationInterfaceFactoryInterface
        Return CType(Me.getBasicAnimationInterfaceFactoryInstance(resource), AnimationInterfaceFactoryInterface)
        End Function
    

        Public Overloads Function getBasicAnimationInterfaceFactoryInstance(ByVal resource As String) As BasicAnimationInterfaceFactoryInterface
        Dim list As BasicArrayList = Me.getList()
        Dim resourceTypeAvailableList As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = Me.getList().size()
        Dim featureInterface As FeatureResourceAnimationInterfaceFactoryInterface = Nothing
        Dim animationInterfaceFactoryInterface_ As BasicAnimationInterfaceFactoryInterface = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            featureInterface = CType(list.f_objectArray(index), FeatureResourceAnimationInterfaceFactoryInterface)
            If featureInterface.isFeature() Then
                resourceTypeAvailableList.add(featureInterface)
                animationInterfaceFactoryInterface_ = featureInterface.getBasicAnimationInterfaceFactoryInstance(resource)
                If Not JR.same(animationInterfaceFactoryInterface_, NullAnimationFactory.f_NULL_NOT_FOR_USE_ANIMATION_FACTORY) Then
                    Return animationInterfaceFactoryInterface_
                End If
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        If resourceTypeAvailableList.size() > 0 Then
            Dim NO_ANIMATION_AVAILABLE_FROM As String = "No animation available from: "
            Dim FOR_FACTORIES As String = " factories: "
            Dim FOR_RESOURCE As String = " for Resource: "
            Dim HAS_KEY As String = " has: "
            Dim RESOURCES_LABEL As String = " resources "
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(NO_ANIMATION_AVAILABLE_FROM)
            stringBuffer.appendint(resourceTypeAvailableList.size())
            stringBuffer.append(CommonSeps.getInstance().f_FORWARD_SLASH)
            stringBuffer.appendint(size)
            stringBuffer.append(FOR_FACTORIES)
            Dim size2 As Integer = resourceTypeAvailableList.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size2
                stringBuffer.append(JR.toString(resourceTypeAvailableList.[get](index)))
                stringBuffer.append(CommonSeps.getInstance().f_COMMA_SEP)
            jcontinue4:
                index += 1
            Loop
            End If
            jbreak4:
            stringBuffer.append(FOR_RESOURCE)
            stringBuffer.append(resource)
            If True Then
            Dim index As Integer = 0
            Do While index < size
                stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
                featureInterface = CType(list.f_objectArray(index), FeatureResourceAnimationInterfaceFactoryInterface)
                If featureInterface.isFeature() Then
                    stringBuffer.append(StringUtil.getInstance().toString(featureInterface))
                    stringBuffer.append(HAS_KEY)
                    stringBuffer.appendint(featureInterface.getHashtable().size())
                    stringBuffer.append(RESOURCES_LABEL)
                End If
            jcontinue5:
                index += 1
            Loop
            End If
            jbreak5:
            Throw JR.toThrow(New JException(JR.toString(stringBuffer)))
        Else
            Dim stringBuffer As StringMaker = New StringMaker()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                featureInterface = CType(list.f_objectArray(index), FeatureResourceAnimationInterfaceFactoryInterface)
                stringBuffer.append(JR.toString(featureInterface))
                stringBuffer.append(CommonSeps.getInstance().f_SPACE)
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
            Dim result As String = JR.toString(stringBuffer)
            stringBuffer.delete(0, stringBuffer.length())
            Throw JR.toThrow(New JException(JR.toString(stringBuffer.append("No feature resource type available for Resource: ").append(resource).append(" Resource Factories Available: ").append(result))))
        End If
        End Function
    End Class

End Namespace

