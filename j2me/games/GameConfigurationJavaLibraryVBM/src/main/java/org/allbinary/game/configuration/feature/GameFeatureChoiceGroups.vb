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

    Public Class GameFeatureChoiceGroups
        Public f_hashtable As ABHashtable
        Public Shared f_gameFeatureChoiceGroupsExclusive As GameFeatureChoiceGroups
        Public Shared f_gameFeatureChoiceGroupsMultiple As GameFeatureChoiceGroups

        Shared Sub New()
            GameFeatureChoiceGroups.f_gameFeatureChoiceGroupsExclusive = New GameFeatureChoiceGroups()
            GameFeatureChoiceGroups.f_gameFeatureChoiceGroupsMultiple = New GameFeatureChoiceGroups()
        End Sub

        Private Sub jfields_GameFeatureChoiceGroups()
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Sub New()
            Me.jfields_GameFeatureChoiceGroups()
        End Sub
    

        Public Shared Overloads Function getExclusiveInstance() As GameFeatureChoiceGroups
        Return GameFeatureChoiceGroups.f_gameFeatureChoiceGroupsExclusive
        End Function
    

        Public Shared Overloads Function getMultipleInstance() As GameFeatureChoiceGroups
        Return GameFeatureChoiceGroups.f_gameFeatureChoiceGroupsMultiple
        End Function
    

        Public Overridable Overloads Function [get]() As ABHashtable
        Return Me.f_hashtable
        End Function
    

        Public Overridable Overloads Sub add(ByVal name As String, ByVal list As BasicArrayList)
        Me.f_hashtable.put(name, list)
        End Sub
    End Class

End Namespace

