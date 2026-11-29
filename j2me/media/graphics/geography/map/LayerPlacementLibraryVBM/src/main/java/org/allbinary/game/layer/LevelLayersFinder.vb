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

    Public Class LevelLayersFinder
        Public f_enumerationUtil As EnumerationUtil
        Public Shared f_instance As LevelLayersFinder

        Shared Sub New()
            LevelLayersFinder.f_instance = New LevelLayersFinder()
        End Sub

        Public Sub New()
            Me.jfields_LevelLayersFinder()
        End Sub

        Private Sub jfields_LevelLayersFinder()
            Me.f_enumerationUtil = EnumerationUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As LevelLayersFinder
        Return LevelLayersFinder.f_instance
        End Function
    

        Public Overridable Overloads Function [get](ByVal hashtable As ABHashtable) As BasicArrayList
        Dim smallIntegerSingletonFactory As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim list As BasicArrayList = New BasicArrayListD()
        Dim enumeration As Enumeration = hashtable.keys()
        Dim layerHashtableCanBeNull As ABHashtable = Nothing
        Dim integerCanBeNull As Object = Nothing
        Dim cachedIntegerCanBeNull As Object = Nothing
        Do While Me.f_enumerationUtil.hasMoreElements(enumeration)
            layerHashtableCanBeNull = CType(hashtable.[get](CObj(Me.f_enumerationUtil.nextElement(enumeration))), ABHashtable)
            integerCanBeNull = CObj(layerHashtableCanBeNull.[get](CObj(Layer.f_ID)))
            cachedIntegerCanBeNull = smallIntegerSingletonFactory.getAt(JR.intValue(integerCanBeNull))
            If Not (list.contains(cachedIntegerCanBeNull)) Then
                list.add(cachedIntegerCanBeNull)
            End If
        jcontinue1:
        Loop
        jbreak1:
        Return list
        End Function
    End Class

End Namespace

