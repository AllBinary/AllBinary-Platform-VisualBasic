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

    Public Class UnitGameResources
        Inherits BasicGameResources
        Public f_NAME As String
        Public f_RESOURCE_ICON_ANIMATION As String
        Public f_RESOURCE_ICON_BUILD As String
        Public f_RESOURCE_ICON As String
        Public f_ICON_SIZE As String
        Public Const f_ICON As String = "_icon"
        Public Const f_BUILD As String = "_build"
        Public Const f_DESTROY As String = "_destroy"
        Public Shared f_ICON_BUILD As String

        Shared Sub New()
            UnitGameResources.f_ICON_BUILD = "_icon" & JR.str(UnitGameResources.f_BUILD)
        End Sub

        Private Sub jfields_UnitGameResources()
            Me.f_NAME = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_RESOURCE_ICON_ANIMATION = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_RESOURCE_ICON_BUILD = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_RESOURCE_ICON = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_ICON_SIZE = "_64_by_64.png"
        End Sub
    

        Public Sub New()
            Me.jfields_UnitGameResources()
        End Sub
    

        Public Overloads Overrides Sub append(ByVal ROOT As String, ByVal sizeString As String)
        MyBase.append(ROOT, sizeString)
        Dim [string] As String = GameGraphicsResourceUtil.getInstance().getName()
        BasicGameResources.f_stringBuffer.delete(0, BasicGameResources.f_stringBuffer.length())
        BasicGameResources.f_stringBuffer.append(ROOT)
        BasicGameResources.f_stringBuffer.append(UnitGameResources.f_DESTROY)
        BasicGameResources.f_stringBuffer.append([string])
        BasicGameResources.f_stringBuffer.append(sizeString)
        Me.f_RESOURCE_DESTROY = JR.toString(BasicGameResources.f_stringBuffer)
        BasicGameResources.f_stringBuffer.delete(0, BasicGameResources.f_stringBuffer.length())
        BasicGameResources.f_stringBuffer.append(UnitGameResources.f_ICON)
        BasicGameResources.f_stringBuffer.append(ROOT)
        Me.f_RESOURCE_ICON_ANIMATION = JR.toString(BasicGameResources.f_stringBuffer)
        BasicGameResources.f_stringBuffer.delete(0, BasicGameResources.f_stringBuffer.length())
        BasicGameResources.f_stringBuffer.append(ROOT)
        BasicGameResources.f_stringBuffer.append(UnitGameResources.f_ICON)
        BasicGameResources.f_stringBuffer.append([string])
        BasicGameResources.f_stringBuffer.append(Me.f_ICON_SIZE)
        Me.f_RESOURCE_ICON = JR.toString(BasicGameResources.f_stringBuffer)
        BasicGameResources.f_stringBuffer.delete(0, BasicGameResources.f_stringBuffer.length())
        BasicGameResources.f_stringBuffer.append(ROOT)
        BasicGameResources.f_stringBuffer.append(UnitGameResources.f_ICON_BUILD)
        BasicGameResources.f_stringBuffer.append([string])
        BasicGameResources.f_stringBuffer.append(Me.f_ICON_SIZE)
        Me.f_RESOURCE_ICON_BUILD = JR.toString(BasicGameResources.f_stringBuffer)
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

