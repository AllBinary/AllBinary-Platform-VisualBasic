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

    Public Class InGameFeatureChoiceGroups
        Public f_hashtable As ABHashtable
        Public Shared f_gameFeatureChoiceGroupsExclusive As InGameFeatureChoiceGroups
        Public Shared f_gameFeatureChoiceGroupsMultiple As InGameFeatureChoiceGroups

        Shared Sub New()
            InGameFeatureChoiceGroups.f_gameFeatureChoiceGroupsExclusive = New InGameFeatureChoiceGroups()
            InGameFeatureChoiceGroups.f_gameFeatureChoiceGroupsMultiple = New InGameFeatureChoiceGroups()
        End Sub

        Private Sub jfields_InGameFeatureChoiceGroups()
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Sub New()
            Me.jfields_InGameFeatureChoiceGroups()
        End Sub
    

        Public Shared Overloads Function getExclusiveInstance() As InGameFeatureChoiceGroups
        Return InGameFeatureChoiceGroups.f_gameFeatureChoiceGroupsExclusive
        End Function
    

        Public Shared Overloads Function getMultipleInstance() As InGameFeatureChoiceGroups
        Return InGameFeatureChoiceGroups.f_gameFeatureChoiceGroupsMultiple
        End Function
    

        Public Overridable Overloads Function [get]() As ABHashtable
        Return Me.f_hashtable
        End Function
    

        Public Overridable Overloads Sub add(ByVal name As String, ByVal list As BasicArrayList)
        Me.f_hashtable.put(name, list)
        End Sub
    End Class

End Namespace

