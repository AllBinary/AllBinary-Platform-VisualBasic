' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class Unit2DecalGameResources
        Inherits BasicGameResources
        Public Shared f_instance As Object

        Shared Sub New()
            Unit2DecalGameResources.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicGameResources
        If JR.same(Unit2DecalGameResources.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            Unit2DecalGameResources.f_instance = New Unit2DecalGameResources()
        End If
        Return CType(Unit2DecalGameResources.f_instance, Unit2DecalGameResources)
        End Function
    

        Public Sub New()
        Dim ROOT As String = "/unit_decal"
        Dim SMALL As String = "_30_by_30.png"
        Dim MEDIUM As String = SMALL
        Dim SIZE_FOUR As String = SMALL
        Dim SIZE_FIVE As String = SMALL
        Dim SIZE_SIX As String = SMALL
        Dim SIZE_ As String() = New String() {SMALL, MEDIUM, SIZE_FOUR, SIZE_FIVE, SIZE_SIX}
        MyBase.init(ROOT, SIZE_)
        End Sub
    

        Public Overloads Overrides Sub append(ByVal ROOT As String, ByVal sizeString As String)
        MyBase.append(ROOT, sizeString)
        End Sub
    

        Public Overloads Overrides Function getString() As String
        If AndroidUtil.isAndroid() Then
            Return GameGraphicsResourceUtil.getInstance().getStringForFeature(GraphicsFeatureFactory.getInstance().f_SPRITE_QUARTER_ROTATION_GRAPHICS)
        Else
            Return MyBase.getString()
        End If
        End Function
    End Class

End Namespace

