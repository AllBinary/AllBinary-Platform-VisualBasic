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

    Public Class BaseResourceAnimationInterfaceFactoryInterfaceFactory
        Implements FeatureResourceAnimationInterfaceFactoryInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_hashtable As ABHashtable
        Public f_rectangleHashtable As ABHashtable
        Public f_rectangleArrayOfArraysHashtable As ABHashtable
        Public f_name As String
        Public f_initialized As Boolean

        Private Sub jfields_BaseResourceAnimationInterfaceFactoryInterfaceFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal name As String, ByVal hashtable_ As ABHashtable, ByVal rectangleHashtable As ABHashtable, ByVal rectangleArrayHashtable As ABHashtable)
            Me.jfields_BaseResourceAnimationInterfaceFactoryInterfaceFactory()
        Me.f_hashtable = hashtable_
        Me.f_rectangleHashtable = rectangleHashtable
        Me.f_rectangleArrayOfArraysHashtable = rectangleArrayHashtable
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub init(ByVal level As Integer)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Available List of Animations: ").append(JR.toString(Me.f_hashtable))), Me, commonStrings_.f_INIT)
        Me.setInitialized(True)
        End Sub
    

        Public Overridable Overloads Sub initImageCache(ByVal imageCache_ As ImageCache, ByVal level As Integer)
        End Sub
    

        Public Overridable Overloads Sub add(ByVal resource As String, ByVal animationInterfaceFactoryInterface_ As BasicAnimationInterfaceFactoryInterface)
        If Me.f_hashtable.containsKey(CObj(resource)) Then
            Throw JR.toThrow(New JException(JR.toString(New StringMaker().append("Resource Already Created: ").append(resource))))
        End If
        Me.f_hashtable.put(resource, animationInterfaceFactoryInterface_)
        End Sub
    

        Public Overridable Overloads Function getBasicAnimationInterfaceFactoryInstance(ByVal resource As String) As BasicAnimationInterfaceFactoryInterface
        Dim basicAnimationInterfaceFactoryInterfaceCanBeNull As Object = Me.f_hashtable.[get](resource)
        If basicAnimationInterfaceFactoryInterfaceCanBeNull Is Nothing Then
            Return NullAnimationFactory.f_NULL_NOT_FOR_USE_ANIMATION_FACTORY
        End If
        Return CType(basicAnimationInterfaceFactoryInterfaceCanBeNull, BasicAnimationInterfaceFactoryInterface)
        End Function
    

        Public Overridable Overloads Function getRectangle(ByVal resource As String) As Rectangle
        Dim rectangleCanBeNull As Object = Me.f_rectangleHashtable.[get](resource)
        If rectangleCanBeNull Is Nothing Then
            Return RectangleFactory.f_SINGLETON
        End If
        Return CType(rectangleCanBeNull, Rectangle)
        End Function
    

        Public Overridable Overloads Sub addRectangle(ByVal resource As String, ByVal rectangle_ As Rectangle)
        Me.f_rectangleHashtable.put(resource, rectangle_)
        End Sub
    

        Public Overridable Overloads Function getRectangleArrayOfArrays(ByVal resource As String) As Rectangle()()
        Dim valueCanBeNull As Object = Me.f_rectangleArrayOfArraysHashtable.[get](resource)
        If valueCanBeNull IsNot Nothing Then
            Dim rectangleArrayOfArrays As Rectangle()() = CType(valueCanBeNull, Rectangle()())
            Return rectangleArrayOfArrays
        Else
            Return RectangleFactory.f_ARRAY_OF_ARRAYS
        End If
        End Function
    

        Public Overridable Overloads Sub addRectangleArrayOfArrays(ByVal resource As String, ByVal rectangleArrayOfArrays As Rectangle()())
        Me.f_rectangleArrayOfArraysHashtable.put(resource, rectangleArrayOfArrays)
        End Sub
    

        Public Overridable Overloads Function isFeature() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function isLoadingLevel(ByVal level As Integer) As Boolean
        Dim resourceLoadingLevelFactory_ As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
        If level = resourceLoadingLevelFactory_.f_LOAD_ALL.getLevel() Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append(JR.getClass(Me)).append(CommonSeps.getInstance().f_SEMICOLON).append(CommonSeps.getInstance().f_SPACE).append(Me.f_name))
        End Function
    

        Public Overridable Overloads Function getHashtable() As ABHashtable
        Return Me.f_hashtable
        End Function
    

        Public Overridable Overloads Function getRectangleHashtable() As ABHashtable
        Return Me.f_rectangleHashtable
        End Function
    

        Public Overridable Overloads Function getRectangleArrayOfArraysHashtable() As ABHashtable
        Return Me.f_rectangleArrayOfArraysHashtable
        End Function
    

        Public Overridable Overloads Sub setInitialized(ByVal initialized As Boolean)
        Me.f_initialized = initialized
        End Sub
    

        Public Overridable Overloads Function isInitialized() As Boolean
        Return Me.f_initialized
        End Function

        Private Function jimpl_FeatureResourceAnimationInterfaceFactoryInterface_getHashtable_1() As ABHashtable Implements FeatureResourceAnimationInterfaceFactoryInterface.getHashtable
            Return Me.getHashtable()
        End Function

        Private Function jimpl_ResourceAnimationInterfaceFactoryInterface_getBasicAnimationInterfaceFactoryInstance_1(ByVal jp0 As String) As BasicAnimationInterfaceFactoryInterface Implements ResourceAnimationInterfaceFactoryInterface.getBasicAnimationInterfaceFactoryInstance
            Return Me.getBasicAnimationInterfaceFactoryInstance(jp0)
        End Function

        Private Function jimpl_RectangleResourceFactoryInterface_getRectangle_1(ByVal jp0 As String) As Rectangle Implements RectangleResourceFactoryInterface.getRectangle
            Return Me.getRectangle(jp0)
        End Function

        Private Function jimpl_RectangleResourceFactoryInterface_getRectangleArrayOfArrays_2(ByVal jp0 As String) As Rectangle()() Implements RectangleResourceFactoryInterface.getRectangleArrayOfArrays
            Return Me.getRectangleArrayOfArrays(jp0)
        End Function

        Private Sub jimpl_GameFeatureControlledInterface_init_1(ByVal jp0 As Integer) Implements GameFeatureControlledInterface.init
            Me.init(jp0)
        End Sub

        Private Function jimpl_GameFeatureControlledInterface_isFeature_2() As Boolean Implements GameFeatureControlledInterface.isFeature
            Return Me.isFeature()
        End Function

        Private Function jimpl_GameFeatureControlledInterface_isLoadingLevel_3(ByVal jp0 As Integer) As Boolean Implements GameFeatureControlledInterface.isLoadingLevel
            Return Me.isLoadingLevel(jp0)
        End Function
    End Class

End Namespace

