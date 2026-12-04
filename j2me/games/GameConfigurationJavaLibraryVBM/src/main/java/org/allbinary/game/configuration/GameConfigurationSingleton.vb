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

    Public Class GameConfigurationSingleton
        Public f_list As BasicArrayList
        Public f_hashtable As ABHashtable
        Public Shared f_SINGLETON As GameConfigurationSingleton

        Shared Sub New()
            GameConfigurationSingleton.f_SINGLETON = New GameConfigurationSingleton()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameConfigurationSingleton
        Return GameConfigurationSingleton.f_SINGLETON
        End Function
    

        Public Sub New()
        Me.f_list = New BasicArrayListD()
        Me.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Overridable Overloads Function getInstanceByName(ByVal name As String) As GameConfiguration
        Return CType(Me.f_hashtable.[get](name), GameConfiguration)
        End Function
    

        Public Overridable Overloads Function getOptionsBasicArrayList() As BasicArrayList
        Return Me.f_list
        End Function
    

        Public Overridable Overloads Sub add(ByVal gameConfiguration_ As GameConfiguration)
        Me.f_list.add(gameConfiguration_)
        End Sub
    

        Public Overridable Overloads Function getHashtable() As ABHashtable
        Return Me.f_hashtable
        End Function
    End Class

End Namespace

