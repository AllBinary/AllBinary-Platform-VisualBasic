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

    Public Class HashtableUtil
        Public f_enumerationUtil As EnumerationUtil
        Public Shared f_instance As HashtableUtil

        Shared Sub New()
            HashtableUtil.f_instance = New HashtableUtil()
        End Sub

        Public Sub New()
            Me.jfields_HashtableUtil()
        End Sub

        Private Sub jfields_HashtableUtil()
            Me.f_enumerationUtil = EnumerationUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As HashtableUtil
        Return HashtableUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub putAll(ByVal fromHashtable As ABHashtable, ByVal hashtable_ As ABHashtable)
        Dim enumeration_ As Enumeration = fromHashtable.keys()
        Dim keyCanBeNull As Object = Nothing
        Dim valueCanBeNull As Object = Nothing
        Do While Me.f_enumerationUtil.hasMoreElements(enumeration_)
            keyCanBeNull = Me.f_enumerationUtil.nextElement(enumeration_)
            valueCanBeNull = hashtable_.[get](keyCanBeNull)
            If valueCanBeNull Is Nothing Then
            Else
                hashtable_.put(keyCanBeNull, valueCanBeNull)
            End If
        jcontinue1:
        Loop
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getKeysAsArray(ByVal hashtable_ As ABHashtable) As Object()
        Dim objectArray As Object() = New Object((hashtable_.size()) - 1) {}
        Dim index As Integer = 0
        Dim enumeration_ As Enumeration = hashtable_.keys()
        Do While Me.f_enumerationUtil.hasMoreElements(enumeration_)
            objectArray(JR.postInc(index)) = Me.f_enumerationUtil.nextElement(enumeration_)
        jcontinue2:
        Loop
        jbreak2:
        Return objectArray
        End Function
    

        Public Overridable Overloads Function getKeysAsList(ByVal hashtable_ As ABHashtable) As BasicArrayList
        Dim list As BasicArrayList = New BasicArrayListS(hashtable_.size())
        Dim enumeration_ As Enumeration = hashtable_.keys()
        Do While Me.f_enumerationUtil.hasMoreElements(enumeration_)
            list.add(Me.f_enumerationUtil.nextElement(enumeration_))
        jcontinue3:
        Loop
        jbreak3:
        Return list
        End Function
    End Class

End Namespace

