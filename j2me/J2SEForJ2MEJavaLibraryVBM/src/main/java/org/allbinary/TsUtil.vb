' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class TsUtil
        Public Shared f_instance As TsUtil

        Shared Sub New()
            TsUtil.f_instance = New TsUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As TsUtil
        Return TsUtil.f_instance
        End Function
    

        Public Overridable Overloads Function longBitsToDouble(ByVal bits As Long) As Double
        Return JDouble.longBitsToDouble(bits)
        End Function
    

        Public Overridable Overloads Function intBitsToFloat(ByVal bits As Integer) As Single
        Return JFloat.intBitsToFloat(bits)
        End Function
    

        Public Overridable Overloads Function hashCode(ByVal anyType As Object) As Integer
        Return JR.hashCode(anyType)
        End Function
    

        Public Overridable Overloads Sub waitFor(ByVal any_ As Object, ByVal timeoutMillis As Long)
        Dim anyType As Object = CObj(any_)
        JR.wait(anyType, timeoutMillis)
        End Sub
    

        Public Overridable Overloads Function getRecord(ByVal anyType As Object, ByVal recordId As Integer) As SByte()
        Dim recordStore_ As RecordStore = CType(anyType, RecordStore)
        Dim data As SByte() = Nothing
        If True Then
            data = New SByte((recordStore_.getRecordSize(recordId)) - 1) {}
            recordStore_.getRecord(recordId, data, 0)
        End If
        Return If(data.Length < 1, NullUtil.getInstance().f_NULL_BYTE_ARRAY, data)
        End Function
    

        Public Overridable Overloads Function compareTo(ByVal a As String, ByVal b As String) As Integer
        Return JString.compareTo(a, b)
        End Function
    

        Public Overridable Overloads Function equalIgnoreCase(ByVal a As String, ByVal b As String) As Boolean
        Return JString.equalsIgnoreCase(a, b)
        End Function
    

        Public Overridable Overloads Function equalsNotstring(ByVal anyType As Object, ByVal object2 As Object) As Boolean
        Return JR.equals(anyType, object2)
        End Function
    

        Public Overridable Overloads Function getClassClassLoader(ByVal anyType As Object) As ClassLoader
        Return ClassLoader.getSystemClassLoader()
        End Function
    

        Public Overridable Overloads Function toNumberFromChar(ByVal value As Char) As Integer
        Return CInt(AscW(value))
        End Function
    

        Public Overridable Overloads Function toNumber(ByVal value As Integer) As Integer
        Return value
        End Function
    

        Public Overridable Overloads Function getByteArray(ByVal string_ As String) As SByte()
        Return JString.getBytes(string_)
        End Function
    

        Public Overridable Overloads Function isItemListener(ByVal owner As Displayable) As Boolean
        If TypeOf owner Is Form Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub gc()
        JSystem.gc()
        End Sub
    End Class

End Namespace

