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

    Public Class ServiceReferenceMap
        Implements Map
        Public f_serviceReference As ServiceReference
    

        Public Sub New(ByVal serviceReference_ As ServiceReference)
        Me.f_serviceReference = serviceReference_
        End Sub
    

        Public Overridable Overloads Function size() As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Function isEmpty() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function containsKey(ByVal key As Object) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function containsValue(ByVal value As Object) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function [get](ByVal key As Object) As Object
        Return Me.f_serviceReference.getProperty(CType(key, String))
        End Function
    

        Public Overridable Overloads Function put(ByVal key As Object, ByVal value As Object) As Object
        Return Nothing
        End Function
    

        Public Overridable Overloads Function remove(ByVal key As Object) As Object
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub putAll(ByVal m As Map)
        End Sub
    

        Public Overridable Overloads Sub clear()
        End Sub
    

        Public Overridable Overloads Function keySet() As [Set]
        Dim keyStringArray As String() = Me.f_serviceReference.getPropertyKeys()
        Return Nothing
        End Function
    

        Public Overridable Overloads Function values() As Collection
        Return Nothing
        End Function
    

        Public Overridable Overloads Function entrySet() As [Set]
        Return Nothing
        End Function
    

        Public Shared Overloads Function toString(ByVal map_ As Map) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_Map_size_1() As Integer Implements Map.size
            Return Me.size()
        End Function

        Private Function jimpl_Map_isEmpty_2() As Boolean Implements Map.isEmpty
            Return Me.isEmpty()
        End Function

        Private Function jimpl_Map_containsKey_3(ByVal jp0 As Object) As Boolean Implements Map.containsKey
            Return Me.containsKey(jp0)
        End Function

        Private Function jimpl_Map_containsValue_4(ByVal jp0 As Object) As Boolean Implements Map.containsValue
            Return Me.containsValue(jp0)
        End Function

        Private Function jimpl_Map_get_5(ByVal jp0 As Object) As Object Implements Map.[get]
            Return Me.[get](jp0)
        End Function

        Private Function jimpl_Map_put_6(ByVal jp0 As Object, ByVal jp1 As Object) As Object Implements Map.put
            Return Me.put(jp0, jp1)
        End Function

        Private Function jimpl_Map_remove_7(ByVal jp0 As Object) As Object Implements Map.remove
            Return Me.remove(jp0)
        End Function

        Private Sub jimpl_Map_putAll_8(ByVal jp0 As Map) Implements Map.putAll
            Me.putAll(jp0)
        End Sub

        Private Sub jimpl_Map_clear_9() Implements Map.clear
            Me.clear()
        End Sub

        Private Function jimpl_Map_keySet_10() As [Set] Implements Map.keySet
            Return Me.keySet()
        End Function

        Private Function jimpl_Map_values_11() As Collection Implements Map.values
            Return Me.values()
        End Function

        Private Function jimpl_Map_entrySet_12() As [Set] Implements Map.entrySet
            Return Me.entrySet()
        End Function
    End Class

End Namespace

